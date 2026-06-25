using System.ComponentModel;

namespace W12_EPS_Battery
{
    public partial class MainForm
    {
        private const int BmsValueColumnIndex = 1;
        private const int RowBatteryVoltage = 0;
        private const int RowBatteryCurrent = 1;
        private const int RowBatteryWh = 2;
        private const int RowBatteryTemp1 = 3;
        private const int RowBatteryTemp2 = 4;
        private const int RowBatteryTemp3 = 5;
        private const int RowCellVoltage1 = 6;
        private const int RowCellVoltage2 = 7;
        private const int RowCellVoltage3 = 8;
        private const int RowCellVoltage4 = 9;
        private const int RowCellVoltage5 = 10;
        private const int RowCellVoltage6 = 11;
        private const int RowCellVoltage7 = 12;
        private const int RowMaxCellIndex = 13;
        private const int RowMinCellIndex = 14;
        private const int RowFirmwareVersion = 15;
        private const int TrendPointLimit = 50;
        private const double PackOverVoltageThreshold = 29.4;
        private readonly System.Windows.Forms.Timer _timerTrendRefresh = new System.Windows.Forms.Timer();
        private readonly List<double> _trendVoltagePoints = new List<double>();
        private readonly List<double> _trendCurrentPoints = new List<double>();
        private readonly ScottPlot.WinForms.FormsPlot _formsPlotTrend = new ScottPlot.WinForms.FormsPlot();
        private readonly TableLayoutPanel _trendLayoutPanel = new TableLayoutPanel();
        private readonly FlowLayoutPanel _trendSummaryPanel = new FlowLayoutPanel();
        private readonly Label _lblTrendVoltage = new Label();
        private readonly Label _lblTrendCurrent = new Label();
        private ScottPlot.Plottables.Scatter? _voltagePlot;
        private ScottPlot.Plottables.Scatter? _currentPlot;
        private bool _trendChartDirty;
        private readonly Dictionary<string, string> _lastIndicatorStates = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _defaultStateTexts = new Dictionary<string, string>();

        private void InitializeRealtimeState()
        {
            _telemetry.PropertyChanged += OnTelemetryPropertyChanged;
            InitializeDefaultStateTexts();
        }

        private void InitializeDefaultStateTexts()
        {
            _defaultStateTexts.Clear();
            _defaultStateTexts["ChargeMainNormal"] = "充电回路断开";
            _defaultStateTexts["ChargeLimitNormal"] = "限流回路断开";
            _defaultStateTexts["HeatingOn"] = "加热断开";
            _defaultStateTexts["ChargeOverCurrent"] = "充电电流正常";
            _defaultStateTexts["DischargeOverCurrent"] = "放电电流正常";
            _defaultStateTexts["BatteryHighTemp"] = "高温正常";
            _defaultStateTexts["BatteryLowTemp"] = "低温正常";
            _defaultStateTexts["BatteryTempDiff"] = "温差正常";
            _defaultStateTexts["BatteryVoltageDiff"] = "压差正常";
            _defaultStateTexts["PackVoltage"] = "电池组电压正常";
            _defaultStateTexts["Cell1Voltage"] = "单压1正常";
            _defaultStateTexts["Cell2Voltage"] = "单压2正常";
            _defaultStateTexts["Cell3Voltage"] = "单压3正常";
            _defaultStateTexts["Cell4Voltage"] = "单压4正常";
            _defaultStateTexts["Cell5Voltage"] = "单压5正常";
            _defaultStateTexts["Cell6Voltage"] = "单压6正常";
            _defaultStateTexts["Cell7Voltage"] = "单压7正常";
        }

