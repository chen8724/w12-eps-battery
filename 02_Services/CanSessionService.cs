using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

namespace W12_EPS_Battery.Services
{
    /// <summary>
    /// CAN 会话管理服务
    /// 职责：管理 CAN 会话的生命周期（连接/断开/收发循环）
    /// 对外：只暴露 Connect/Disconnect/Start/Stop 和事件，不暴露硬件细节
    /// </summary>
    internal sealed class CanSessionService : IDisposable
    {
        // ========== 常量 ==========
        private const int ReceiveIntervalMs = 10;      // 接收定时器间隔
        private const int SendIntervalMs = 500;        // 发送间隔
        private const int ReceiveTimeoutMs = 2000;     // 超过该时间未收到有效数据则判定断开
        private const string ReceiveDirection = "RX";

        // ========== 私有字段 ==========
        private readonly CanDevice _canDevice;
        private readonly System.Windows.Forms.Timer _receiveTimer;
        private Thread? _sendThread;
        private volatile bool _sendThreadRunning;     //发送状态
        private readonly CommStatistics _commStatistics;
        private readonly object _threadSync = new object();
        private CanConfig? _config;
        private DateTime _receiveMonitorStartTime = DateTime.MinValue;
        private DateTime _lastValidResponseTime = DateTime.MinValue;
        private bool _isDisposed;

        // ========== 公开属性 ==========
        /// <summary>
        /// 当前连接状态（只读）
        /// </summary>
        public bool IsConnected => _canDevice.IsConnected;

        /// <summary>
        /// 当前是否正在执行收发循环
        /// </summary>
        public bool IsRunning { get; private set; }

        // ========== 公开事件 ==========
        /// <summary>
        /// 收到原始 CAN 帧时触发（传递未解析的原始帧列表）
        /// </summary>
        public event Action<List<CanFrame>>? FrameReceived;

        /// <summary>
        /// 连接状态发生变化时触发（true=已连接，false=已断开）
        /// </summary>
        public event Action<bool>? ConnectionStateChanged;

        /// <summary>
        /// 收发统计发生变化时触发
        /// </summary>
        public event Action? ActivityUpdated;

        // ========== 构造函数 ==========
        public CanSessionService(CanDevice canDevice, CommStatistics commStatistics)
        {
            _canDevice = canDevice ?? throw new ArgumentNullException(nameof(canDevice));
            _commStatistics = commStatistics ?? throw new ArgumentNullException(nameof(commStatistics));

            _receiveTimer = new System.Windows.Forms.Timer();
            _receiveTimer.Interval = ReceiveIntervalMs;
            _receiveTimer.Tick += ReceiveTimer_Tick;
        }

        // ========== 公开方法 ==========

        /// <summary>
        /// 连接 CAN 硬件（保存配置，但尚未开始收发循环）
        /// </summary>
        public void Connect(CanConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            _config = config;

            try
            {
                SystemLogger.Info(nameof(CanSessionService), $"正在连接 CAN，波特率={config.BaudRate}，通道={config.CanInd}");
                _canDevice.Connect(config);

                bool connected = _canDevice.IsConnected;
                if (connected)
                {
                    _commStatistics.Reset();
                    SystemLogger.Info(nameof(CanSessionService), "CAN 设备连接成功");
                }
                else
                {
                    SystemLogger.Error(nameof(CanSessionService), $"CAN 设备连接失败，通道={config.CanInd}，波特率={config.BaudRate}");
                }

                // 通知 UI 连接状态变化
                ConnectionStateChanged?.Invoke(connected);
                ActivityUpdated?.Invoke();
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(CanSessionService), $"连接异常: {ex.Message}", ex);
                ConnectionStateChanged?.Invoke(false);
                ActivityUpdated?.Invoke();
                throw; // 重新抛出，让 UI 层知道连接失败
            }
        }

