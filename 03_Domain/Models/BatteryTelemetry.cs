using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace W12_EPS_Battery
{
    internal class BatteryTelemetry
    {
        public double BatteryVoltage { get; set; }//总压，单位V
        public double BatteryCurrent { get; set; }//总流，单位A
        public byte BatteryWh { get; set; }//剩余电量，单位Wh

        public double CellVoltage1 { get; set; }//单体1电压，单位V
        public double CellVoltage2 { get; set; }//单体2电压，单位V
        public double CellVoltage3 { get; set; }//单体3电压，单位V
        public double CellVoltage4 { get; set; }//单体4电压，单位V
        public double CellVoltage5 { get; set; }//单体5电压，单位V
        public double CellVoltage6 { get; set; }//单体6电压，单位V
        public double CellVoltage7 { get; set; }//单体7电压，单位V

        public int MaxCellIndex { get; set; }//最高单体电压编号0~6
        public int MinCellIndex { get; set; }//最低单体电压编号0~6

        public int BatteryTemp1 { get; set; }//电池温度1，单位℃
        public int BatteryTemp2 { get; set; }//电池温度2，单位℃
        public int BatteryTemp3 { get; set; }//电池温度3，单位℃

        public bool ChargeMainNormal { get; set; }//=true 充电主回路正常
        public bool ChargeLimitNormal { get; set; }//=true 充电限流回路正常
        public bool HeatingOn { get; set; }//=true 加热开启

        public bool Cell1_OverVoltage { get; set; }//=true 单体1过压告警
        public bool Cell1_UnderVoltage { get; set; }//=true 单体1欠压告警
        public bool Cell2_OverVoltage { get; set; }//=true 单体2过压告警
        public bool Cell2_UnderVoltage { get; set; }//=true 单体2欠压告警
        public bool Cell3_OverVoltage { get; set; }//=true 单体3过压告警
        public bool Cell3_UnderVoltage { get; set; }//=true 单体3欠压告警
        public bool Cell4_OverVoltage { get; set; }//=true 单体4过压告警
        public bool Cell4_UnderVoltage { get; set; }//=true 单体4欠压告警
        public bool Cell5_OverVoltage { get; set; }//=true 单体5过压告警
        public bool Cell5_UnderVoltage { get; set; }//=true 单体5欠压告警
        public bool Cell6_OverVoltage { get; set; }//=true 单体6过压告警
        public bool Cell6_UnderVoltage { get; set; }//=true 单体6欠压告警
        public bool Cell7_OverVoltage { get; set; }//=true 单体7过压告警
        public bool Cell7_UnderVoltage { get; set; }//=true 单体7欠压告警

        public bool BatteryOverVoltage { get; set; }//=true 电池组过压告警
        public bool BatteryUnderVoltage { get; set; }//=true 电池组欠压告警
        public bool ChargeOverCurrent { get; set; }//=true 充电过流告警
        public bool DischargeOverCurrent { get; set; }//=true 放电过流告警
        public bool BatteryHighTemp { get; set; }//=true 电池组高温告警
        public bool BatteryLowTemp { get; set; }//=true 电池组低温告警
        public bool BatteryTempDiff { get; set; }//=true 电池组温差过大告警
        public bool BatteryVoltageDiff { get; set; }//=true 电池组压差过大告警
        /// <summary>
        /// 嵌入式软件版本号 (格式: 项目代号-版本号, 如 W12-V1.0)
        /// </summary>
        public string FirmwareVersion { get; set; } = "";

    }
}

