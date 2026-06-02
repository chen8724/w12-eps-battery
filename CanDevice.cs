using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace W12_EPS_Battery
{
    internal class CanDevice
    {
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
        // 先创建变量
       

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
            public byte[] Reserved;
        }
        [DllImport("controlcan.dll", EntryPoint = "VCI_OpenDevice", ExactSpelling = true, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern uint VCI_OpenDevice(uint DeviceType, uint DeviceInd, uint Reserved);

        [DllImport("controlcan.dll", EntryPoint = "VCI_CloseDevice", ExactSpelling = true, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern uint VCI_CloseDevice(uint DeviceType, uint DeviceInd);

        [DllImport("controlcan.dll", EntryPoint = "VCI_InitCAN", ExactSpelling = true, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern uint VCI_InitCAN(uint DeviceType, uint DeviceInd, uint CANInd, ref VCI_INIT_CONFIG pInitConfig);

        [DllImport("controlcan.dll", EntryPoint = "VCI_StartCAN", ExactSpelling = true, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern uint VCI_StartCAN(uint DeviceType, uint DeviceInd, uint CANInd);

        [DllImport("controlcan.dll", EntryPoint = "VCI_Transmit", ExactSpelling = true, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern uint VCI_Transmit(uint DeviceType, uint DeviceInd, uint CANInd, ref VCI_CAN_OBJ pSend, uint Len);

        [DllImport("controlcan.dll", EntryPoint = "VCI_Receive", ExactSpelling = true, CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        private static extern uint VCI_Receive(uint DeviceType, uint DeviceInd, uint CANInd, [In, Out] VCI_CAN_OBJ[] pReceive, uint Len, int WaitTime);

        private const int ReceiveBufferSize = 1000;  //缓冲区大小临时存储can帧 

        public bool IsConnected { get; private set; } = false; // 是否连接 成功是true

        private CanConfig _canConfig = null!;

        public void Connect(CanConfig config)
        {
            try
            {
                _canConfig = config;
                (byte timing0, byte timing1) = GetTimingValues(_canConfig.BaudRate);//根据波特率获取Timing0和Timing1的值               
                VCI_INIT_CONFIG initConfig = new VCI_INIT_CONFIG();    
                initConfig.AccCode = 0; 
                initConfig.AccMask = 0xFFFFFFFF; //接收所有帧
                initConfig.Reserved = 0; //保留字段
                initConfig.Filter = 0; // 双滤波，兼容性更高
                initConfig.Timing0 = timing0; //根据波特率设置
                initConfig.Timing1 = timing1; //根据波特率设置
                initConfig.Mode = 0; //正常模式

                Console.WriteLine(
                    $"开始连接CAN设备: DeviceType={_canConfig.DeviceType}, DeviceIndex={_canConfig.DeviceIndex}, " +
                    $"CanInd={_canConfig.CanInd}, BaudRate={_canConfig.BaudRate}, " +
                    $"Is64BitProcess={Environment.Is64BitProcess}, Timing0=0x{timing0:X2}, Timing1=0x{timing1:X2}");

                VCI_CloseDevice(_canConfig.DeviceType, _canConfig.DeviceIndex); // 先关闭设备，确保之前的连接被清理
                uint result = VCI_OpenDevice(_canConfig.DeviceType, _canConfig.DeviceIndex, 0);
                if (result != 1)
                {
                    throw new Exception(
                        $"打开CAN设备失败: VCI_OpenDevice 返回 {result}, " +
                        $"DeviceType={_canConfig.DeviceType}, DeviceIndex={_canConfig.DeviceIndex}, " +
                        $"Is64BitProcess={Environment.Is64BitProcess}");
                }              
                uint initResult = VCI_InitCAN(_canConfig.DeviceType, _canConfig.DeviceIndex, _canConfig.CanInd, ref initConfig);
                if (initResult != 1)
                {
                    throw new Exception(
                        $"初始化CAN设备失败: VCI_InitCAN 返回 {initResult}, " +
                        $"CanInd={_canConfig.CanInd}, Filter={initConfig.Filter}, " +
                        $"Timing0=0x{timing0:X2}, Timing1=0x{timing1:X2}");
                }                
                uint startResult = VCI_StartCAN(_canConfig.DeviceType, _canConfig.DeviceIndex, _canConfig.CanInd);
                if (startResult != 1)
                {
                    throw new Exception($"启动CAN设备失败: VCI_StartCAN 返回 {startResult}, CanInd={_canConfig.CanInd}");
                }

                IsConnected = true;
            }
            catch (BadImageFormatException ex)
            {
                Console.WriteLine(
                    $"连接CAN设备失败: DLL位数不匹配或格式错误。Is64BitProcess={Environment.Is64BitProcess}, {ex.Message}");
                IsConnected = false;
            }
            catch (DllNotFoundException ex)
            {
                Console.WriteLine($"连接CAN设备失败: 未找到 ControlCAN.dll 或其依赖库。{ex.Message}");
                IsConnected = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"连接CAN设备失败: {ex.GetType().Name}: {ex.Message}");
                IsConnected = false;
            }
        }

        public void Disconnect()
        {
            try
            {
                if (IsConnected)
                {
                    VCI_CloseDevice(_canConfig.DeviceType, _canConfig.DeviceIndex);
                    IsConnected = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"断开CAN设备失败: {ex.Message}");
            }
        }

        private VCI_CAN_OBJ ConvertToVCICANObj(CanFrame frame)
        {
            VCI_CAN_OBJ canObj = new VCI_CAN_OBJ();

            // 初始化数组（必须）
            canObj.Data = new byte[8];
            canObj.Reserved = new byte[3];

            // 赋值
            canObj.ID = frame.CanId;
            canObj.DataLen = frame.DataLength;
            canObj.RemoteFlag = (byte)(frame.IsRemoteFrame ? 1 : 0);
            canObj.ExternFlag = (byte)(frame.IsExtendedFrame ? 1 : 0);
            canObj.SendType = 0;      // 正常发送
            canObj.TimeFlag = 0;      // 不使用时间戳

            // 复制数据
            if (frame.Data != null)
            {
                int copyLen = Math.Min(frame.Data.Length, 8);
                Array.Copy(frame.Data, canObj.Data, copyLen);
            }

            return canObj;
        }
        public bool sendframe(CanFrame frame)
        {
            try
            {
                if (!IsConnected)
                {
                    Console.WriteLine("设备未连接，无法发送");
                    return false;
                }

                VCI_CAN_OBJ canObj = ConvertToVCICANObj(frame);

                uint result = VCI_Transmit(_canConfig.DeviceType, _canConfig.DeviceIndex, _canConfig.CanInd, ref canObj, 1);

                if (result == 0)
                {
                    Console.WriteLine($"发送失败，返回值: {result}");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发送CAN帧失败: {ex.Message}");
                return false;
            }
        }

        // Form1 的定时器固定时间调用该方法，本次收到多少帧就返回多少帧
        public List<CanFrame> receiveframe()
        {
            List<CanFrame> frames = new List<CanFrame>();

            if (!IsConnected)
            {
                return frames;
            }

            try
            {
                VCI_CAN_OBJ[] receiveBuffer = CreateReceiveBuffer(ReceiveBufferSize);
                // VCI_Receive:设备类型、设备编号、通道号、接收缓冲区、缓冲区大小、等待时间（ms）
                uint count = VCI_Receive(_canConfig.DeviceType, _canConfig.DeviceIndex, _canConfig.CanInd, receiveBuffer, ReceiveBufferSize, 0);

                for (int i = 0; i < count; i++)
                {
                    frames.Add(ConvertToCanFrame(receiveBuffer[i]));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"接收CAN帧失败: {ex.Message}");
            }

            return frames;
        }

        private VCI_CAN_OBJ[] CreateReceiveBuffer(int size)
        {
            VCI_CAN_OBJ[] buffer = new VCI_CAN_OBJ[size];

            for (int i = 0; i < size; i++)
            {
                buffer[i].Data = new byte[8];
                buffer[i].Reserved = new byte[3];
            }

            return buffer;
        }

        private CanFrame ConvertToCanFrame(VCI_CAN_OBJ source)
        {
            CanFrame frame = new CanFrame
            {
                CanId = source.ID,
                DataLength = source.DataLen,
                Timestamp = DateTime.Now,
                IsExtendedFrame = source.ExternFlag == 1,
                IsRemoteFrame = source.RemoteFlag == 1,
                Data = new byte[8]
            };

            Array.Copy(source.Data, frame.Data, Math.Min(source.Data.Length, frame.Data.Length));
            return frame;
        }


        private (byte timing0, byte timing1) GetTimingValues(int baudRate)
        {
            switch (baudRate)
            {
                case 125_000: return (0x03, 0x1C);
                case 250_000: return (0x01, 0x1C);
                case 500_000: return (0x00, 0x1C);
                case 1_000_000: return (0x00, 0x14);
                default: throw new ArgumentException($"不支持的波特率: {baudRate}");
            }
        }

    }
}