        private void InitializeTelemetryGrid()
        {
            dataGridViewBMS.Rows.Clear();
            dataGridViewBMS.Rows.Add("总电压", "--", "V");
            dataGridViewBMS.Rows.Add("总电流", "--", "A");
            dataGridViewBMS.Rows.Add("剩余电量", "--", "Wh");
            dataGridViewBMS.Rows.Add("温度1", "--", "℃");
            dataGridViewBMS.Rows.Add("温度2", "--", "℃");
            dataGridViewBMS.Rows.Add("温度3", "--", "℃");
            dataGridViewBMS.Rows.Add("单体1电压", "--", "V");
            dataGridViewBMS.Rows.Add("单体2电压", "--", "V");
            dataGridViewBMS.Rows.Add("单体3电压", "--", "V");
            dataGridViewBMS.Rows.Add("单体4电压", "--", "V");
            dataGridViewBMS.Rows.Add("单体5电压", "--", "V");
            dataGridViewBMS.Rows.Add("单体6电压", "--", "V");
            dataGridViewBMS.Rows.Add("单体7电压", "--", "V");
            dataGridViewBMS.Rows.Add("最高单体", "--", "#");
            dataGridViewBMS.Rows.Add("最低单体", "--", "#");
            dataGridViewBMS.Rows.Add("版本号", "--", "#");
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

        private void InitializeTrendChart()
        {
            panelTrendPlaceholder.Controls.Clear();
            panelTrendPlaceholder.BorderStyle = BorderStyle.None;
            InitializeTrendSummaryPanel();
            _trendLayoutPanel.SuspendLayout();
            _trendLayoutPanel.Controls.Clear();
            _trendLayoutPanel.ColumnCount = 1;
            _trendLayoutPanel.RowCount = 2;
            _trendLayoutPanel.Dock = DockStyle.Fill;
            _trendLayoutPanel.Margin = new Padding(0);
            _trendLayoutPanel.Padding = new Padding(0);
            _trendLayoutPanel.RowStyles.Clear();
            _trendLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _trendLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _formsPlotTrend.Dock = DockStyle.Fill;
            _trendLayoutPanel.Controls.Add(_trendSummaryPanel, 0, 0);
            _trendLayoutPanel.Controls.Add(_formsPlotTrend, 0, 1);
            _trendLayoutPanel.ResumeLayout();
            panelTrendPlaceholder.Controls.Add(_trendLayoutPanel);
            _formsPlotTrend.UserInputProcessor.DoubleLeftClickBenchmark(false);

            _formsPlotTrend.Plot.Title("");
            _formsPlotTrend.Plot.Axes.Bottom.Label.Text = "";
            _formsPlotTrend.Plot.Axes.Left.Label.Text = "Voltage (V)";
            _formsPlotTrend.Plot.Axes.Right.Label.Text = "Current (A)";
            _formsPlotTrend.Plot.Axes.Right.IsVisible = true;
            UpdateTrendSummaryDisplay();
        }

        private void InitializeTrendSummaryPanel()
        {
            _trendSummaryPanel.SuspendLayout();
            _trendSummaryPanel.Controls.Clear();
            _trendSummaryPanel.Dock = DockStyle.Fill;
            _trendSummaryPanel.FlowDirection = FlowDirection.LeftToRight;
            _trendSummaryPanel.WrapContents = false;
            _trendSummaryPanel.AutoSize = true;
            _trendSummaryPanel.Padding = new Padding(8, 6, 8, 2);
            _trendSummaryPanel.Margin = new Padding(0);

            ConfigureTrendSummaryLabel(_lblTrendVoltage, Color.FromArgb(30, 64, 175));
            ConfigureTrendSummaryLabel(_lblTrendCurrent, Color.FromArgb(185, 28, 28));

            _trendSummaryPanel.Controls.Add(_lblTrendVoltage);
            _trendSummaryPanel.Controls.Add(_lblTrendCurrent);
            _trendSummaryPanel.ResumeLayout();
        }

        private static void ConfigureTrendSummaryLabel(Label label, Color foreColor)
        {
            label.AutoSize = true;
            label.Margin = new Padding(0, 0, 20, 0);
            label.Padding = new Padding(8, 4, 8, 4);
            label.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label.ForeColor = foreColor;
            label.BackColor = Color.FromArgb(245, 247, 250);
        }

        private void InitializeTrendRefreshTimer()
        {
            _timerTrendRefresh.Interval = 50;
            _timerTrendRefresh.Tick += timer_trendRefresh_Tick;
            _timerTrendRefresh.Start();
        }

        private void ProcessFrames(List<CanFrame> frames)
        {
            _dataDisplayService.ProcessFrames(frames);
            MarkTrendDirtyIfNeeded(frames);
        }

        private void OnCanFramesReceived(List<CanFrame> frames)
        {
            MarkTrendDirtyIfNeeded(frames);
            UpdateConnectionStatus("已连接");
        }

        private void OnTelemetryPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(() => OnTelemetryPropertyChanged(sender, e));
                return;
            }

