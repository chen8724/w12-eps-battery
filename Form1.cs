namespace W12_7S
{
    public partial class Form1 : Form
    {
        private readonly CanDevice _canDevice = new CanDevice();
        private readonly BatteryProtocolParser _bPP = new BatteryProtocolParser();
        private readonly BatteryTelemetry _bT = new BatteryTelemetry();
        private readonly CanConfig _canConfig = new CanConfig();

        public Form1()
        {
            InitializeComponent();
            cB_BaudRate.Items.Add("125k");
            cB_BaudRate.Items.Add("250k");
            cB_BaudRate.Items.Add("500k");
            cB_BaudRate.Items.Add("1M");
            cB_BaudRate.SelectedIndex = 0;

            cB_Channel.Items.Add(0);
            cB_Channel.Items.Add(1);
            cB_Channel.SelectedIndex = 0;

            InitializeTelemetryGrid();
            InitializePreviewLog();
        }

        private void InitializeTelemetryGrid()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add("总电压", "--", "V");
            dataGridView1.Rows.Add("总电流", "--", "A");
            dataGridView1.Rows.Add("剩余电量", "--", "Wh");
            dataGridView1.Rows.Add("温度1", "--", "℃");
            dataGridView1.Rows.Add("温度2", "--", "℃");
            dataGridView1.Rows.Add("温度3", "--", "℃");
            dataGridView1.Rows.Add("单体1电压", "--", "V");
            dataGridView1.Rows.Add("单体2电压", "--", "V");
            dataGridView1.Rows.Add("单体3电压", "--", "V");
            dataGridView1.Rows.Add("单体4电压", "--", "V");
            dataGridView1.Rows.Add("单体5电压", "--", "V");
            dataGridView1.Rows.Add("单体6电压", "--", "V");
            dataGridView1.Rows.Add("单体7电压", "--", "V");
            dataGridView1.Rows.Add("最高单体", "--", "#");
            dataGridView1.Rows.Add("最低单体", "--", "#");
        }
        private void InitializePreviewLog()
        {
            dataGridViewLog.Rows.Clear();
            dataGridViewLog.Rows.Add("09:12:06", "主回路正常", "界面预览数据");
            dataGridViewLog.Rows.Add("09:12:18", "电池组过压告警", "阈值: 29.40V");
            dataGridViewLog.Rows.Add("09:12:25", "电池组过压恢复", "恢复到 29.10V");
            dataGridViewLog.Rows.Add("09:13:02", "加热开启", "环境温度较低");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!_canDevice.IsConnected)
            {
                _canConfig.CanInd = (uint)cB_Channel.SelectedIndex;
                _canConfig.BaudRate = ConvertBaudRateToInt(cB_BaudRate.SelectedItem!.ToString()!);
                _canDevice.Connect(_canConfig);
                timer_rec.Start();
                return;
            }
            else
            {
                _canDevice.Disconnect();
                timer_rec.Stop();
            }
        }

        private void timer_rec_Tick(object sender, EventArgs e)
        {
            List<CanFrame> frames = _canDevice.receiveframe();

            foreach (var frame in frames)
            {
                _bPP.Parse(frame, _bT);
            }
            UpdateUi();
        }

        private void UpdateUi()
        {
            dataGridView1[1, 0].Value = _bT.BatteryVoltage.ToString("F2");
            dataGridView1[1, 1].Value = _bT.BatteryCurrent.ToString("F2");
            dataGridView1[1, 2].Value = _bT.BatteryWh;
            dataGridView1[1, 3].Value = _bT.BatteryTemp1;
            dataGridView1[1, 4].Value = _bT.BatteryTemp2;
            dataGridView1[1, 5].Value = _bT.BatteryTemp3;
            dataGridView1[1, 6].Value = _bT.CellVoltage1.ToString("F3");
            dataGridView1[1, 7].Value = _bT.CellVoltage2.ToString("F3");
            dataGridView1[1, 8].Value = _bT.CellVoltage3.ToString("F3");
            dataGridView1[1, 9].Value = _bT.CellVoltage4.ToString("F3");
            dataGridView1[1, 10].Value = _bT.CellVoltage5.ToString("F3");
            dataGridView1[1, 11].Value = _bT.CellVoltage6.ToString("F3");
            dataGridView1[1, 12].Value = _bT.CellVoltage7.ToString("F3");
            dataGridView1[1, 13].Value = _bT.MaxCellIndex;
            dataGridView1[1, 14].Value = _bT.MinCellIndex;

            SetStateLabel(lblChargeMainState, _bT.ChargeMainNormal, "主回路正常", "主回路异常");
            SetStateLabel(lblChargeLimitState, _bT.ChargeLimitNormal, "限流回路正常", "限流回路异常");
            SetHeatingLabel();
        }

        private void SetStateLabel(Label label, bool isNormal, string normalText, string abnormalText)
        {
            label.Text = isNormal ? normalText : abnormalText;
            label.BackColor = isNormal ? Color.LightGreen : Color.LightCoral;
        }

        private void SetHeatingLabel()
        {
            lblHeatingState.Text = _bT.HeatingOn ? "加热开启" : "加热关闭";
            lblHeatingState.BackColor = _bT.HeatingOn ? Color.Khaki : Color.Gainsboro;
        }

        private int ConvertBaudRateToInt(string baudString)
        {
            switch (baudString)
            {
                case "125k": return 125000;
                case "250k": return 250000;
                case "500k": return 500000;
                case "1M": return 1000000;
                default: return 125000;
            }
        }

        private void groupBoxState_Enter(object sender, EventArgs e)
        {

        }
    }
}
