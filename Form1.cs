namespace W12_EPS_Battery
{
    public partial class Form1 : Form
    {
        private static bool IsInDesignMode => System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;
        private readonly CanDevice _canDevice = new CanDevice();
        private readonly BatteryProtocolParser _bPP = new BatteryProtocolParser();
        private readonly BatteryTelemetry _bT = new BatteryTelemetry();
        private readonly FrameQueue _frameQueue = new FrameQueue();
        private readonly CanConfig _canConfig = new CanConfig();
        private readonly CanFrameHistoryService? _canFrameHistory;
        private readonly StatusLogRepository? _statusLogRepository;
        private const int TrendPointLimit = 50;//折线图最多保留50个点
        private const uint TrendSourceFrameId = 0x00440040;  //用于刷新电压/电流趋势图的帧ID
        private const double PackOverVoltageThreshold = 29.4;  //日志备注显示用的电池组过压阈值
        private readonly CommStatistics _commStatistics = new CommStatistics();  //统计收发次数和最后接收时间
        private readonly System.Windows.Forms.Timer _timerSend = new System.Windows.Forms.Timer(); // 查询发送计时器 
        private readonly List<double> _trendVoltagePoints = new List<double>();
        private readonly List<double> _trendCurrentPoints = new List<double>();
        private readonly ScottPlot.WinForms.FormsPlot _formsPlotTrend = new ScottPlot.WinForms.FormsPlot();
        private ScottPlot.Plottables.Scatter? _voltagePlot;
        private ScottPlot.Plottables.Scatter? _currentPlot;
        private readonly CanFrame _periodicSendFrame = new CanFrame
        {
            CanId = 0x14400,
            Data = new byte[] { 0xEB, 0x90, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 },
            DataLength = 8,
            IsExtendedFrame = true,
            IsRemoteFrame = false
        };
        private readonly Dictionary<string, string> _lastIndicatorStates = new Dictionary<string, string>();

        public Form1()
        {
            InitializeComponent();
            if (!IsInDesignMode)
            {
                _canFrameHistory = new CanFrameHistoryService();
                _statusLogRepository = new StatusLogRepository();
            }
            cB_BaudRate.Items.Add("125k");
            cB_BaudRate.Items.Add("250k");
            cB_BaudRate.Items.Add("500k");
            cB_BaudRate.Items.Add("1M");
            cB_BaudRate.SelectedIndex = 0;

            cB_CanInd.Items.Add(0);
            cB_CanInd.Items.Add(1);
            cB_CanInd.SelectedIndex = 0;

            InitializeTelemetryGrid();//表格
            InitializeLog();        //清空日志
            InitializeHistoryPage();//历史查询页
            if (!IsInDesignMode)
            {
                InitializeTrendChart();//折线图
                InitializeSendTimer(); //初始化查询帧定时器
            }
            button1.Text = "连接CAN";
            ResetAlarmIndicatorsToIdle();//默认颜色
            UpdateConnectionStatus("未连接");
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

        private void InitializeLog()
        {
            dataGridViewLog.Rows.Clear();
            if (_statusLogRepository == null)
            {
                return;
            }

            foreach (StatusLogEntry entry in _statusLogRepository.GetRecentLogs(200))
            {
                dataGridViewLog.Rows.Add(entry.Timestamp.ToString("MM-dd HH:mm:ss"), entry.Text, entry.Remark);
            }
        }
        //曲线图绘制
        private void InitializeTrendChart()
        {
            panelTrendPlaceholder.Controls.Clear();
            panelTrendPlaceholder.BorderStyle = BorderStyle.None;
            _formsPlotTrend.Dock = DockStyle.Fill;
            panelTrendPlaceholder.Controls.Add(_formsPlotTrend);
            _formsPlotTrend.UserInputProcessor.DoubleLeftClickBenchmark(false);

            _formsPlotTrend.Plot.Title("");//标题
            _formsPlotTrend.Plot.Axes.Bottom.Label.Text = "";//x坐标名称
            _formsPlotTrend.Plot.Axes.Left.Label.Text = "Voltage (V)";
            _formsPlotTrend.Plot.Axes.Right.Label.Text = "Current (A)";
            _formsPlotTrend.Plot.Axes.Right.IsVisible = true;

        }
        private void InitializeSendTimer()
        {
            _timerSend.Interval = 1000;
            _timerSend.Tick += timer_send_Tick;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (!_canDevice.IsConnected)
            {
                _canConfig.CanInd = (uint)cB_CanInd.SelectedIndex; //获取通道
                _canConfig.BaudRate = ConvertBaudRateToInt(cB_BaudRate.SelectedItem!.ToString()!); //获取波特率
                _canDevice.Connect(_canConfig);

                if (_canDevice.IsConnected)
                {
                    _commStatistics.Reset();
                    button1.Text = "断开CAN";
                    button1.BackColor = Color.Green;
                    timer_rec.Start();
                    _timerSend.Start();
                    UpdateConnectionStatus("已连接");
                }
                else
                {
                    timer_rec.Stop();
                    _timerSend.Stop();
                    button1.Text = "连接CAN";
                    button1.BackColor = Color.IndianRed;
                    ResetAlarmIndicatorsToIdle();
                    UpdateConnectionStatus("连接失败");
                    MessageBox.Show("can 连接失败 请检查can设备连接！", "连接错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return;
            }

            timer_rec.Stop();
            _timerSend.Stop();
            _canDevice.Disconnect();
            button1.Text = "连接CAN";
            button1.BackColor = Color.Empty;
            UpdateConnectionStatus("已断开");
        }
        private void ProcessFrames(List<CanFrame> frames)
        {
            foreach (var frame in frames)
            {
                _commStatistics.RecordReceive();
                if (_bPP.Parse(frame, _bT))
                {
                    UpdateUiForFrame(frame.CanId);
                }
            }
        }
        private void timer_rec_Tick(object sender, EventArgs e)
        {
            if (!_canDevice.IsConnected)
            {
                timer_rec.Stop();
                _timerSend.Stop();
                button1.Text = "连接CAN";
                ResetAlarmIndicatorsToIdle();
                UpdateConnectionStatus("已断开");
                return;
            }

            List<CanFrame> frames = _canDevice.receiveframe();
            _canFrameHistory?.RecordReceivedFrames(frames, _canConfig.CanInd);
            ProcessFrames(frames);
            UpdateConnectionStatus("已连接");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<CanFrame> frames = _frameQueue.CreateRandomTelemetryFrames();
            _canFrameHistory?.RecordReceivedFrames(frames, _canConfig.CanInd);
            ProcessFrames(frames);
            UpdateConnectionStatus("随机数据");
        }
        private void timer_send_Tick(object? sender, EventArgs e)
        {
            if (!_canDevice.IsConnected)
            {
                _timerSend.Stop();
                return;
            }

            if (_canDevice.sendframe(_periodicSendFrame))
            {
                _canFrameHistory?.RecordSentFrame(_periodicSendFrame, _canConfig.CanInd);
                _commStatistics.RecordSend();
                UpdateConnectionStatus("已连接");
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _canFrameHistory?.Dispose();
            _statusLogRepository?.Dispose();
            base.OnFormClosed(e);
        }
        private void AppendTrendPoint()
        {
            _trendVoltagePoints.Add(_bT.BatteryVoltage);
            _trendCurrentPoints.Add(_bT.BatteryCurrent);

            while (_trendVoltagePoints.Count > TrendPointLimit)
            {
                _trendVoltagePoints.RemoveAt(0);
                _trendCurrentPoints.RemoveAt(0);
            }
        }

        private void RefreshTrendChart()
        {
            _formsPlotTrend.Plot.Clear();
            _formsPlotTrend.Plot.Axes.SetLimitsX(1, TrendPointLimit);
            _formsPlotTrend.Plot.Axes.Right.IsVisible = true;

            (double voltageMin, double voltageMax) = CalculateTrendAxisRange(_trendVoltagePoints, 0, 30);
            (double currentMin, double currentMax) = CalculateTrendAxisRange(_trendCurrentPoints, -10, 30);
            _formsPlotTrend.Plot.Axes.SetLimitsY(voltageMin, voltageMax);
            _formsPlotTrend.Plot.Axes.SetLimitsY(currentMin, currentMax, _formsPlotTrend.Plot.Axes.Right);

            if (_trendVoltagePoints.Count == 0)
            {
                _formsPlotTrend.Refresh();
                return;
            }

            double[] xs = Enumerable.Range(1, _trendVoltagePoints.Count).Select(x => (double)x).ToArray();
            double[] voltageValues = _trendVoltagePoints.ToArray();
            double[] currentValues = _trendCurrentPoints.ToArray();
            _voltagePlot = _formsPlotTrend.Plot.Add.Scatter(xs, voltageValues);  //（X,Y）浮点数的坐标轴
            _voltagePlot.LegendText = "voltage";
            _voltagePlot.Color = ScottPlot.Colors.Blue;

            _currentPlot = _formsPlotTrend.Plot.Add.Scatter(xs, currentValues);
            _currentPlot.LegendText = "current";
            _currentPlot.Color = ScottPlot.Colors.Red;
            _currentPlot.Axes.YAxis = _formsPlotTrend.Plot.Axes.Right;

            _formsPlotTrend.Plot.Legend.IsVisible = false; //图列显示状态
            _formsPlotTrend.Plot.Legend.FontSize = 20;
            _formsPlotTrend.Refresh();
        }
        private (double Min, double Max) CalculateTrendAxisRange(List<double> values, double defaultMin, double defaultMax)
        {
            double min = defaultMin;
            double max = defaultMax;

            foreach (double value in values)
            {
                if (value < min)
                {
                    min = Math.Floor(value / 5.0) * 5.0;
                }

                if (value > max)
                {
                    max = Math.Ceiling(value / 5.0) * 5.0;
                }
            }

            if (max <= min)
            {
                max = min + 5.0;
            }

            return (min, max);
        }
        private void UpdateUiForFrame(uint canId)
        {
            switch (canId)
            {
                case TrendSourceFrameId: // 00440040：更新总压、总流、剩余电量、主回路/限流回路/加热状态、趋势曲线
                    UpdateFrame1Ui();      // 刷新总压、总流、剩余电量、主回路/限流回路/加热状态
                    AppendTrendPoint();    // 把当前总压和总流追加到折线图数据列表
                    RefreshTrendChart();   // 按最新数据列表重绘电压/电流曲线
                    break;
                case 0x00440041: // 00440041：更新单体1~4电压
                    UpdateFrame2Ui();
                    break;
                case 0x00440043: // 00440043：更新单体5~7电压、最高单体、最低单体
                    UpdateFrame3Ui();
                    break;
                case 0x00440044: // 00440044：更新温度和各类告警状态
                    UpdateFrame4Ui();
                    break;
            }
        }

        private void UpdateFrame1Ui()
        {
            dataGridView1[1, 0].Value = _bT.BatteryVoltage.ToString("F2");
            dataGridView1[1, 1].Value = _bT.BatteryCurrent.ToString("F2");
            dataGridView1[1, 2].Value = _bT.BatteryWh;

            SetStateIndicator(lblChargeMainState, "ChargeMainNormal", _bT.ChargeMainNormal, "充电回路闭合", "充电回路断开");
            SetStateIndicator(lblChargeLimitState, "ChargeLimitNormal", _bT.ChargeLimitNormal, "限流回路闭合", "限流回路断开");
            SetStateIndicator(lblHeatingState, "HeatingOn", _bT.HeatingOn, "加热闭合", "加热断开");

        }

        private void UpdateFrame2Ui()
        {
            dataGridView1[1, 6].Value = _bT.CellVoltage1.ToString("F3");
            dataGridView1[1, 7].Value = _bT.CellVoltage2.ToString("F3");
            dataGridView1[1, 8].Value = _bT.CellVoltage3.ToString("F3");
            dataGridView1[1, 9].Value = _bT.CellVoltage4.ToString("F3");
        }

        private void UpdateFrame3Ui()
        {
            dataGridView1[1, 10].Value = _bT.CellVoltage5.ToString("F3");
            dataGridView1[1, 11].Value = _bT.CellVoltage6.ToString("F3");
            dataGridView1[1, 12].Value = _bT.CellVoltage7.ToString("F3");
            dataGridView1[1, 13].Value = _bT.MaxCellIndex;
            dataGridView1[1, 14].Value = _bT.MinCellIndex;
        }

        private void UpdateFrame4Ui()
        {
            dataGridView1[1, 3].Value = _bT.BatteryTemp1;
            dataGridView1[1, 4].Value = _bT.BatteryTemp2;
            dataGridView1[1, 5].Value = _bT.BatteryTemp3;

            SetPackVoltageIndicator();
            SetAlarmIndicator(lblChargeOverCurrentAlarm, "ChargeOverCurrent", _bT.ChargeOverCurrent, "充电过流告警", "充电电流正常");
            SetAlarmIndicator(lblDischargeOverCurrentAlarm, "DischargeOverCurrent", _bT.DischargeOverCurrent, "放电过流告警", "放电电流正常");
            SetAlarmIndicator(lblHighTempAlarm, "BatteryHighTemp", _bT.BatteryHighTemp, "高温告警", "高温正常");
            SetAlarmIndicator(lblLowTempAlarm, "BatteryLowTemp", _bT.BatteryLowTemp, "低温告警", "低温正常");
            SetAlarmIndicator(lblTempDiffAlarm, "BatteryTempDiff", _bT.BatteryTempDiff, "温差告警", "温差正常");
            SetAlarmIndicator(lblVoltageDiffAlarm, "BatteryVoltageDiff", _bT.BatteryVoltageDiff, "压差告警", "压差正常");

            SetCellVoltageIndicator(lblCell1Alarm, "Cell1Voltage", 1, _bT.Cell1_OverVoltage, _bT.Cell1_UnderVoltage);
            SetCellVoltageIndicator(lblCell2Alarm, "Cell2Voltage", 2, _bT.Cell2_OverVoltage, _bT.Cell2_UnderVoltage);
            SetCellVoltageIndicator(lblCell3Alarm, "Cell3Voltage", 3, _bT.Cell3_OverVoltage, _bT.Cell3_UnderVoltage);
            SetCellVoltageIndicator(lblCell4Alarm, "Cell4Voltage", 4, _bT.Cell4_OverVoltage, _bT.Cell4_UnderVoltage);
            SetCellVoltageIndicator(lblCell5Alarm, "Cell5Voltage", 5, _bT.Cell5_OverVoltage, _bT.Cell5_UnderVoltage);
            SetCellVoltageIndicator(lblCell6Alarm, "Cell6Voltage", 6, _bT.Cell6_OverVoltage, _bT.Cell6_UnderVoltage);
            SetCellVoltageIndicator(lblCell7Alarm, "Cell7Voltage", 7, _bT.Cell7_OverVoltage, _bT.Cell7_UnderVoltage);
        }

        private void SetStateIndicator(Label label, string key, bool isNormal, string normalText, string abnormalText)
        {
            string text = isNormal ? normalText : abnormalText;
            label.Text = text;
            label.BackColor = isNormal ? Color.LightGreen : Color.Gainsboro;
            AddLogIfChanged(key, text, isNormal ? "状态闭合" : "状态断开");
        }

        private void SetAlarmIndicator(Label label, string key, bool isAlarm, string alarmText, string normalText)
        {
            string text = isAlarm ? alarmText : normalText;
            label.Text = text;
            label.BackColor = isAlarm ? Color.LightCoral : Color.LightGreen;
            AddLogIfChanged(key, text, isAlarm ? "告警触发" : "告警恢复");
        }

        private void SetPackVoltageIndicator()
        {
            string text;
            bool isAlarm = _bT.BatteryOverVoltage || _bT.BatteryUnderVoltage;

            if (_bT.BatteryOverVoltage)
            {
                text = "电池组过压告警";
            }
            else if (_bT.BatteryUnderVoltage)
            {
                text = "电池组欠压告警";
            }
            else
            {
                text = "电池组电压正常";
            }

            string remark = isAlarm ? "告警触发" : "告警恢复";
            if (_bT.BatteryOverVoltage)
            {
                remark = $"告警触发({_bT.BatteryVoltage:F1}V>{PackOverVoltageThreshold:F1}V)";
            }

            lblPackOverVoltageAlarm.Text = text;
            lblPackOverVoltageAlarm.BackColor = isAlarm ? Color.LightCoral : Color.LightGreen;
            AddLogIfChanged("PackVoltage", text, remark);
        }

        private void SetCellVoltageIndicator(Label label, string key, int cellIndex, bool overVoltage, bool underVoltage)
        {
            string text;
            bool isAlarm = overVoltage || underVoltage;

            if (overVoltage && underVoltage)
            {
                text = $"单压{cellIndex}过/欠压";
            }
            else if (overVoltage)
            {
                text = $"单压{cellIndex}过压";
            }
            else if (underVoltage)
            {
                text = $"单压{cellIndex}欠压";
            }
            else
            {
                text = $"单压{cellIndex}正常";
            }

            label.Text = text;
            label.BackColor = isAlarm ? Color.LightCoral : Color.LightGreen;
            AddLogIfChanged(key, text, isAlarm ? "告警触发" : "告警恢复");
        }

        private void AddLogIfChanged(string key, string text, string remark)
        {
            if (_lastIndicatorStates.TryGetValue(key, out string? oldText) && oldText != text)
            {
                DateTime now = DateTime.Now;
                dataGridViewLog.Rows.Insert(0, now.ToString("MM-dd HH:mm:ss"), text, remark);

                try
                {
                    _statusLogRepository?.SaveLog(new StatusLogEntry
                    {
                        Timestamp = now,
                        Key = key,
                        Text = text,
                        Remark = remark
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"保存状态/告警日志失败: {ex.Message}");
                }
            }

            _lastIndicatorStates[key] = text;
        }

        private void UpdateConnectionStatus(string statusText)
        {
            string lastReceiveText = _commStatistics.LastReceiveTime == DateTime.MinValue
                ? "--"
                : _commStatistics.LastReceiveTime.ToString("MM-dd HH:mm:ss");

            toolStripStatusLabel1.Text = $"{statusText}  RX: {_commStatistics.ReceiveCount}  TX: {_commStatistics.SendCount}  最后接收: {lastReceiveText}";
        }

        private void ResetAlarmIndicatorsToIdle()
        {
            SetAllAlarmIndicatorColors(Color.Gainsboro);//浅灰
        }
        private void SetAllAlarmIndicatorColors(Color backColor)
        {
            Label[] indicators =
            {
                lblPackOverVoltageAlarm,
                lblChargeOverCurrentAlarm,
                lblDischargeOverCurrentAlarm,
                lblHighTempAlarm,
                lblLowTempAlarm,
                lblTempDiffAlarm,
                lblVoltageDiffAlarm,
                lblCell1Alarm,
                lblCell2Alarm,
                lblCell3Alarm,
                lblCell4Alarm,
                lblCell5Alarm,
                lblCell6Alarm,
                lblCell7Alarm,
                lblChargeMainState,
                lblChargeLimitState,
                lblHeatingState
            };

            foreach (Label indicator in indicators)
            {
                indicator.BackColor = backColor;
            }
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
        
    }
}