            if (string.IsNullOrWhiteSpace(e.PropertyName))
            {
                return;
            }

            UpdateTelemetryGridValue(e.PropertyName);
            UpdateStateIndicator(e.PropertyName);
            UpdateVoltageAlarmIndicator(e.PropertyName);
        }

        private void UpdateTelemetryGridValue(string propertyName)
        {
            switch (propertyName)
            {
                case nameof(BatteryTelemetry.BatteryVoltage):
                    SetTelemetryGridValue(RowBatteryVoltage, _telemetry.BatteryVoltageDisplay);
                    UpdateTrendSummaryDisplay();
                    break;
                case nameof(BatteryTelemetry.BatteryCurrent):
                    SetTelemetryGridValue(RowBatteryCurrent, _telemetry.BatteryCurrentDisplay);
                    UpdateTrendSummaryDisplay();
                    break;
                case nameof(BatteryTelemetry.BatteryWh):
                    SetTelemetryGridValue(RowBatteryWh, _telemetry.BatteryWh);
                    break;
                case nameof(BatteryTelemetry.BatteryTemp1):
                    SetTelemetryGridValue(RowBatteryTemp1, _telemetry.BatteryTemp1);
                    break;
                case nameof(BatteryTelemetry.BatteryTemp2):
                    SetTelemetryGridValue(RowBatteryTemp2, _telemetry.BatteryTemp2);
                    break;
                case nameof(BatteryTelemetry.BatteryTemp3):
                    SetTelemetryGridValue(RowBatteryTemp3, _telemetry.BatteryTemp3);
                    break;
                case nameof(BatteryTelemetry.CellVoltage1):
                    SetTelemetryGridValue(RowCellVoltage1, _telemetry.CellVoltage1.ToString("F3"));
                    break;
                case nameof(BatteryTelemetry.CellVoltage2):
                    SetTelemetryGridValue(RowCellVoltage2, _telemetry.CellVoltage2.ToString("F3"));
                    break;
                case nameof(BatteryTelemetry.CellVoltage3):
                    SetTelemetryGridValue(RowCellVoltage3, _telemetry.CellVoltage3.ToString("F3"));
                    break;
                case nameof(BatteryTelemetry.CellVoltage4):
                    SetTelemetryGridValue(RowCellVoltage4, _telemetry.CellVoltage4.ToString("F3"));
                    break;
                case nameof(BatteryTelemetry.CellVoltage5):
                    SetTelemetryGridValue(RowCellVoltage5, _telemetry.CellVoltage5.ToString("F3"));
                    break;
                case nameof(BatteryTelemetry.CellVoltage6):
                    SetTelemetryGridValue(RowCellVoltage6, _telemetry.CellVoltage6.ToString("F3"));
                    break;
                case nameof(BatteryTelemetry.CellVoltage7):
                    SetTelemetryGridValue(RowCellVoltage7, _telemetry.CellVoltage7.ToString("F3"));
                    break;
                case nameof(BatteryTelemetry.MaxCellIndex):
                    SetTelemetryGridValue(RowMaxCellIndex, _telemetry.MaxCellIndex);
                    break;
                case nameof(BatteryTelemetry.MinCellIndex):
                    SetTelemetryGridValue(RowMinCellIndex, _telemetry.MinCellIndex);
                    break;
                case nameof(BatteryTelemetry.FirmwareVersion):
                    SetTelemetryGridValue(RowFirmwareVersion, _telemetry.FirmwareVersion);
                    break;
            }
        }