        /// <summary>
        /// 断开 CAN 硬件
        /// </summary>
        public void Disconnect()
        {
            try
            {
                Stop();

                if (_canDevice.IsConnected)
                {
                    _canDevice.Disconnect();
                    SystemLogger.Info(nameof(CanSessionService), "CAN 设备已主动断开");
                }
                else
                {
                    SystemLogger.Warning(nameof(CanSessionService), "Disconnect 调用时设备已处于断开状态");
                }

                ConnectionStateChanged?.Invoke(false);
                ActivityUpdated?.Invoke();
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(CanSessionService), $"断开异常: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 开始收发循环（启动接收定时器和发送线程）
        /// </summary>
        public void Start()
        {
            if (IsRunning)
            {
                return;
            }

            if (_config == null)
            {
                SystemLogger.Warning(nameof(CanSessionService), "Start 调用前未执行 Connect，请先连接硬件");
                return;
            }

            if (!_canDevice.IsConnected)
            {
                SystemLogger.Warning(nameof(CanSessionService), "Start 调用时设备未连接，请先连接硬件");
                return;
            }

            // 启动接收定时器
            _receiveMonitorStartTime = DateTime.Now;
            _lastValidResponseTime = DateTime.MinValue;
            _receiveTimer.Start();
            SystemLogger.Info(nameof(CanSessionService), "接收定时器已启动");

            // 启动发送线程
            StartSendThread();
            IsRunning = true;
        }

        /// <summary>
        /// 停止收发循环（停止接收定时器和发送线程）
        /// </summary>
        public void Stop()
        {
            if (!IsRunning && !_receiveTimer.Enabled && (_sendThread == null || !_sendThread.IsAlive))
            {
                return;
            }

            // 停止接收定时器
            if (_receiveTimer.Enabled)
            {
                _receiveTimer.Stop();
                SystemLogger.Info(nameof(CanSessionService), "接收定时器已停止");
            }

            // 停止发送线程
            StopSendThread();
            IsRunning = false;
            _lastValidResponseTime = DateTime.MinValue;
        }

        // ========== 内部逻辑：接收定时器 ==========

        private void ReceiveTimer_Tick(object? sender, EventArgs e)
        {
            if (!_canDevice.IsConnected)
            {
                // 设备已断开，停止定时器和发送线程，通知 UI
                Stop();
                ConnectionStateChanged?.Invoke(false);
                ActivityUpdated?.Invoke();
                SystemLogger.Warning(nameof(CanSessionService), "检测到 CAN 设备断开，已停止收发循环");
                return;
            }

            // 从硬件读取所有待处理帧
            List<CanFrame> frames = _canDevice.ReceiveFrames();

            // 统计接收计数
            foreach (var _ in frames)
            {
                _commStatistics.RecordReceive();
            }

            if (frames.Exists(IsValidResponseFrame))
            {
                _lastValidResponseTime = DateTime.Now;
            }

            // 如果有帧，触发事件通知 UI
            if (frames.Count > 0)
            {
                FrameReceived?.Invoke(frames);
                ActivityUpdated?.Invoke();
            }
            else
            {
                CheckReceiveTimeout();
                if (!_canDevice.IsConnected)
                {
                    return;
                }
            }

            // 检查设备是否在 ReceiveFrames 过程中被标记为断开
            if (!_canDevice.IsConnected)
            {
                Stop();
                ConnectionStateChanged?.Invoke(false);
                ActivityUpdated?.Invoke();
                SystemLogger.Warning(nameof(CanSessionService), "接收过程中检测到 CAN 设备断开，已停止收发循环");
            }
        }

        private void CheckReceiveTimeout()
        {
            if (!_canDevice.IsConnected || !IsRunning)
            {
                return;
            }

            if (_commStatistics.SendCount == 0)
            {
                return;
            }

            DateTime lastReceiveTime = _lastValidResponseTime == DateTime.MinValue
                ? _receiveMonitorStartTime
                : _lastValidResponseTime;

            if ((DateTime.Now - lastReceiveTime).TotalMilliseconds < ReceiveTimeoutMs)
            {
                return;
            }

            _canDevice.MarkCommunicationDisconnected($"超过 {ReceiveTimeoutMs}ms 未收到有效 CAN 数据响应，自动判定设备已断开");
            Stop();
            ConnectionStateChanged?.Invoke(false);
            ActivityUpdated?.Invoke();
        }

        private static bool IsValidResponseFrame(CanFrame frame)
        {
            if (frame.DataLength < 8)
            {
                return false;
            }

            return frame.CanId == Constants.Frame_VoltageCurrent
                || frame.CanId == Constants.Frame_CellVoltage1_4
                || frame.CanId == Constants.Frame_CellVoltage5_7
                || frame.CanId == Constants.Frame_TempAndAlarm
                || frame.CanId == Constants.Frame_FirmwareVersion;
        }

        // ========== 内部逻辑：发送线程 ==========

        private void StartSendThread()
        {
            lock (_threadSync)
            {
                if (_sendThread != null && _sendThread.IsAlive)
                {
                    return;
                }

                _sendThreadRunning = true;
                _sendThread = new Thread(SendThreadLoop)
                {
                    IsBackground = true,
                    Name = "CanSendThread"
                };
                _sendThread.Start();
                SystemLogger.Info(nameof(CanSessionService), "发送线程已启动");
            }
        }

        private void StopSendThread()
        {
            lock (_threadSync)
            {
                _sendThreadRunning = false;

                if (_sendThread != null && _sendThread.IsAlive)
                {
                    _sendThread.Join(1500);
                }

                _sendThread = null;
                SystemLogger.Info(nameof(CanSessionService), "发送线程已停止");
            }
        }

        private void SendThreadLoop()
        {
            while (_sendThreadRunning)
            {
                if (!_canDevice.IsConnected)
                {
                    Thread.Sleep(100);
                    continue;
                }

                // 遍历所有需要定时发送的查询帧
                foreach ((uint canId, byte[] data, bool isExtendedFrame) in Constants.QueryFrames)
                {
                    if (!_sendThreadRunning || !_canDevice.IsConnected)
                    {
                        break;
                    }

                    CanFrame frame = CreateQueryFrame(canId, data, isExtendedFrame);
                    if (_canDevice.SendFrame(frame))
                    {
                        _commStatistics.RecordSend();
                        ActivityUpdated?.Invoke();
                    }
                    else
                    {
                        // 发送失败，记录警告（CanDevice 内部已经记录日志，这里不重复）
                        // 如果连续失败，CanDevice 会自动断开，我们在下一次循环中检测到
                    }
                }

                Thread.Sleep(SendIntervalMs);
            }
        }

        private static CanFrame CreateQueryFrame(uint canId, byte[] data, bool isExtendedFrame)
        {
            byte[] payload = new byte[8];
            Array.Copy(data, payload, Math.Min(data.Length, payload.Length));

            return new CanFrame
            {
                CanId = canId,
                Data = payload,
                DataLength = 8,
                Timestamp = DateTime.Now,
                IsExtendedFrame = isExtendedFrame,
                IsRemoteFrame = false
            };
        }

        // ========== 资源释放 ==========

        public void Dispose()
        {
            if (_isDisposed) return;

            Stop();
            _receiveTimer.Dispose();

            if (_canDevice.IsConnected)
            {
                _canDevice.Disconnect();
            }

            _isDisposed = true;
            SystemLogger.Info(nameof(CanSessionService), "资源已释放");
        }
    }
}
