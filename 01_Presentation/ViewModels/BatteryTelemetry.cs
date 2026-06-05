// BatteryTelemetry.cs - 改造成带通知的 ViewModel
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace W12_EPS_Battery
{
    internal sealed class BatteryTelemetry : INotifyPropertyChanged
    {
        private double _batteryVoltage;
        private double _batteryCurrent;
        private byte _batteryWh;
        private double _cellVoltage1, _cellVoltage2, _cellVoltage3, _cellVoltage4;
        private double _cellVoltage5, _cellVoltage6, _cellVoltage7;
        private int _maxCellIndex, _minCellIndex;
        private int _batteryTemp1, _batteryTemp2, _batteryTemp3;
        private bool _chargeMainNormal, _chargeLimitNormal, _heatingOn;
        private bool _batteryOverVoltage, _batteryUnderVoltage;
        private bool _chargeOverCurrent, _dischargeOverCurrent;
        private bool _batteryHighTemp, _batteryLowTemp, _batteryTempDiff, _batteryVoltageDiff;
        private bool _cell1_OverVoltage, _cell1_UnderVoltage;
        private bool _cell2_OverVoltage, _cell2_UnderVoltage;
        private bool _cell3_OverVoltage, _cell3_UnderVoltage;
        private bool _cell4_OverVoltage, _cell4_UnderVoltage;
        private bool _cell5_OverVoltage, _cell5_UnderVoltage;
        private bool _cell6_OverVoltage, _cell6_UnderVoltage;
        private bool _cell7_OverVoltage, _cell7_UnderVoltage;
        private string _firmwareVersion = "";

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// 设置属性值，仅在值变化或首次赋值时触发通知
        /// 解决 UI 初始显示 "--" 但设备数据为 0/false 时无法更新的问题
        /// </summary>
        private void Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            T? defaultValue = default(T);
            bool isFirstTime = EqualityComparer<T>.Default.Equals(field, defaultValue);

            if (!EqualityComparer<T>.Default.Equals(field, value) || isFirstTime)// .NET 官方推荐的万能比较器EqualityComparer<T>.Default.Equals
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            //    else
            //    {
            //        // 🔴 断点：放在这里 - 值没变化，会进入这里（说明跳过了更新）
            //        Console.WriteLine("值相同，跳过更新");
            //    }
        }

        // ========== 基本遥测属性 ==========
        public double BatteryVoltage { get => _batteryVoltage; set => Set(ref _batteryVoltage, value); }
        public double BatteryCurrent { get => _batteryCurrent; set => Set(ref _batteryCurrent, value); }
        public byte BatteryWh { get => _batteryWh; set => Set(ref _batteryWh, value); }

        // ========== 单体电压 ==========
        public double CellVoltage1 { get => _cellVoltage1; set => Set(ref _cellVoltage1, value); }
        public double CellVoltage2 { get => _cellVoltage2; set => Set(ref _cellVoltage2, value); }
        public double CellVoltage3 { get => _cellVoltage3; set => Set(ref _cellVoltage3, value); }
        public double CellVoltage4 { get => _cellVoltage4; set => Set(ref _cellVoltage4, value); }
        public double CellVoltage5 { get => _cellVoltage5; set => Set(ref _cellVoltage5, value); }
        public double CellVoltage6 { get => _cellVoltage6; set => Set(ref _cellVoltage6, value); }
        public double CellVoltage7 { get => _cellVoltage7; set => Set(ref _cellVoltage7, value); }

        // ========== 最高/最低单体索引 ==========
        public int MaxCellIndex { get => _maxCellIndex; set => Set(ref _maxCellIndex, value); }
        public int MinCellIndex { get => _minCellIndex; set => Set(ref _minCellIndex, value); }

        // ========== 温度 ==========
        public int BatteryTemp1 { get => _batteryTemp1; set => Set(ref _batteryTemp1, value); }
        public int BatteryTemp2 { get => _batteryTemp2; set => Set(ref _batteryTemp2, value); }
        public int BatteryTemp3 { get => _batteryTemp3; set => Set(ref _batteryTemp3, value); }

        // ========== 状态标志 ==========
        public bool ChargeMainNormal { get => _chargeMainNormal; set => Set(ref _chargeMainNormal, value); }
        public bool ChargeLimitNormal { get => _chargeLimitNormal; set => Set(ref _chargeLimitNormal, value); }
        public bool HeatingOn { get => _heatingOn; set => Set(ref _heatingOn, value); }

        // ========== 电池组告警 ==========
        public bool BatteryOverVoltage { get => _batteryOverVoltage; set => Set(ref _batteryOverVoltage, value); }
        public bool BatteryUnderVoltage { get => _batteryUnderVoltage; set => Set(ref _batteryUnderVoltage, value); }
        public bool ChargeOverCurrent { get => _chargeOverCurrent; set => Set(ref _chargeOverCurrent, value); }
        public bool DischargeOverCurrent { get => _dischargeOverCurrent; set => Set(ref _dischargeOverCurrent, value); }
        public bool BatteryHighTemp { get => _batteryHighTemp; set => Set(ref _batteryHighTemp, value); }
        public bool BatteryLowTemp { get => _batteryLowTemp; set => Set(ref _batteryLowTemp, value); }
        public bool BatteryTempDiff { get => _batteryTempDiff; set => Set(ref _batteryTempDiff, value); }
        public bool BatteryVoltageDiff { get => _batteryVoltageDiff; set => Set(ref _batteryVoltageDiff, value); }

        // ========== 单体1告警 ==========
        public bool Cell1_OverVoltage { get => _cell1_OverVoltage; set => Set(ref _cell1_OverVoltage, value); }
        public bool Cell1_UnderVoltage { get => _cell1_UnderVoltage; set => Set(ref _cell1_UnderVoltage, value); }

        // ========== 单体2告警 ==========
        public bool Cell2_OverVoltage { get => _cell2_OverVoltage; set => Set(ref _cell2_OverVoltage, value); }
        public bool Cell2_UnderVoltage { get => _cell2_UnderVoltage; set => Set(ref _cell2_UnderVoltage, value); }

        // ========== 单体3告警 ==========
        public bool Cell3_OverVoltage { get => _cell3_OverVoltage; set => Set(ref _cell3_OverVoltage, value); }
        public bool Cell3_UnderVoltage { get => _cell3_UnderVoltage; set => Set(ref _cell3_UnderVoltage, value); }

        // ========== 单体4告警 ==========
        public bool Cell4_OverVoltage { get => _cell4_OverVoltage; set => Set(ref _cell4_OverVoltage, value); }
        public bool Cell4_UnderVoltage { get => _cell4_UnderVoltage; set => Set(ref _cell4_UnderVoltage, value); }

        // ========== 单体5告警 ==========
        public bool Cell5_OverVoltage { get => _cell5_OverVoltage; set => Set(ref _cell5_OverVoltage, value); }
        public bool Cell5_UnderVoltage { get => _cell5_UnderVoltage; set => Set(ref _cell5_UnderVoltage, value); }

        // ========== 单体6告警 ==========
        public bool Cell6_OverVoltage { get => _cell6_OverVoltage; set => Set(ref _cell6_OverVoltage, value); }
        public bool Cell6_UnderVoltage { get => _cell6_UnderVoltage; set => Set(ref _cell6_UnderVoltage, value); }

        // ========== 单体7告警 ==========
        public bool Cell7_OverVoltage { get => _cell7_OverVoltage; set => Set(ref _cell7_OverVoltage, value); }
        public bool Cell7_UnderVoltage { get => _cell7_UnderVoltage; set => Set(ref _cell7_UnderVoltage, value); }

        // ========== 版本号 ==========
        public string FirmwareVersion { get => _firmwareVersion; set => Set(ref _firmwareVersion, value); }

        // ========== 派生显示属性 ==========
        public string BatteryVoltageDisplay => BatteryVoltage.ToString("F2");
        public string BatteryCurrentDisplay => BatteryCurrent.ToString("F2");

        /// <summary>
        /// 获取所有活跃告警（业务层用）
        /// </summary>
        public List<(string Name, string Detail)> GetActiveAlarms()
        {
            var alarms = new List<(string, string)>();

            // 电池组告警
            if (BatteryOverVoltage) alarms.Add(("电池组过压", $"{BatteryVoltage:F1}V"));
            if (BatteryUnderVoltage) alarms.Add(("电池组欠压", $"{BatteryVoltage:F1}V"));
            if (ChargeOverCurrent) alarms.Add(("充电过流", $"{BatteryCurrent:F1}A"));
            if (DischargeOverCurrent) alarms.Add(("放电过流", $"{BatteryCurrent:F1}A"));
            if (BatteryHighTemp) alarms.Add(("电池高温", $"{BatteryTemp1}℃/{BatteryTemp2}℃/{BatteryTemp3}℃"));
            if (BatteryLowTemp) alarms.Add(("电池低温", $"{BatteryTemp1}℃/{BatteryTemp2}℃/{BatteryTemp3}℃"));
            if (BatteryTempDiff) alarms.Add(("温差过大", null));
            if (BatteryVoltageDiff) alarms.Add(("压差过大", null));

            // 单体告警
            if (Cell1_OverVoltage) alarms.Add(("单体1过压", $"{CellVoltage1:F3}V"));
            if (Cell1_UnderVoltage) alarms.Add(("单体1欠压", $"{CellVoltage1:F3}V"));
            if (Cell2_OverVoltage) alarms.Add(("单体2过压", $"{CellVoltage2:F3}V"));
            if (Cell2_UnderVoltage) alarms.Add(("单体2欠压", $"{CellVoltage2:F3}V"));
            if (Cell3_OverVoltage) alarms.Add(("单体3过压", $"{CellVoltage3:F3}V"));
            if (Cell3_UnderVoltage) alarms.Add(("单体3欠压", $"{CellVoltage3:F3}V"));
            if (Cell4_OverVoltage) alarms.Add(("单体4过压", $"{CellVoltage4:F3}V"));
            if (Cell4_UnderVoltage) alarms.Add(("单体4欠压", $"{CellVoltage4:F3}V"));
            if (Cell5_OverVoltage) alarms.Add(("单体5过压", $"{CellVoltage5:F3}V"));
            if (Cell5_UnderVoltage) alarms.Add(("单体5欠压", $"{CellVoltage5:F3}V"));
            if (Cell6_OverVoltage) alarms.Add(("单体6过压", $"{CellVoltage6:F3}V"));
            if (Cell6_UnderVoltage) alarms.Add(("单体6欠压", $"{CellVoltage6:F3}V"));
            if (Cell7_OverVoltage) alarms.Add(("单体7过压", $"{CellVoltage7:F3}V"));
            if (Cell7_UnderVoltage) alarms.Add(("单体7欠压", $"{CellVoltage7:F3}V"));

            return alarms;
        }
    }
}