        private void UpdateStateIndicator(string propertyName)
        {
            switch (propertyName)
            {
                case nameof(BatteryTelemetry.ChargeMainNormal):
                    SetStateIndicator(lblChargeMainState, "ChargeMainNormal", _telemetry.ChargeMainNormal, "充电回路闭合", "充电回路断开");
                    break;
                case nameof(BatteryTelemetry.ChargeLimitNormal):
                    SetStateIndicator(lblChargeLimitState, "ChargeLimitNormal", _telemetry.ChargeLimitNormal, "限流回路闭合", "限流回路断开");
                    break;
                case nameof(BatteryTelemetry.HeatingOn):
                    SetStateIndicator(lblHeatingState, "HeatingOn", _telemetry.HeatingOn, "加热闭合", "加热断开");
                    break;
                case nameof(BatteryTelemetry.ChargeOverCurrent):
                    SetAlarmIndicator(lblChargeOverCurrentAlarm, "ChargeOverCurrent", _telemetry.ChargeOverCurrent, "充电过流告警", "充电电流正常");
                    break;
                case nameof(BatteryTelemetry.DischargeOverCurrent):
                    SetAlarmIndicator(lblDischargeOverCurrentAlarm, "DischargeOverCurrent", _telemetry.DischargeOverCurrent, "放电过流告警", "放电电流正常");
                    break;
                case nameof(BatteryTelemetry.BatteryHighTemp):
                    SetAlarmIndicator(lblHighTempAlarm, "BatteryHighTemp", _telemetry.BatteryHighTemp, "高温告警", "高温正常");
                    break;
                case nameof(BatteryTelemetry.BatteryLowTemp):
                    SetAlarmIndicator(lblLowTempAlarm, "BatteryLowTemp", _telemetry.BatteryLowTemp, "低温告警", "低温正常");
                    break;
                case nameof(BatteryTelemetry.BatteryTempDiff):
                    SetAlarmIndicator(lblTempDiffAlarm, "BatteryTempDiff", _telemetry.BatteryTempDiff, "温差告警", "温差正常");
                    break;
                case nameof(BatteryTelemetry.BatteryVoltageDiff):
                    SetAlarmIndicator(lblVoltageDiffAlarm, "BatteryVoltageDiff", _telemetry.BatteryVoltageDiff, "压差告警", "压差正常");
                    break;
            }
        }

        private void UpdateVoltageAlarmIndicator(string propertyName)
        {
            switch (propertyName)
            {
                case nameof(BatteryTelemetry.BatteryOverVoltage):
                case nameof(BatteryTelemetry.BatteryUnderVoltage):
                    SetPackVoltageIndicator();
                    break;
                case nameof(BatteryTelemetry.Cell1_OverVoltage):
                case nameof(BatteryTelemetry.Cell1_UnderVoltage):
                    SetCellVoltageIndicator(lblCell1Alarm, "Cell1Voltage", 1, _telemetry.Cell1_OverVoltage, _telemetry.Cell1_UnderVoltage);
                    break;
                case nameof(BatteryTelemetry.Cell2_OverVoltage):
                case nameof(BatteryTelemetry.Cell2_UnderVoltage):
                    SetCellVoltageIndicator(lblCell2Alarm, "Cell2Voltage", 2, _telemetry.Cell2_OverVoltage, _telemetry.Cell2_UnderVoltage);
                    break;
                case nameof(BatteryTelemetry.Cell3_OverVoltage):
                case nameof(BatteryTelemetry.Cell3_UnderVoltage):
                    SetCellVoltageIndicator(lblCell3Alarm, "Cell3Voltage", 3, _telemetry.Cell3_OverVoltage, _telemetry.Cell3_UnderVoltage);
                    break;
                case nameof(BatteryTelemetry.Cell4_OverVoltage):
                case nameof(BatteryTelemetry.Cell4_UnderVoltage):
                    SetCellVoltageIndicator(lblCell4Alarm, "Cell4Voltage", 4, _telemetry.Cell4_OverVoltage, _telemetry.Cell4_UnderVoltage);
                    break;
                case nameof(BatteryTelemetry.Cell5_OverVoltage):
                case nameof(BatteryTelemetry.Cell5_UnderVoltage):
                    SetCellVoltageIndicator(lblCell5Alarm, "Cell5Voltage", 5, _telemetry.Cell5_OverVoltage, _telemetry.Cell5_UnderVoltage);
                    break;
                case nameof(BatteryTelemetry.Cell6_OverVoltage):
                case nameof(BatteryTelemetry.Cell6_UnderVoltage):
                    SetCellVoltageIndicator(lblCell6Alarm, "Cell6Voltage", 6, _telemetry.Cell6_OverVoltage, _telemetry.Cell6_UnderVoltage);
                    break;
                case nameof(BatteryTelemetry.Cell7_OverVoltage):
                case nameof(BatteryTelemetry.Cell7_UnderVoltage):
                    SetCellVoltageIndicator(lblCell7Alarm, "Cell7Voltage", 7, _telemetry.Cell7_OverVoltage, _telemetry.Cell7_UnderVoltage);
                    break;
            }
        }

