using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace W12_EPS_Battery
{
    /// <summary>
    /// 固件升级协议实现（属于 BLL 层，不直接依赖 UI）
    /// </summary>
    internal class CanUpgrader
    {
        private readonly CanDevice _canDevice;

        // 固定ID（协议定义）
        private const uint ID_PREPARE1 = 0x1D000000;
        private const uint ID_PREPARE2 = 0x1D010000;
        private const uint ID_DATA_BASE = 0x1D020000;   // 实际ID = 0x1D020000 + 地址偏移
        private const uint ID_FINISH = 0x1D030000;

        private const byte ACK_BYTE = 0x55;
        private const int MAX_RETRIES = 3;
        private const int ACK_TIMEOUT_MS = 300;
        private const int PREPARE_ACK_TIMEOUT_MS = 5000;

        private bool _isUpgrading = false;

        internal CanUpgrader(CanDevice canDevice)
        {
            _canDevice = canDevice;
        }

        /// <summary>
        /// 执行固件升级（同步方法，应在后台线程调用）
        /// </summary>
        public bool Upgrade(string binFilePath, Action<int> progressCallback, Action<string> logCallback)
        {
            if (_isUpgrading)
            {
                logCallback?.Invoke("已有升级任务在进行中");
                return false;
            }
            _isUpgrading = true;

            try
            {
                // 1. 读取BIN文件并从0x4000偏移开始
                byte[] full = File.ReadAllBytes(binFilePath);
                const int startOffset = 0x4000;
                if (full.Length <= startOffset)
                {
                    logCallback?.Invoke("BIN文件大小不足0x4000字节");
                    return false;
                }
                byte[] firmware = new byte[full.Length - startOffset];
                Array.Copy(full, startOffset, firmware, 0, firmware.Length);
                logCallback?.Invoke($"固件有效长度: {firmware.Length} 字节");

                // 2. 发送准备阶段的两帧，并等待回复
                logCallback?.Invoke("发送准备命令...");
                if (!SendPrepareFrames(logCallback))
                {
                    logCallback?.Invoke("准备命令失败，未收到确认");
                    return false;
                }
                logCallback?.Invoke("准备命令成功");

                // 3. 发送数据帧
                const int bytesPerFrame = 8;
                int totalFrames = (firmware.Length + bytesPerFrame - 1) / bytesPerFrame;
                int sentFrames = 0;

                for (int i = 0; i < totalFrames; i++)
                {
                    int offset = i * bytesPerFrame;
                    int len = Math.Min(bytesPerFrame, firmware.Length - offset);
                    byte[] data = new byte[bytesPerFrame];
                    Array.Copy(firmware, offset, data, 0, len);

                    uint canId = ID_DATA_BASE + (uint)(startOffset + offset);
                    bool ack = false;
                    for (int retry = 0; retry < MAX_RETRIES; retry++)
                    {
                        if (SendDataFrame(canId, data, out _))
                        {
                            ack = true;
                            break;
                        }
                        logCallback?.Invoke($"帧 {i + 1}/{totalFrames} 重试 {retry + 1}");
                        Thread.Sleep(50);
                    }
                    if (!ack)
                    {
                        logCallback?.Invoke($"帧 {i + 1} 发送失败，升级中止");
                        return false;
                    }

                    sentFrames++;
                    int percent = (int)((long)sentFrames * 100 / totalFrames);
                    progressCallback?.Invoke(percent);
                    Thread.Sleep(10);
                }

                logCallback?.Invoke("数据发送完成，发送结束命令...");

                // 4. 发送结束命令
                if (!SendFinishCommand())
                {
                    logCallback?.Invoke("结束命令失败");
                    return false;
                }

                logCallback?.Invoke("升级成功");
                progressCallback?.Invoke(100);
                return true;
            }
            catch (Exception ex)
            {
                logCallback?.Invoke($"异常: {ex.Message}");
                return false;
            }
            finally
            {
                _isUpgrading = false;
            }
        }

        private bool SendPrepareFrames(Action<string> logCallback)
        {
            byte[] frame1 = new byte[8];
            frame1[0] = 0x01;
            logCallback?.Invoke($"发送准备帧1: ID=0x{ID_PREPARE1:X8}, Data={BitConverter.ToString(frame1)}");
            if (!SendRawFrame(ID_PREPARE1, frame1))
            {
                logCallback?.Invoke("发送第一帧失败");
                return false;
            }
            Thread.Sleep(1000);
            byte[] frame2 = new byte[] { 0x12, 0x23, 0x34, 0x45, 0x56, 0x67, 0x78, 0x89 };
            logCallback?.Invoke($"发送准备帧2: ID=0x{ID_PREPARE2:X8}, Data={BitConverter.ToString(frame2)}");
            if (!SendRawFrame(ID_PREPARE2, frame2))
            {
                logCallback?.Invoke("发送第二帧失败");
                return false;
            }

            bool ackReceived = WaitForAck(ID_PREPARE2, ACK_BYTE, out _, PREPARE_ACK_TIMEOUT_MS);
            if (!ackReceived)
            {
                logCallback?.Invoke($"等待准备命令确认超时: ExpectedId=0x{ID_PREPARE2:X8}, AckByte=0x{ACK_BYTE:X2}, Timeout={PREPARE_ACK_TIMEOUT_MS}ms");
            }

            return ackReceived;
        }

        private bool SendFinishCommand()
        {
            byte[] finishData = new byte[8];
            finishData[0] = 0x03;
            return SendRawFrame(ID_FINISH, finishData);
        }

        private bool SendRawFrame(uint canId, byte[] data)
        {
            if (data.Length != 8) throw new ArgumentException("数据必须是8字节");
            CanFrame frame = new CanFrame
            {
                CanId = canId,
                Data = data,
                DataLength = 8,
                IsExtendedFrame = true,
                IsRemoteFrame = false
            };
            return _canDevice.SendFrame(frame);
        }

        private bool SendDataFrame(uint canId, byte[] data, out byte[]? replyData)
        {
            replyData = null;
            if (!SendRawFrame(canId, data))
                return false;
            return WaitForAck(canId, ACK_BYTE, out replyData, ACK_TIMEOUT_MS);
        }

        private bool WaitForAck(uint expectedId, byte expectedFirstByte, out byte[]? replyData, int timeoutMs)
        {
            replyData = null;
            DateTime start = DateTime.Now;
            while ((DateTime.Now - start).TotalMilliseconds < timeoutMs)
            {
                List<CanFrame> frames = _canDevice.ReceiveFrames();
                foreach (var f in frames)
                {
                    if (f.CanId == expectedId && f.DataLength >= 1 && f.Data[0] == expectedFirstByte)
                    {
                        if (f.DataLength > 1)
                        {
                            replyData = new byte[f.DataLength - 1];
                            Array.Copy(f.Data, 1, replyData, 0, replyData.Length);
                        }
                        return true;
                    }
                }
                Thread.Sleep(20);
            }
            return false;
        }
    }
}
