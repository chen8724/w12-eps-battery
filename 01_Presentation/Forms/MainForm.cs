using W12_EPS_Battery.Services;

namespace W12_EPS_Battery
{
    public partial class MainForm : Form
    {
        private static bool IsInDesignMode => System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;
        private readonly CanDevice _canDevice = new CanDevice();
        private readonly CanSessionService _canSessionService;
        private readonly DataDisplayService _dataDisplayService;
        private readonly RecordingService? _recordingService;
        private BatteryTelemetry _telemetry = new BatteryTelemetry();
        private readonly RandomFrameGenerator _randomFrame = new RandomFrameGenerator();
        private readonly CanConfig _canConfig = new CanConfig();
        private readonly CanFrameHistoryService? _canFrameHistory;
        private readonly StatusLogRepository? _statusLogRepository;
        private readonly CommStatistics _commStatistics = new CommStatistics();  //统计收发次数和最后接收时间

        private readonly CanUpgrader _canUpgrader;//debug界面的升级
        private long _recordedFrameCount = 0;

        public MainForm()
        {
            InitializeComponent();  //设计器
            _canSessionService = new CanSessionService(_canDevice, _commStatistics);
            _dataDisplayService = new DataDisplayService(_telemetry);
            if (!IsInDesignMode)
            {
                DataStorePathSettings.InitializeRuntimePaths();
                _canFrameHistory = new CanFrameHistoryService();
                _statusLogRepository = new StatusLogRepository();
                _recordingService = new RecordingService(_canFrameHistory);
            }
            //初始化
            InitializeSelectorControls();

            InitializeTelemetryGrid();  //DGVbms表格初始化
            InitializeRealtimeState();  //状态
            //InitializeLog();        //查询sql数据的日志记录
            dataGridViewLog.Rows.Clear();//清空日志 只看本次打开上位机的日志
            InitializeHistoryPage();//历史查询页
            if (!IsInDesignMode)
            {
                InitializeTrendChart();//折线图
                InitializeTrendRefreshTimer();//初始化曲线刷新节流计时器
            }

            ApplyIndustrialTheme();
            ApplyDisconnectedUiState("未连接");
            SetRecordingUiState(false);

            dtpStartTime.Value = DateTime.Today.AddDays(-7);
            dtpEndTime.Value = DateTime.Now;
            LoadSourceFilter();
            RefreshSystemLog();

            _canUpgrader = new CanUpgrader(_canDevice);
            WireSessionServices();
        }

        private void InitializeSelectorControls()
        {
            cB_BaudRate.Items.Add("125k");
            cB_BaudRate.Items.Add("250k");
            cB_BaudRate.Items.Add("500k");
            cB_BaudRate.Items.Add("1M");
            cB_BaudRate.SelectedIndex = 2;

            cmbLevelFilter.SelectedIndex = 0;
            cmbSourceFilter.SelectedIndex = 0;

            cB_CanInd.Items.Add(0);
            cB_CanInd.Items.Add(1);
            cB_CanInd.SelectedIndex = 0;

            if (cmbRecordInterval.Items.Count > 0)
            {
                cmbRecordInterval.SelectedIndex = 0;
            }
        }

        private void WireSessionServices()
        {
            _canSessionService.FrameReceived += OnCanFramesReceived;
            _canSessionService.ConnectionStateChanged += OnCanConnectionStateChanged;
            _canSessionService.ActivityUpdated += OnCanActivityUpdated;
            _dataDisplayService.SubscribeTo(_canSessionService);
            if (_recordingService != null)
            {
                _recordingService.RecordCountChanged += OnRecordCountChanged;
                _recordingService.SubscribeTo(_canSessionService);
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (!_canSessionService.IsConnected)
            {
                _canConfig.CanInd = (uint)cB_CanInd.SelectedIndex; //获取通道
                _canConfig.BaudRate = ConvertBaudRateToInt(cB_BaudRate.SelectedItem!.ToString()!); //获取波特率
                _canSessionService.Connect(_canConfig);

                if (_canSessionService.IsConnected)
                {
                    SystemLogger.Info(nameof(MainForm), $"CAN连接成功，通道={_canConfig.CanInd}，波特率={_canConfig.BaudRate}");
                    _canSessionService.Start();
                }
                else
                {
                    SystemLogger.Error(nameof(MainForm), $"CAN连接失败，通道={_canConfig.CanInd}，波特率={_canConfig.BaudRate}");
                    ApplyConnectFailedUiState();
                    MessageBox.Show("can 连接失败 请检查can设备连接！", "连接错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            _canSessionService.Disconnect();
            SystemLogger.Info(nameof(MainForm), "CAN连接已断开");
        }

        private void OnCanConnectionStateChanged(bool isConnected)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => OnCanConnectionStateChanged(isConnected)));
                return;
            }

            if (isConnected)
            {
                ApplyConnectedUiState();
                return;
            }

            ApplyDisconnectedUiState("已断开");
        }

