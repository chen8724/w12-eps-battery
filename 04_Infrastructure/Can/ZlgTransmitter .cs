using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace W12_EPS_Battery
{
    /// <summary>
    /// 广州致远电子（ZLG）CAN 卡的底层驱动实现
    /// 职责：封装 controlcan.dll 的所有调用，处理 ZLG 特有的结构体转换
    /// </summary>
    internal class ZlgTransmitter : ICanTransmitter
    {
        // ========== 1. ZLG 原生结构体定义（必须严格按顺序和大小） ==========

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct VCI_INIT_CONFIG
        {
            public uint AccCode;
            public uint AccMask;
            public uint Reserved;
            public byte Filter;
            public byte Timing0;
            public byte Timing1;
            public byte Mode;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct VCI_CAN_OBJ
        {
            public uint ID;
            public uint TimeStamp;
            public byte TimeFlag;
            public byte SendType;
            public byte RemoteFlag;
            public byte ExternFlag;
            public byte DataLen;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] Data;

            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] Reserved; // ZLG 硬件要求预留 3 字节，必须 new 出来，虽然值无意义
        }
        #region   ========== 2. P/Invoke 调用 controlcan.dll ==========

        [DllImport("controlcan.dll", EntryPoint = "VCI_OpenDevice", CallingConvention = CallingConvention.StdCall)]
        private static extern uint VCI_OpenDevice(uint DeviceType, uint DeviceInd, uint Reserved);

        [DllImport("controlcan.dll", EntryPoint = "VCI_CloseDevice", CallingConvention = CallingConvention.StdCall)]
        private static extern uint VCI_CloseDevice(uint DeviceType, uint DeviceInd);

        [DllImport("controlcan.dll", EntryPoint = "VCI_InitCAN", CallingConvention = CallingConvention.StdCall)]
        private static extern uint VCI_InitCAN(uint DeviceType, uint DeviceInd, uint CANInd, ref VCI_INIT_CONFIG pInitConfig);

        [DllImport("controlcan.dll", EntryPoint = "VCI_StartCAN", CallingConvention = CallingConvention.StdCall)]
        private static extern uint VCI_StartCAN(uint DeviceType, uint DeviceInd, uint CANInd);

        [DllImport("controlcan.dll", EntryPoint = "VCI_Transmit", CallingConvention = CallingConvention.StdCall)]
        private static extern uint VCI_Transmit(uint DeviceType, uint DeviceInd, uint CANInd, ref VCI_CAN_OBJ pSend, uint Len);

        [DllImport("controlcan.dll", EntryPoint = "VCI_Receive", CallingConvention = CallingConvention.StdCall)]
        private static extern uint VCI_Receive(uint DeviceType, uint DeviceInd, uint CANInd, [In, Out] VCI_CAN_OBJ[] pReceive, uint Len, int WaitTime);
        #endregion
        // ========== 3. 私有字段 ==========

        private CanConfig _config = null!;
        private readonly object _lock = new object();      // 多线程安全锁
        private const int ReceiveBufferSize = 1000;        // 接收缓冲区大小
        private string? _lastReceiveFaultSignature;

        // ========== 4. 接口实现：打开 / 关闭 ==========

        public bool Open(CanConfig config)
        {
            _config = config;

            try
            {
                // 根据用户选择的波特率，换算成 ZLG 硬件需要的时序值
                (byte timing0, byte timing1) = GetTimingValues(_config.BaudRate);

                VCI_INIT_CONFIG initConfig = new VCI_INIT_CONFIG
                {
                    AccCode = 0,
                    AccMask = 0xFFFFFFFF, // 接收所有帧，不过滤 ID
                    Reserved = 0,
                    Filter = 0,           // 单滤波模式
                    Timing0 = timing0,
                    Timing1 = timing1,
                    Mode = 0              // 正常模式，非只听模式
                };

                // 步骤 1：先关闭可能残留的设备句柄
                VCI_CloseDevice(_config.DeviceType, _config.DeviceIndex);
                SystemLogger.Info(nameof(ZlgTransmitter), $"已清理残留连接: DeviceType={_config.DeviceType}");

                // 步骤 2：打开设备
                if (VCI_OpenDevice(_config.DeviceType, _config.DeviceIndex, 0) != 1)
                {
                    SystemLogger.Error(nameof(ZlgTransmitter), 
                        $"VCI_OpenDevice 失败, DeviceType={_config.DeviceType}, DeviceIndex={_config.DeviceIndex}");
                    return false;
                }
                SystemLogger.Info(nameof(ZlgTransmitter), "VCI_OpenDevice 成功");

                // 步骤 3：初始化 CAN 通道
                if (VCI_InitCAN(_config.DeviceType, _config.DeviceIndex, _config.CanInd, ref initConfig) != 1)
                {
                    SystemLogger.Error(nameof(ZlgTransmitter), 
                        $"VCI_InitCAN 失败, CanInd={_config.CanInd}, Timing0=0x{timing0:X2}, Timing1=0x{timing1:X2}");
                    // 注意：初始化失败要关闭设备，避免资源泄漏
                    VCI_CloseDevice(_config.DeviceType, _config.DeviceIndex);
                    return false;
                }
                SystemLogger.Info(nameof(ZlgTransmitter), $"VCI_InitCAN 成功, 波特率={_config.BaudRate}");

                // 步骤 4：启动 CAN 通道
                if (VCI_StartCAN(_config.DeviceType, _config.DeviceIndex, _config.CanInd) != 1)
                {
                    SystemLogger.Error(nameof(ZlgTransmitter), 
                        $"VCI_StartCAN 失败, CanInd={_config.CanInd}");
                    VCI_CloseDevice(_config.DeviceType, _config.DeviceIndex);
                    return false;
                }
                SystemLogger.Info(nameof(ZlgTransmitter), "VCI_StartCAN 成功");

                _lastReceiveFaultSignature = null;
                return true;
            }
            catch (DllNotFoundException ex)
            {
                SystemLogger.Error(nameof(ZlgTransmitter), "未找到 controlcan.dll，请检查驱动是否安装", ex);
                return false;
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(ZlgTransmitter), $"Open 发生未预期异常: {ex.Message}", ex);
                return false;
            }
        }

        public void Close()
        {
            if (_config == null) return;

            try
            {
                VCI_CloseDevice(_config.DeviceType, _config.DeviceIndex);
                _lastReceiveFaultSignature = null;
                SystemLogger.Info(nameof(ZlgTransmitter), $"设备已关闭: DeviceType={_config.DeviceType}");
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(ZlgTransmitter), $"Close 异常: {ex.Message}", ex);
            }
        }

        // ========== 5. 接口实现：发送 / 接收 ==========

        public bool Send(CanFrame frame)
        {
            if (_config == null)
            {
                SystemLogger.Warning(nameof(ZlgTransmitter), "Send 失败: 硬件未初始化 (_config 为空)");
                return false;
            }

            try
            {
                // 将业务 CanFrame 转换为 ZLG 原生结构体
                VCI_CAN_OBJ nativeObj = ConvertToNative(frame);

                uint result;
                lock (_lock) // 确保多线程下发送操作的原子性
                {
                    result = VCI_Transmit(_config.DeviceType, _config.DeviceIndex, _config.CanInd, ref nativeObj, 1);
                }

                if (result != 1)
                {
                    SystemLogger.Warning(nameof(ZlgTransmitter), 
                        $"VCI_Transmit 返回 {result}, 发送失败, ID=0x{frame.CanId:X}, DLC={frame.DataLength}");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(ZlgTransmitter), 
                    $"Send 异常, ID=0x{frame.CanId:X}, 异常: {ex.Message}", ex);
                return false;
            }
        }

        public List<CanFrame> Receive()
        {
            List<CanFrame> frames = new List<CanFrame>();
            if (_config == null) return frames;

            try
            {
                // 准备接收缓冲区（注意：每个元素内的数组必须初始化，否则 Marshal 会报错）
                VCI_CAN_OBJ[] buffer = new VCI_CAN_OBJ[ReceiveBufferSize];
                for (int i = 0; i < ReceiveBufferSize; i++)
                {
                    buffer[i].Data = new byte[8];
                    buffer[i].Reserved = new byte[3]; // zlg硬件必须new无意义
                }

                uint count;
                lock (_lock)
                {
                    // WaitTime = 0 表示非阻塞，立即返回
                    count = VCI_Receive(_config.DeviceType, _config.DeviceIndex, _config.CanInd, buffer, ReceiveBufferSize, 0);
                }

                if (count == 0)
                {
                    _lastReceiveFaultSignature = null;
                    return frames;
                }

                if (count > ReceiveBufferSize)
                {
                    LogReceiveFaultOnce($"overflow:{count}",
                        $"VCI_Receive 返回异常帧数 {count}，已超出缓冲区上限 {ReceiveBufferSize}，本次接收忽略");
                    return frames;
                }

                _lastReceiveFaultSignature = null;

                // 如果收到数据，逐帧处理
                if (count > 0)
                {
                    for (int i = 0; i < (int)count; i++)
                    {
                        // 过滤掉 ZLG 可能返回的全零无效帧（驱动偶发行为）
                        if (IsInvalidFrame(buffer[i]))
                            continue;

                        frames.Add(ConvertToBusiness(buffer[i]));
                    }

                    // 如果收到的全是无效帧，记录一条警告
                    if (frames.Count == 0 && count > 0)
                    {
                        LogReceiveFaultOnce($"invalid-empty:{count}",
                            $"收到 {count} 帧，但全部为无效空帧（已过滤）");
                    }
                }

                return frames;
            }
            catch (Exception ex)
            {
                LogReceiveFaultOnce($"exception:{ex.GetType().FullName}:{ex.Message}",
                    $"Receive 异常: {ex.Message}", ex);
                return new List<CanFrame>(); // 发生异常时返回空列表，不影响上层逻辑
            }
        }

        // ========== 6. 私有辅助方法（数据转换与校验） ==========

        /// <summary>
        /// 业务 CanFrame -> ZLG VCI_CAN_OBJ
        /// </summary>
        private VCI_CAN_OBJ ConvertToNative(CanFrame frame)
        {
            VCI_CAN_OBJ obj = new VCI_CAN_OBJ
            {
                Data = new byte[8],
                Reserved = new byte[3], // zlg硬件必须new无意义
                ID = frame.CanId,
                DataLen = frame.DataLength,
                RemoteFlag = (byte)(frame.IsRemoteFrame ? 1 : 0),
                ExternFlag = (byte)(frame.IsExtendedFrame ? 1 : 0),
                SendType = 0,      // 正常发送（非单次发送）
                TimeFlag = 0       // 不使用硬件时间戳
            };

            // 复制数据内容（保护长度不超过 8 字节）
            if (frame.Data != null)
            {
                int len = Math.Min(frame.Data.Length, 8);
                Array.Copy(frame.Data, obj.Data, len);
            }

            return obj;
        }

        /// <summary>
        /// ZLG VCI_CAN_OBJ -> 业务 CanFrame
        /// </summary>
        private CanFrame ConvertToBusiness(VCI_CAN_OBJ native)
        {
            CanFrame frame = new CanFrame
            {
                CanId = native.ID,
                DataLength = native.DataLen,
                Timestamp = DateTime.Now,
                IsExtendedFrame = native.ExternFlag == 1,
                IsRemoteFrame = native.RemoteFlag == 1,
                Data = new byte[8]
            };

            // 复制数据
            Array.Copy(native.Data, frame.Data, Math.Min(native.Data.Length, frame.Data.Length));
            return frame;
        }

        /// <summary>
        /// 判断 ZLG 返回的帧是否为全零无效帧
        /// </summary>
        private bool IsInvalidFrame(VCI_CAN_OBJ obj)
        {
            // 只要 ID、时间戳、数据长度、标志位有任何一个非 0，就认为有内容
            if (obj.ID != 0 || obj.TimeStamp != 0 || obj.TimeFlag != 0 ||
                obj.DataLen != 0 || obj.RemoteFlag != 0 || obj.ExternFlag != 0)
            {
                return false;
            }

            // 如果所有头信息都是 0，再检查数据区是否也全 0
            if (obj.Data != null)
            {
                foreach (byte b in obj.Data)
                    if (b != 0) return false;
            }
            return true;
        }

        private void LogReceiveFaultOnce(string signature, string message, Exception? ex = null)
        {
            if (_lastReceiveFaultSignature == signature)
            {
                return;
            }

            _lastReceiveFaultSignature = signature;
            if (ex == null)
            {
                SystemLogger.Warning(nameof(ZlgTransmitter), message);
            }
            else
            {
                SystemLogger.Error(nameof(ZlgTransmitter), message, ex);
            }
        }

        /// <summary>
        /// 波特率转 ZLG 时序参数
        /// </summary>
        private (byte timing0, byte timing1) GetTimingValues(int baudRate)
        {
            return baudRate switch
            {
                125_000 => (0x03, 0x1C),
                250_000 => (0x01, 0x1C),
                500_000 => (0x00, 0x1C),
                1_000_000 => (0x00, 0x14),
                _ => throw new ArgumentException($"不支持的波特率: {baudRate}，当前仅支持 125k、250k、500k、1M")
            };
        }
    }
}
