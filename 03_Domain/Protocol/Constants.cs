
namespace W12_EPS_Battery
{
    internal static class Constants
    {
        // ========== 接收帧 (RX) ==========

        /// <summary>
        /// 遥测帧1：总电压、总电流、剩余电量、充电回路状态、加热状态
        /// </summary>
        public const uint Frame_VoltageCurrent = 0x00440040;

        /// <summary>
        /// 遥测帧2：单体电压 1~4
        /// </summary>
        public const uint Frame_CellVoltage1_4 = 0x00440041;

        /// <summary>
        /// 遥测帧3：单体电压 5~7、最高单体编号、最低单体编号
        /// </summary>
        public const uint Frame_CellVoltage5_7 = 0x00440043;

        /// <summary>
        /// 遥测帧4：3路温度、所有告警位
        /// </summary>
        public const uint Frame_TempAndAlarm = 0x00440044;

        /// <summary>
        /// 版本帧：固件版本号
        /// </summary>
        public const uint Frame_FirmwareVersion = 0x00000AAA;

        // ========== 发送帧 (TX) ==========

        /// <summary>
        /// 查询帧：定时发送，请求设备回复遥测数据
        /// </summary>
        public const uint Frame_QueryRequest = 0x00014400;
        public static readonly byte[] Frame_QueryRequestData = { 0xEB, 0x90, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
        public const uint Frame_QueryHeartbeat = 0x00000555;
        public static readonly byte[] Frame_QueryHeartbeatData = { 0x66, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };

        public static readonly (uint CanId, byte[] Data, bool IsExtendedFrame)[] QueryFrames =
        {
            (Frame_QueryRequest, Frame_QueryRequestData, true),
            (Frame_QueryHeartbeat, Frame_QueryHeartbeatData, false),
        };

    }
}
