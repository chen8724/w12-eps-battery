using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace W12_EPS_Battery.Services
{
    /// <summary>
    /// 历史帧记录服务
    /// 职责：按策略（按帧/按时间）收集 CAN 帧，并批量调用 HistoryService 写入数据库
    /// 依赖：CanFrameHistoryService（执行写入）、CanSessionService（订阅事件）
    /// </summary>
    internal sealed class RecordingService : IDisposable
    {
        // ========== 私有字段 ==========
        private readonly CanFrameHistoryService _historyService;
        private readonly List<CanFrame> _pendingFrames = new List<CanFrame>();  // 按帧模式缓存
        private readonly List<CanFrame> _latestSnapshotFrames = new List<CanFrame>(); // 按时间模式快照
        private readonly System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer();
        private uint _channel;
        private bool _isRecording;
        private int _recordedFrameCount;
        private bool _isDisposed;

        // 记录模式
        private bool _isFrameMode = true;   // true=按帧，false=按时间
        private int _batchSize = 1;          // 按帧模式：每 N 帧写入一次（默认1，即每帧都写）
        private int _timerIntervalSeconds = 60; // 按时间模式：间隔秒数

        // ========== 公开事件 ==========
        /// <summary>
        /// 记录计数变化时触发（通知 UI 更新显示）
        /// </summary>
        public event Action<int>? RecordCountChanged;

        /// <summary>
        /// 当前是否正在记录
        /// </summary>
        public bool IsRecording => _isRecording;

        public int RecordedFrameCount => _recordedFrameCount;

        // ========== 构造函数 ==========
        public RecordingService(CanFrameHistoryService historyService)
        {
            _historyService = historyService ?? throw new ArgumentNullException(nameof(historyService));
            _timer.Tick += Timer_Tick;
        }

        // ========== 公开方法 ==========

        /// <summary>
        /// 订阅 CAN 会话服务的事件
        /// </summary>
        public void SubscribeTo(CanSessionService sessionService)
        {
            if (sessionService == null)
                throw new ArgumentNullException(nameof(sessionService));

            sessionService.FrameReceived += OnFrameReceived;
            SystemLogger.Info(nameof(RecordingService), "已订阅 FrameReceived 事件");
        }

        /// <summary>
        /// 取消订阅
        /// </summary>
        public void UnsubscribeFrom(CanSessionService sessionService)
        {
            if (sessionService != null)
            {
                sessionService.FrameReceived -= OnFrameReceived;
                SystemLogger.Info(nameof(RecordingService), "已取消订阅 FrameReceived 事件");
            }
        }

        /// <summary>
        /// 开始记录
        /// </summary>
        /// <param name="channel">当前使用的 CAN 通道号</param>
        /// <param name="mode">记录模式："Frame" 或 "Time"</param>
        /// <param name="parameter">模式参数：按帧时为每几帧写入一次；按时间时为间隔秒数</param>
        public void Start(uint channel, string mode, int parameter)
        {
            if (_isRecording) return;

            _channel = channel;
            _pendingFrames.Clear();
            _latestSnapshotFrames.Clear();
            _recordedFrameCount = 0;

            if (mode == "Frame")
            {
                _isFrameMode = true;
                _batchSize = Math.Max(1, parameter);
                _timer.Stop();
                SystemLogger.Info(nameof(RecordingService), $"按帧记录模式启动，每 {_batchSize} 帧写入一次");
            }
            else // "Time"
            {
                _isFrameMode = false;
                _timerIntervalSeconds = Math.Max(1, parameter);
                _timer.Interval = _timerIntervalSeconds * 1000;
                _timer.Start();
                SystemLogger.Info(nameof(RecordingService), $"按时间记录模式启动，间隔 {_timerIntervalSeconds} 秒");
            }

            _isRecording = true;
            RecordCountChanged?.Invoke(_recordedFrameCount);
        }

        /// <summary>
        /// 停止记录
        /// </summary>
        public void Stop()
        {
            if (!_isRecording) return;

            _timer.Stop();

            // 停止时，把缓存里剩余的帧全部写入（保证数据不丢）
            FlushPendingFrames();

            _isRecording = false;
            SystemLogger.Info(nameof(RecordingService), $"记录已停止，共记录 {_recordedFrameCount} 帧");
        }

        /// <summary>
        /// 清除统计计数（重置界面显示）
        /// </summary>
        public void ResetCount()
        {
            _recordedFrameCount = 0;
            _pendingFrames.Clear();
            RecordCountChanged?.Invoke(0);
        }

        public void RecordFrames(List<CanFrame> frames)
        {
            OnFrameReceived(frames);
        }

        // ========== 内部逻辑：事件处理器 ==========

        private void OnFrameReceived(List<CanFrame> frames)
        {
            if (!_isRecording || _isDisposed || frames == null || frames.Count == 0) return;

            if (_isFrameMode)
            {
                _pendingFrames.AddRange(frames);

                if (_pendingFrames.Count >= _batchSize)
                {
                    FlushPendingFrames();
                }
                return;
            }

            _latestSnapshotFrames.Clear();
            _latestSnapshotFrames.AddRange(CloneFrames(frames));
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (!_isRecording || _isDisposed) return;

            // 按时间模式：定时把当前缓存全部写入
            FlushPendingFrames();
        }

        // ========== 内部逻辑：写入数据库 ==========

        /// <summary>
        /// 将缓存中的所有帧写入数据库，并清空缓存
        /// </summary>
        private void FlushPendingFrames()
        {
            if (_isFrameMode)
            {
                if (_pendingFrames.Count == 0) return;

                SaveFrames(_pendingFrames);
                _pendingFrames.Clear();
                return;
            }

            if (_latestSnapshotFrames.Count == 0) return;

            List<CanFrame> snapshotToSave = CloneFrames(_latestSnapshotFrames);
            SaveFrames(snapshotToSave);
            _latestSnapshotFrames.Clear();
        }

        private void SaveFrames(List<CanFrame> frames)
        {
            if (frames.Count == 0)
            {
                return;
            }

            try
            {
                _historyService.RecordReceivedFrames(frames, _channel);
                _recordedFrameCount += frames.Count;

                RecordCountChanged?.Invoke(_recordedFrameCount);
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(RecordingService), $"写入历史帧失败: {ex.Message}", ex);
            }
        }

        private static List<CanFrame> CloneFrames(List<CanFrame> frames)
        {
            List<CanFrame> clones = new List<CanFrame>(frames.Count);

            foreach (CanFrame frame in frames)
            {
                byte[] data = new byte[frame.Data.Length];
                Array.Copy(frame.Data, data, frame.Data.Length);

                clones.Add(new CanFrame
                {
                    CanId = frame.CanId,
                    Data = data,
                    DataLength = frame.DataLength,
                    Timestamp = frame.Timestamp,
                    IsExtendedFrame = frame.IsExtendedFrame,
                    IsRemoteFrame = frame.IsRemoteFrame
                });
            }

            return clones;
        }

        // ========== 资源释放 ==========

        public void Dispose()
        {
            if (_isDisposed) return;

            Stop(); // 停止记录并写入剩余帧
            _timer.Dispose();
            _isDisposed = true;
            SystemLogger.Info(nameof(RecordingService), "资源已释放");
        }
    }
}
