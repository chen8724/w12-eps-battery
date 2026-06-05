using System;
using System.Collections.Generic;

namespace W12_EPS_Battery
{
    /// <summary>
    /// CAN 设备管理类（高层门面）
    /// 职责：维护连接状态、执行故障恢复策略（连续失败断开）、调用底层收发器
    /// 依赖：ICanTransmitter（实际由 ZlgTransmitter 提供）
    /// </summary>
    internal class CanDevice
    {
        // ========== 策略常量 ==========
        private const int InvalidReceiveBurstThreshold = 3; // 连续无效接收多少次后触发断开
        private const int SendFailureThreshold = 3;         // 连续发送失败多少次后触发断开

        // ========== 私有字段 ==========
        private ICanTransmitter _transmitter = null!;       // 当前使用的硬件收发器
        private int _invalidReceiveBurstCount;              // 无效接收累加器
        private int _sendFailureCount;                      // 发送失败累加器

        /// <summary>
        /// 当前连接状态（True=已连接，False=已断开）
        /// </summary>
        public bool IsConnected { get; private set; }

        // ========== 公共方法 ==========

        /// <summary>
        /// 连接 CAN 设备
        /// </summary>
        /// <param name="config">配置对象</param>
        public void Connect(CanConfig config)
        {
            try
            {
                // 【注意】这里直接 new ZlgTransmitter，如果需要换硬件，只改这一行即可
                // 未来可以改成工厂模式，根据配置决定 new ZlgTransmitter 或 new PeakTransmitter
                _transmitter = new ZlgTransmitter();

                SystemLogger.Info(nameof(CanDevice), $"正在连接 CAN，波特率={config.BaudRate}，通道={config.CanInd}");

                bool success = _transmitter.Open(config);

                if (success)
                {
                    ResetIoState();
                    IsConnected = true;
                    SystemLogger.Info(nameof(CanDevice), "CAN 设备连接成功");
                }
                else
                {
                    IsConnected = false;
                    SystemLogger.Warning(nameof(CanDevice), "CAN 设备连接失败：硬件 Open 返回 false");
                }
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(CanDevice), $"连接异常: {ex.Message}", ex);
                IsConnected = false;
            }
        }

        /// <summary>
        /// 主动断开 CAN 设备
        /// </summary>
        public void Disconnect()
        {
            try
            {
                if (IsConnected && _transmitter != null)
                {
                    _transmitter.Close();
                    ResetIoState();
                    IsConnected = false;
                    SystemLogger.Info(nameof(CanDevice), "CAN 设备已主动断开");
                }
                else
                {
                    SystemLogger.Warning(nameof(CanDevice), "Disconnect 调用时设备已处于断开状态");
                }
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(CanDevice), $"断开异常: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 发送一帧数据（带重试计数策略）
        /// </summary>
        public bool SendFrame(CanFrame frame)
        {
            if (!IsConnected || _transmitter == null)
            {
                SystemLogger.Warning(nameof(CanDevice), $"SendFrame 失败: 设备未连接 (IsConnected={IsConnected})");
                return false;
            }

            try
            {
                bool result = _transmitter.Send(frame);

                if (!result)
                {
                    _sendFailureCount++;
                    SystemLogger.Warning(nameof(CanDevice),
                        $"发送失败 (累加计数={_sendFailureCount}/{SendFailureThreshold}), ID=0x{frame.CanId:X}");

                    if (_sendFailureCount >= SendFailureThreshold)
                    {
                        MarkDisconnected($"检测到连续 {SendFailureThreshold} 次发送失败，自动判定设备已断开");
                    }
                    return false;
                }

                // 发送成功，重置失败计数器
                if (_sendFailureCount > 0)
                {
                    _sendFailureCount = 0;
                }
                return true;
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(CanDevice), $"SendFrame 异常, ID=0x{frame.CanId:X}", ex);
                _sendFailureCount++;
                if (_sendFailureCount >= SendFailureThreshold)
                {
                    MarkDisconnected($"SendFrame 异常触发连续失败，自动判定设备已断开");
                }
                return false;
            }
        }

        /// <summary>
        /// 接收所有待处理的数据帧（带无效帧防护策略）
        /// </summary>
        public List<CanFrame> ReceiveFrames()
        {
            List<CanFrame> frames = new List<CanFrame>();

            if (!IsConnected || _transmitter == null)
            {
                // 未连接时只返回空列表，不输出警告刷屏
                return frames;
            }

            try
            {
                frames = _transmitter.Receive();

                // 策略：如果本次接收返回 0 帧（或全部被过滤），累加无效计数
                if (frames.Count == 0)
                {
                    _invalidReceiveBurstCount++;
                    if (_invalidReceiveBurstCount >= InvalidReceiveBurstThreshold)
                    {
                       // MarkDisconnected($"检测到连续 {InvalidReceiveBurstThreshold} 次无效接收（空帧），自动判定设备已断开");
                    }
                }
                else
                {
                    // 收到有效数据，重置所有故障计数器（说明设备恢复正常）
                    if (_invalidReceiveBurstCount > 0 || _sendFailureCount > 0)
                    {
                        SystemLogger.Info(nameof(CanDevice), $"收到有效数据，重置故障计数 (接收无效计数={_invalidReceiveBurstCount}, 发送失败计数={_sendFailureCount})");
                    }
                    ResetIoState();
                }
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(CanDevice), $"ReceiveFrames 异常: {ex.Message}", ex);
                // 虽然异常，但不要随意断开，留待下次定时器重试
            }

            return frames;
        }

        // ========== 私有辅助方法 ==========

        /// <summary>
        /// 标记设备为断开状态，并记录日志
        /// </summary>
        private void MarkDisconnected(string reason)
        {
            if (!IsConnected) return; // 已经是断开状态，防止重复触发

            SystemLogger.Warning(nameof(CanDevice), reason);
            ResetIoState();
            IsConnected = false;

            // 注意：这里不主动调用 _transmitter.Close()，保留硬件现场，便于上层重连
        }

        /// <summary>
        /// 重置所有故障计数器
        /// </summary>
        private void ResetIoState()
        {
            _invalidReceiveBurstCount = 0;
            _sendFailureCount = 0;
        }
    }
}