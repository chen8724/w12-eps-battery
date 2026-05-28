using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace W12_7S
{
    internal class CanDevice
    {
        [StructLayout(LayoutKind.Sequential)]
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
        VCI_INIT_CONFIG initConfig = new VCI_INIT_CONFIG();


        [StructLayout(LayoutKind.Sequential)]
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
        [DllImport("controlcan.dll")]
        private static extern uint VCI_OpenDevice(uint DeviceType, uint DeviceInd, uint Reserved);

        [DllImport("controlcan.dll")]
        private static extern uint VCI_CloseDevice(uint DeviceType, uint DeviceInd);

        [DllImport("controlcan.dll")]
        private static extern uint VCI_InitCAN(uint DeviceType, uint DeviceInd, uint CANInd, ref VCI_INIT_CONFIG pInitConfig);

        [DllImport("controlcan.dll")]
        private static extern uint VCI_StartCAN(uint DeviceType, uint DeviceInd, uint CANInd);

        [DllImport("controlcan.dll")]
        private static extern uint VCI_Transmit(uint DeviceType, uint DeviceInd, uint CANInd, ref VCI_CAN_OBJ pSend, uint Len);

        [DllImport("controlcan.dll")]
        private static extern uint VCI_Receive(uint DeviceType, uint DeviceInd, uint CANInd, [In, Out] VCI_CAN_OBJ[] pReceive, uint Len, int WaitTime);

        private const int ReceiveBufferSize = 1000;  //缓冲区大小临时存储can帧 

        public bool IsConnected { get; set; } = false; // 是否连接 成功是true

        private  CanConfig _canConfig = null!;

        public void Connect(CanConfig config)
        {
            try
            {
                _canConfig = config;
                GetTimingValues(_canConfig.BaudRate); //计算波特率对应的time0和time1               
                VCI_OpenDevice(_canConfig.DeviceType, _canConfig.DeviceIndex, 0);
                VCI_InitCAN(_canConfig.DeviceType, _canConfig.DeviceIndex, _canConfig.CANInd, ref initConfig);
                VCI_StartCAN(_canConfig.DeviceType, _canConfig.DeviceIndex, _canConfig.CANInd);
                IsConnected = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"连接CAN设备失败: {ex.Message}");
                IsConnected = false;
            }
        }

        public void Disconnect()
        {
            try
            {

                IsConnected = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"断开CAN设备失败: {ex.Message}");
            }
        }

        public void sendframe(CanFrame frame)
        {
            try
            {
                // 发送CAN帧的代码后续补充
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发送CAN帧失败: {ex.Message}");
            }
        }

        // Form1 的定时器固定时间调用该方法，本次收到多少帧就返回多少帧
        public List<CanFrame> receiveframe()
        {
            List<CanFrame> frames = new List<CanFrame>();

            try
            {
                VCI_CAN_OBJ[] receiveBuffer = CreateReceiveBuffer(ReceiveBufferSize);
                // VCI_Receive:设备类型、设备编号、通道号、接收缓冲区、缓冲区大小、等待时间（ms）
                uint count = VCI_Receive((uint)_canConfig.DeviceType, (uint)_canConfig.DeviceIndex, (uint)_canConfig.CanInd, receiveBuffer, ReceiveBufferSize, 100);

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