        private void OnCanActivityUpdated()
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)OnCanActivityUpdated);
                return;
            }

            UpdateConnectionStatus(_canSessionService.IsConnected ? "已连接" : "已断开");
        }

        private void OnRecordCountChanged(int count)
        {
            _recordedFrameCount = count;
            UpdateRecordCountDisplay();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timerTrendRefresh.Stop();
            _canSessionService.FrameReceived -= OnCanFramesReceived;
            _canSessionService.ConnectionStateChanged -= OnCanConnectionStateChanged;
            _canSessionService.ActivityUpdated -= OnCanActivityUpdated;
            _dataDisplayService.UnsubscribeFrom(_canSessionService);
            _recordingService?.UnsubscribeFrom(_canSessionService);
            _recordingService?.Dispose();
            _dataDisplayService.Dispose();
            _canSessionService.Dispose();
            _canFrameHistory?.Dispose();
            _statusLogRepository?.Dispose();
            base.OnFormClosed(e);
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

        private void btnStartRecord_Click(object? sender, EventArgs e)
        {
            if (_recordingService?.IsRecording == true) return;

            if (!_canSessionService.IsConnected)
            {
                MessageBox.Show("请先连接 CAN 设备", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _recordedFrameCount = 0;
            SetRecordingUiState(true);
            UpdateRecordCountDisplay();

            string mode = radioRecordByFrame.Checked ? "Frame" : "Time";
            int parameter = radioRecordByFrame.Checked ? 1 : GetIntervalSeconds();
            _recordingService?.Start(_canConfig.CanInd, mode, parameter);

            SystemLogger.Info(nameof(MainForm), $"开始记录历史帧，模式: {(radioRecordByFrame.Checked ? "按帧" : "按时间")}");
        }

        private void btnStopRecord_Click(object? sender, EventArgs e)
        {
            if (_recordingService?.IsRecording != true) return;

            _recordingService.Stop();
            SetRecordingUiState(false);

            string mode = radioRecordByFrame.Checked ? "按帧" : "按时间";
            MessageBox.Show(
                $"记录已停止！\n\n记录模式：{mode}\n总记录帧数：{_recordedFrameCount} 帧",
                "记录统计",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            SystemLogger.Info(nameof(MainForm), $"停止记录历史帧，共记录 {_recordedFrameCount} 帧");
        }

        private void RadioRecordMode_CheckedChanged(object? sender, EventArgs e)
        {
            cmbRecordInterval.Enabled = _recordingService?.IsRecording != true;
        }

        private int GetIntervalSeconds()
        {
            return cmbRecordInterval.SelectedItem?.ToString() switch
            {
                "10秒" => 10,
                "30秒" => 30,
                "1分钟" => 60,
                "3分钟" => 180,
                "5分钟" => 300,
                "10分钟" => 600,
                "30分钟" => 1800,
                "1小时" => 3600,
                _ => 60
            };
        }

        private void ApplyConnectedUiState()
        {
            btnConnect.Text = "断开CAN";
            btnConnect.BackColor = Color.Green;
            btnConnect.ForeColor = Color.White;
            UpdateConnectionStatus("已连接");
        }

        private void ApplyDisconnectedUiState(string statusText)
        {
            btnConnect.Text = "连接CAN";
            ResetConnectButtonAppearance();
            ResetAlarmIndicatorsToIdle();
            UpdateConnectionStatus(statusText);
        }

        private void ApplyConnectFailedUiState()
        {
            btnConnect.Text = "连接CAN";
            btnConnect.BackColor = Color.IndianRed;
            btnConnect.ForeColor = Color.White;
            ResetAlarmIndicatorsToIdle();
            UpdateConnectionStatus("连接失败");
        }

        private void SetRecordingUiState(bool isRecording)
        {
            btnStartRecord.Text = isRecording ? "记录中" : "开始记录";
            btnStartRecord.BackColor = isRecording ? Color.Green : SystemColors.Control;
            btnStartRecord.ForeColor = isRecording ? Color.White : SystemColors.ControlText;
            btnStartRecord.Enabled = !isRecording;

            btnStopRecord.Enabled = isRecording;
            btnStopRecord.BackColor = SystemColors.Control;
            btnStopRecord.ForeColor = SystemColors.ControlText;

            radioRecordByFrame.Enabled = !isRecording;
            radioRecordByTime.Enabled = !isRecording;
            cmbRecordInterval.Enabled = !isRecording;
        }
    }
}
