
namespace W12_EPS_Battery
{
    internal class BatteryProtocolParser
    {            
        public bool Parse(CanFrame frame, BatteryTelemetry telemetry)
        {
            if (frame.DataLength < 8)
            {
                return false;
            }
            switch (frame.CanId)
            {
                case Constants.Frame_VoltageCurrent:      //  总压
                    ParseTelemetryFrame1(frame.Data, telemetry);
                    return true;
                case Constants.Frame_CellVoltage1_4:
                    ParseTelemetryFrame2(frame.Data, telemetry);
                    return true;
                case Constants.Frame_CellVoltage5_7:
                    ParseTelemetryFrame3(frame.Data, telemetry);
                    return true;
                case Constants.Frame_TempAndAlarm:        // 告警
                    ParseTelemetryFrame4(frame.Data, telemetry);
                    return true;
                case Constants.Frame_FirmwareVersion:     // 版本
                    ParseTelemetryFrame5(frame.Data, telemetry);
                    return true;
                default:
                    return false;
            }
        }
              
        private void ParseTelemetryFrame1(byte[] data, BatteryTelemetry telemetry)
        {
            ushort rawVoltage = ToUInt16LittleEndian(data, 0);
            short rawCurrent = ToInt16LittleEndian(data, 2);

            telemetry.BatteryVoltage = rawVoltage * 0.01f;
            telemetry.BatteryCurrent = rawCurrent * 0.01f;
            telemetry.ChargeMainNormal = data[4] == 0x55; //0xAA充电回路断开，0x55正常  等于0x55表示正常
            telemetry.ChargeLimitNormal = data[5] == 0x55; //0xAA充电限流回路断开，0x55正常  等于0x55表示正常
            telemetry.BatteryWh = data[6];
            telemetry.HeatingOn = data[7] == 0xAA; //0xAA加热开启，0x55加热关闭  等于0xAA表示开启
        }
        private void ParseTelemetryFrame2(byte[] data, BatteryTelemetry telemetry)
        {
            telemetry.CellVoltage1 = ToUInt16LittleEndian(data, 0) * 0.001;
            telemetry.CellVoltage2 = ToUInt16LittleEndian(data, 2) * 0.001;
            telemetry.CellVoltage3 = ToUInt16LittleEndian(data, 4) * 0.001;
            telemetry.CellVoltage4 = ToUInt16LittleEndian(data, 6) * 0.001;

        }
        
        private void ParseTelemetryFrame3(byte[] data, BatteryTelemetry telemetry)
        {
            telemetry.CellVoltage5 = ToUInt16LittleEndian(data, 0) * 0.001;
            telemetry.CellVoltage6 = ToUInt16LittleEndian(data, 2) * 0.001;
            telemetry.CellVoltage7 = ToUInt16LittleEndian(data, 4) * 0.001;
            telemetry.MaxCellIndex = data[6]; //最高单体电压编号，0-6
            telemetry.MinCellIndex = data[7]; //最低单体电压编号，0-6
        }

        private void ParseTelemetryFrame4(byte[] data, BatteryTelemetry telemetry)
        {
            telemetry.BatteryTemp1 = data[0] - 55; //电池温度1，实际温度=数据-55，单位℃
            telemetry.BatteryTemp2 = data[1] - 55; //电池温度2，实际温度=数据-55，单位℃
            telemetry.BatteryTemp3 = data[2] - 55; //电池温度3，实际温度=数据-55，单位℃
            telemetry.Cell1_OverVoltage = IsAlarmBitSet(data, 3, 0);
            telemetry.Cell1_UnderVoltage = IsAlarmBitSet(data, 3, 1);
            telemetry.Cell2_OverVoltage = IsAlarmBitSet(data, 3, 2);
            telemetry.Cell2_UnderVoltage = IsAlarmBitSet(data, 3, 3);
            telemetry.Cell3_OverVoltage = IsAlarmBitSet(data, 3, 4);
            telemetry.Cell3_UnderVoltage = IsAlarmBitSet(data, 3, 5);
            telemetry.Cell4_OverVoltage = IsAlarmBitSet(data, 3, 6);
            telemetry.Cell4_UnderVoltage = IsAlarmBitSet(data, 3, 7);
            telemetry.Cell5_OverVoltage = IsAlarmBitSet(data, 4, 0);
            telemetry.Cell5_UnderVoltage = IsAlarmBitSet(data, 4, 1);
            telemetry.Cell6_OverVoltage = IsAlarmBitSet(data, 4, 2);
            telemetry.Cell6_UnderVoltage = IsAlarmBitSet(data, 4, 3);
            telemetry.Cell7_OverVoltage = IsAlarmBitSet(data, 4, 4);
            telemetry.Cell7_UnderVoltage = IsAlarmBitSet(data, 4, 5);

            telemetry.BatteryOverVoltage = IsAlarmBitSet(data, 5, 0);
            telemetry.BatteryUnderVoltage = IsAlarmBitSet(data, 5, 1);
            telemetry.ChargeOverCurrent = IsAlarmBitSet(data, 5, 2);
            telemetry.DischargeOverCurrent = IsAlarmBitSet(data, 5, 3);
            telemetry.BatteryHighTemp = IsAlarmBitSet(data, 5, 4);
            telemetry.BatteryLowTemp = IsAlarmBitSet(data, 5, 5);
            telemetry.BatteryTempDiff = IsAlarmBitSet(data, 5, 6);
            telemetry.BatteryVoltageDiff = IsAlarmBitSet(data, 5, 7);
        }
                
        private void ParseTelemetryFrame5(byte[] data, BatteryTelemetry telemetry)
        {
            if (data[4] != 0x57)
            {
                throw new ArgumentException("无效的版本数据格式");
            }
            int year = data[0];
            int month = data[1];
            int day = data[2];
            int versionCount = data[3];
            int projectNum = data[5];

            // 版本计数转版本号 (0 = V0.0, 1 = V0.1, 10 = V1.0)
            int major = versionCount / 10;
            int minor = versionCount % 10;

            // 拼接完整版本号: W12-V1.0-20250605
            string firmwareVersion = $"W{projectNum}-V{major}.{minor}-20{year:D2}{month:D2}{day:D2}";
            telemetry.FirmwareVersion = firmwareVersion;
        }
        private ushort ToUInt16LittleEndian(byte[] data, int startIndex)
        {
            return (ushort)(data[startIndex] | (data[startIndex + 1] << 8));
        }

        private short ToInt16LittleEndian(byte[] data, int startIndex)
        {
            int raw = data[startIndex] | (data[startIndex + 1] << 8);
            int sign = (raw & 0x8000) == 0 ? 1 : -1;
            int magnitude = raw & 0x7FFF;
            return (short)(sign * magnitude);
        }
        private bool IsAlarmBitSet(byte[] data, int startIndex, int bit)
        {
            return (data[startIndex] & (1 << bit)) != 0;// 如果该bit位是1则返回true
        }
    }
}