        private void SetTelemetryGridValue(int rowIndex, object? value)
        {
            dataGridViewBMS[BmsValueColumnIndex, rowIndex].Value = value;
        }

        private void timer_trendRefresh_Tick(object? sender, EventArgs e)
        {
            if (!_trendChartDirty)
            {
                return;
            }

            _trendChartDirty = false;
            AppendTrendPoint();
            RefreshTrendChart();
        }

        private void AppendTrendPoint()
        {
            _trendVoltagePoints.Add(_telemetry.BatteryVoltage);
            _trendCurrentPoints.Add(_telemetry.BatteryCurrent);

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

            (double voltageMin, double voltageMax) = CalculateTrendAxisRange(_trendVoltagePoints, 20, 30);
            (double currentMin, double currentMax) = CalculateTrendAxisRange(_trendCurrentPoints, -5, 5);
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

            _voltagePlot = _formsPlotTrend.Plot.Add.Scatter(xs, voltageValues);
            _voltagePlot.LegendText = "voltage";
            _voltagePlot.Color = ScottPlot.Colors.Blue;
            _voltagePlot.LineWidth = 3;
            _voltagePlot.MarkerSize = 0;

            _currentPlot = _formsPlotTrend.Plot.Add.Scatter(xs, currentValues);
            _currentPlot.LegendText = "current";
            _currentPlot.Color = ScottPlot.Colors.Red;
            _currentPlot.Axes.YAxis = _formsPlotTrend.Plot.Axes.Right;
            _currentPlot.LineWidth = 2;
            _currentPlot.MarkerSize = 0;
            _currentPlot.LinePattern = new ScottPlot.LinePattern([8, 6], 0, "Dashed");

            _formsPlotTrend.Plot.Legend.IsVisible = false;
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

        private void MarkTrendDirtyIfNeeded(IEnumerable<CanFrame> frames)
        {
            foreach (CanFrame frame in frames)
            {
                if (frame.CanId == Constants.Frame_VoltageCurrent)
                {
                    _trendChartDirty = true;
                    return;
                }
            }
        }

        private void SetStateIndicator(Label label, string key, bool isNormal, string normalText, string abnormalText)
        {
            string text = isNormal ? normalText : abnormalText;
            label.Text = text;
            label.BackColor = isNormal ? IndicatorNormalColor : IndicatorIdleColor;
            AddLogIfChanged(key, text, isNormal ? "状态闭合" : "状态断开");
        }

        private void SetAlarmIndicator(Label label, string key, bool isAlarm, string alarmText, string normalText)
        {
            string text = isAlarm ? alarmText : normalText;
            label.Text = text;
            label.BackColor = isAlarm ? IndicatorAlertColor : IndicatorNormalColor;
            AddLogIfChanged(key, text, isAlarm ? "告警触发" : "告警恢复");
        }

        private void SetPackVoltageIndicator()
        {
            string text;
            bool isAlarm = _telemetry.BatteryOverVoltage || _telemetry.BatteryUnderVoltage;

            if (_telemetry.BatteryOverVoltage)
            {
                text = "电池组过压告警";
            }
            else if (_telemetry.BatteryUnderVoltage)
            {
                text = "电池组欠压告警";
            }
            else
            {
                text = "电池组电压正常";
            }

            string remark = isAlarm ? "告警触发" : "告警恢复";
            if (_telemetry.BatteryOverVoltage)
            {
                remark = $"告警触发({_telemetry.BatteryVoltage:F1}V>{PackOverVoltageThreshold:F1}V)";
            }

            lblPackOverVoltageAlarm.Text = text;
            lblPackOverVoltageAlarm.BackColor = isAlarm ? IndicatorAlertColor : IndicatorNormalColor;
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
            label.BackColor = isAlarm ? IndicatorAlertColor : IndicatorNormalColor;
            AddLogIfChanged(key, text, isAlarm ? "告警触发" : "告警恢复");
        }

        private void AddLogIfChanged(string key, string text, string remark)
        {
            bool isFirstTime = !_lastIndicatorStates.ContainsKey(key);
            bool shouldLog = false;

            if (isFirstTime)
            {
                _defaultStateTexts.TryGetValue(key, out string? defaultText);
                shouldLog = defaultText == null || text != defaultText;
            }
            else if (_lastIndicatorStates.TryGetValue(key, out string? oldText) && oldText != text)
            {
                shouldLog = true;
            }

            if (shouldLog)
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
            SetAllAlarmIndicatorColors(IndicatorIdleColor);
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

        private void btnRandomData_Click(object sender, EventArgs e)
        {
            List<CanFrame> frames = _randomFrame.CreateRandomTelemetryFrames();
            RecordReceivedFrameStatistics(frames);
            _recordingService?.RecordFrames(frames);
            ProcessFrames(frames);
            UpdateConnectionStatus("随机数据");
        }

        private void UpdateRecordCountDisplay()
        {
            if (lblRecordCount.InvokeRequired)
            {
                lblRecordCount.Invoke((Action)UpdateRecordCountDisplay);
                return;
            }

            lblRecordCount.Text = $"已记录:\n{_recordedFrameCount} 帧";
        }

        private void btnRefreshData_Click(object sender, EventArgs e)
        {
            ResetTelemetryGridValues();
            ResetTrendChartData();
            ResetTelemetryBinding();
            UpdateRecordCountDisplay();
            SystemLogger.Info(nameof(MainForm), "实时数据已刷新");
            UpdateConnectionStatus("已刷新");
        }

        private void RecordReceivedFrameStatistics(IEnumerable<CanFrame> frames)
        {
            foreach (CanFrame frame in frames)
            {
                _commStatistics.RecordReceive();
            }
        }

        private void ResetTelemetryGridValues()
        {
            foreach (DataGridViewRow row in dataGridViewBMS.Rows)
            {
                if (!row.IsNewRow)
                {
                    row.Cells[BmsValueColumnIndex].Value = "--";
                }
            }
        }

        private void ResetTrendChartData()
        {
            _trendVoltagePoints.Clear();
            _trendCurrentPoints.Clear();
            RefreshTrendChart();
            UpdateTrendSummaryDisplay();
        }

        private void ResetTelemetryBinding()
        {
            _telemetry.PropertyChanged -= OnTelemetryPropertyChanged;
            _telemetry = new BatteryTelemetry();
            _telemetry.PropertyChanged += OnTelemetryPropertyChanged;
            _dataDisplayService.ReplaceTelemetry(_telemetry);
            UpdateTrendSummaryDisplay();
        }

        private void UpdateTrendSummaryDisplay()
        {
            _lblTrendVoltage.Text = $"电压  实线  {_telemetry.BatteryVoltageDisplay} V";
            _lblTrendCurrent.Text = $"电流  虚线  {_telemetry.BatteryCurrentDisplay} A";
        }
    }
}
