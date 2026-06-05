namespace W12_EPS_Battery
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            timer_rec = new System.Windows.Forms.Timer(components);
            statusStrip1 = new StatusStrip();
            toolStripSplitButton1 = new ToolStripSplitButton();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            tabPageDebug = new TabPage();
            panelDebugPlaceholder = new Panel();
            tableLayoutPanel12 = new TableLayoutPanel();
            panel2 = new Panel();
            txtUpgradePath = new TextBox();
            butLogClear = new Button();
            btnStartUpgrade = new Button();
            txtUpgradeLog = new RichTextBox();
            btnBrowseFile = new Button();
            progressBarUpgrade = new ProgressBar();
            label1 = new Label();
            panel3 = new Panel();
            label10 = new Label();
            label = new Label();
            btnResetDefaultPath = new Button();
            btnSelectDataFolder = new Button();
            lblDataStorePath = new Label();
            txtDataStorePath = new TextBox();
            tabPageRealtime = new TabPage();
            tableLayoutPanelMain = new TableLayoutPanel();
            tableLayoutPanelRight = new TableLayoutPanel();
            tableLayoutPanelAlertAndLog = new TableLayoutPanel();
            tableLayoutPanel9 = new TableLayoutPanel();
            label8 = new Label();
            panel1 = new Panel();
            tableLayoutPanel13 = new TableLayoutPanel();
            tableLayoutPanel11 = new TableLayoutPanel();
            lblHeatingState = new Label();
            lblChargeLimitState = new Label();
            lblChargeMainState = new Label();
            tableLayoutPanel10 = new TableLayoutPanel();
            lblCell7Alarm = new Label();
            lblCell6Alarm = new Label();
            lblCell5Alarm = new Label();
            lblCell4Alarm = new Label();
            lblCell3Alarm = new Label();
            lblCell2Alarm = new Label();
            lblCell1Alarm = new Label();
            lblVoltageDiffAlarm = new Label();
            lblTempDiffAlarm = new Label();
            lblLowTempAlarm = new Label();
            lblHighTempAlarm = new Label();
            lblDischargeOverCurrentAlarm = new Label();
            lblChargeOverCurrentAlarm = new Label();
            lblPackOverVoltageAlarm = new Label();
            tableLayoutPanelDgv = new TableLayoutPanel();
            dataGridViewLog = new DataGridView();
            ColumnLogTime = new DataGridViewTextBoxColumn();
            ColumnLogType = new DataGridViewTextBoxColumn();
            ColumnLogRemark = new DataGridViewTextBoxColumn();
            labLog = new Label();
            tableLayoutPanel7 = new TableLayoutPanel();
            groupBoxTrend = new GroupBox();
            panelTrendPlaceholder = new Panel();
            tableLayoutPanel8 = new TableLayoutPanel();
            btnRefreshData = new Button();
            lblRecordCount = new Label();
            btnStopRecord = new Button();
            btnStartRecord = new Button();
            cmbRecordInterval = new ComboBox();
            radioRecordByTime = new RadioButton();
            radioRecordByFrame = new RadioButton();
            tableLayoutPanelleft = new TableLayoutPanel();
            tableLayoutPanelDevie = new TableLayoutPanel();
            panelConnection = new Panel();
            comboBox1 = new ComboBox();
            cansheb = new Label();
            btnRandomData = new Button();
            lblCanIndex = new Label();
            cB_BaudRate = new ComboBox();
            lblBaudRate = new Label();
            cB_CanInd = new ComboBox();
            btnConnect = new Button();
            label2 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            dataGridViewBMS = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colValue = new DataGridViewTextBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            label3 = new Label();
            groupBoxLog = new GroupBox();
            tabControl1 = new TabControl();
            tabPageHistory = new TabPage();
            tableLayoutPanelHis = new TableLayoutPanel();
            panelHistoryFilter = new Panel();
            groupBoxHistoryFilter = new GroupBox();
            lblHistoryStartTime = new Label();
            dtpHistoryStartTime = new DateTimePicker();
            dtpHistoryEndTime = new DateTimePicker();
            lblHistoryEndTime = new Label();
            btnBrowseStatusLogDb = new Button();
            btnBrowseCanFrameDb = new Button();
            txtStatusLogDbPath = new TextBox();
            txtCanFrameDbPath = new TextBox();
            lblStatusLogDbPath = new Label();
            lblCanFrameDbPath = new Label();
            txtHistoryCanIdFilter = new TextBox();
            lblHistoryCanIdFilter = new Label();
            btnQueryHistory = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            dgvHistoryStatusLog = new DataGridView();
            colStatusLogTime = new DataGridViewTextBoxColumn();
            colStatusLogText = new DataGridViewTextBoxColumn();
            colStatusLogRemark = new DataGridViewTextBoxColumn();
            dgvHistoryCanFrames = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            tableLayoutPanel4 = new TableLayoutPanel();
            btnDeleteHistory = new Button();
            lblHistoryTitle = new Label();
            btnExportCanFrames = new Button();
            tableLayoutPanel6 = new TableLayoutPanel();
            btnDeleteStatusLog = new Button();
            lblStatusLogTitle = new Label();
            btnExportStatusLogs = new Button();
            tabPage1 = new TabPage();
            tableLayoutPanel3 = new TableLayoutPanel();
            dgvSystemLog = new DataGridView();
            colIndex = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colLevel = new DataGridViewTextBoxColumn();
            colSource = new DataGridViewTextBoxColumn();
            colMessage = new DataGridViewTextBoxColumn();
            colException = new DataGridViewTextBoxColumn();
            tableLayoutPanel5 = new TableLayoutPanel();
            btnClearFilter = new Button();
            dtpStartTime = new DateTimePicker();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            cmbLevelFilter = new ComboBox();
            cmbSourceFilter = new ComboBox();
            dtpEndTime = new DateTimePicker();
            btnSearch = new Button();
            btnExportAll = new Button();
            btnDeleteLogs = new Button();
            statusStrip1.SuspendLayout();
            tabPageDebug.SuspendLayout();
            panelDebugPlaceholder.SuspendLayout();
            tableLayoutPanel12.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            tabPageRealtime.SuspendLayout();
            tableLayoutPanelMain.SuspendLayout();
            tableLayoutPanelRight.SuspendLayout();
            tableLayoutPanelAlertAndLog.SuspendLayout();
            tableLayoutPanel9.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel13.SuspendLayout();
            tableLayoutPanel11.SuspendLayout();
            tableLayoutPanel10.SuspendLayout();
            tableLayoutPanelDgv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLog).BeginInit();
            tableLayoutPanel7.SuspendLayout();
            groupBoxTrend.SuspendLayout();
            tableLayoutPanel8.SuspendLayout();
            tableLayoutPanelleft.SuspendLayout();
            tableLayoutPanelDevie.SuspendLayout();
            panelConnection.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBMS).BeginInit();
            tabControl1.SuspendLayout();
            tabPageHistory.SuspendLayout();
            tableLayoutPanelHis.SuspendLayout();
            panelHistoryFilter.SuspendLayout();
            groupBoxHistoryFilter.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistoryStatusLog).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistoryCanFrames).BeginInit();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            tabPage1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSystemLog).BeginInit();
            tableLayoutPanel5.SuspendLayout();
            SuspendLayout();
            // 
            // timer_rec
            // 
            timer_rec.Interval = 10;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripSplitButton1, toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 1095);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(2, 0, 22, 0);
            statusStrip1.Size = new Size(1894, 41);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripSplitButton1
            // 
            toolStripSplitButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripSplitButton1.Image = (Image)resources.GetObject("toolStripSplitButton1.Image");
            toolStripSplitButton1.ImageTransparentColor = Color.Magenta;
            toolStripSplitButton1.Name = "toolStripSplitButton1";
            toolStripSplitButton1.Size = new Size(47, 37);
            toolStripSplitButton1.Text = "toolStripSplitButton1";
            toolStripSplitButton1.Visible = false;
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(110, 31);
            toolStripStatusLabel1.Text = "连接状态";
            // 
            // tabPageDebug
            // 
            tabPageDebug.Controls.Add(panelDebugPlaceholder);
            tabPageDebug.Location = new Point(4, 48);
            tabPageDebug.Margin = new Padding(5);
            tabPageDebug.Name = "tabPageDebug";
            tabPageDebug.Padding = new Padding(5);
            tabPageDebug.Size = new Size(1886, 1043);
            tabPageDebug.TabIndex = 2;
            tabPageDebug.Text = "升级/配置";
            tabPageDebug.UseVisualStyleBackColor = true;
            // 
            // panelDebugPlaceholder
            // 
            panelDebugPlaceholder.BorderStyle = BorderStyle.FixedSingle;
            panelDebugPlaceholder.Controls.Add(tableLayoutPanel12);
            panelDebugPlaceholder.Dock = DockStyle.Fill;
            panelDebugPlaceholder.Location = new Point(5, 5);
            panelDebugPlaceholder.Margin = new Padding(5);
            panelDebugPlaceholder.Name = "panelDebugPlaceholder";
            panelDebugPlaceholder.Size = new Size(1876, 1033);
            panelDebugPlaceholder.TabIndex = 0;
            // 
            // tableLayoutPanel12
            // 
            tableLayoutPanel12.ColumnCount = 1;
            tableLayoutPanel12.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel12.Controls.Add(panel2, 0, 0);
            tableLayoutPanel12.Controls.Add(panel3, 0, 1);
            tableLayoutPanel12.Dock = DockStyle.Fill;
            tableLayoutPanel12.Location = new Point(0, 0);
            tableLayoutPanel12.Name = "tableLayoutPanel12";
            tableLayoutPanel12.RowCount = 2;
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel12.Size = new Size(1874, 1031);
            tableLayoutPanel12.TabIndex = 7;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtUpgradePath);
            panel2.Controls.Add(butLogClear);
            panel2.Controls.Add(btnStartUpgrade);
            panel2.Controls.Add(txtUpgradeLog);
            panel2.Controls.Add(btnBrowseFile);
            panel2.Controls.Add(progressBarUpgrade);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1868, 509);
            panel2.TabIndex = 0;
            // 
            // txtUpgradePath
            // 
            txtUpgradePath.AllowDrop = true;
            txtUpgradePath.Location = new Point(648, 34);
            txtUpgradePath.Name = "txtUpgradePath";
            txtUpgradePath.PlaceholderText = "请选择升级文件";
            txtUpgradePath.Size = new Size(500, 38);
            txtUpgradePath.TabIndex = 0;
            txtUpgradePath.DragDrop += txtUpgradePath_DragDrop;
            txtUpgradePath.DragEnter += txtUpgradePath_DragEnter;
            // 
            // butLogClear
            // 
            butLogClear.Location = new Point(1173, 196);
            butLogClear.Name = "butLogClear";
            butLogClear.Size = new Size(150, 46);
            butLogClear.TabIndex = 6;
            butLogClear.Text = "清空日志";
            butLogClear.UseVisualStyleBackColor = true;
            butLogClear.Click += butLogClear_Click;
            // 
            // btnStartUpgrade
            // 
            btnStartUpgrade.Location = new Point(1173, 109);
            btnStartUpgrade.Name = "btnStartUpgrade";
            btnStartUpgrade.Size = new Size(150, 46);
            btnStartUpgrade.TabIndex = 1;
            btnStartUpgrade.Text = "升级";
            btnStartUpgrade.UseVisualStyleBackColor = true;
            btnStartUpgrade.Click += btnStartUpgrade_Click;
            // 
            // txtUpgradeLog
            // 
            txtUpgradeLog.Location = new Point(648, 196);
            txtUpgradeLog.Name = "txtUpgradeLog";
            txtUpgradeLog.Size = new Size(500, 293);
            txtUpgradeLog.TabIndex = 5;
            txtUpgradeLog.Text = "";
            // 
            // btnBrowseFile
            // 
            btnBrowseFile.Location = new Point(1173, 29);
            btnBrowseFile.Name = "btnBrowseFile";
            btnBrowseFile.Size = new Size(150, 46);
            btnBrowseFile.TabIndex = 2;
            btnBrowseFile.Text = "浏览";
            btnBrowseFile.UseVisualStyleBackColor = true;
            btnBrowseFile.Click += btnBrowseFile_Click;
            // 
            // progressBarUpgrade
            // 
            progressBarUpgrade.Location = new Point(648, 109);
            progressBarUpgrade.Name = "progressBarUpgrade";
            progressBarUpgrade.Size = new Size(500, 46);
            progressBarUpgrade.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(512, 37);
            label1.Name = "label1";
            label1.Size = new Size(110, 31);
            label1.TabIndex = 3;
            label1.Text = "升级地址";
            // 
            // panel3
            // 
            panel3.Controls.Add(label10);
            panel3.Controls.Add(label);
            panel3.Controls.Add(btnResetDefaultPath);
            panel3.Controls.Add(btnSelectDataFolder);
            panel3.Controls.Add(lblDataStorePath);
            panel3.Controls.Add(txtDataStorePath);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 518);
            panel3.Name = "panel3";
            panel3.Size = new Size(1868, 510);
            panel3.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(418, 231);
            label10.Name = "label10";
            label10.Size = new Size(62, 31);
            label10.TabIndex = 22;
            label10.Text = "消息";
            label10.Visible = false;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(419, 86);
            label.Name = "label";
            label.Size = new Size(158, 31);
            label.TabIndex = 21;
            label.Text = "存储位置配置";
            // 
            // btnResetDefaultPath
            // 
            btnResetDefaultPath.Location = new Point(1208, 216);
            btnResetDefaultPath.Name = "btnResetDefaultPath";
            btnResetDefaultPath.Size = new Size(150, 46);
            btnResetDefaultPath.TabIndex = 20;
            btnResetDefaultPath.Text = "重置默认";
            btnResetDefaultPath.UseVisualStyleBackColor = true;
            btnResetDefaultPath.Click += btnResetDefaultPath_Click;
            // 
            // btnSelectDataFolder
            // 
            btnSelectDataFolder.Location = new Point(1208, 147);
            btnSelectDataFolder.Name = "btnSelectDataFolder";
            btnSelectDataFolder.Size = new Size(150, 46);
            btnSelectDataFolder.TabIndex = 19;
            btnSelectDataFolder.Text = "选择文件夹";
            btnSelectDataFolder.UseVisualStyleBackColor = true;
            btnSelectDataFolder.Click += btnSelectDataFolder_Click;
            // 
            // lblDataStorePath
            // 
            lblDataStorePath.AutoSize = true;
            lblDataStorePath.Location = new Point(418, 147);
            lblDataStorePath.Name = "lblDataStorePath";
            lblDataStorePath.Size = new Size(158, 31);
            lblDataStorePath.TabIndex = 18;
            lblDataStorePath.Text = "数据存储目录";
            // 
            // txtDataStorePath
            // 
            txtDataStorePath.Location = new Point(643, 147);
            txtDataStorePath.Name = "txtDataStorePath";
            txtDataStorePath.Size = new Size(496, 38);
            txtDataStorePath.TabIndex = 17;
            // 
            // tabPageRealtime
            // 
            tabPageRealtime.Controls.Add(tableLayoutPanelMain);
            tabPageRealtime.Location = new Point(4, 48);
            tabPageRealtime.Margin = new Padding(5);
            tabPageRealtime.Name = "tabPageRealtime";
            tabPageRealtime.Padding = new Padding(5);
            tabPageRealtime.Size = new Size(1886, 1043);
            tabPageRealtime.TabIndex = 0;
            tabPageRealtime.Text = "实时监控";
            tabPageRealtime.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanelMain
            // 
            tableLayoutPanelMain.ColumnCount = 2;
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tableLayoutPanelMain.Controls.Add(tableLayoutPanelRight, 1, 0);
            tableLayoutPanelMain.Controls.Add(tableLayoutPanelleft, 0, 0);
            tableLayoutPanelMain.Dock = DockStyle.Fill;
            tableLayoutPanelMain.Location = new Point(5, 5);
            tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            tableLayoutPanelMain.RowCount = 1;
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain.Size = new Size(1876, 1033);
            tableLayoutPanelMain.TabIndex = 7;
            // 
            // tableLayoutPanelRight
            // 
            tableLayoutPanelRight.ColumnCount = 1;
            tableLayoutPanelRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelRight.Controls.Add(tableLayoutPanelAlertAndLog, 0, 1);
            tableLayoutPanelRight.Controls.Add(tableLayoutPanel7, 0, 0);
            tableLayoutPanelRight.Dock = DockStyle.Fill;
            tableLayoutPanelRight.Location = new Point(659, 3);
            tableLayoutPanelRight.Name = "tableLayoutPanelRight";
            tableLayoutPanelRight.RowCount = 2;
            tableLayoutPanelRight.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelRight.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanelRight.Size = new Size(1214, 1027);
            tableLayoutPanelRight.TabIndex = 1;
            // 
            // tableLayoutPanelAlertAndLog
            // 
            tableLayoutPanelAlertAndLog.ColumnCount = 2;
            tableLayoutPanelAlertAndLog.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44.8186531F));
            tableLayoutPanelAlertAndLog.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55.1813469F));
            tableLayoutPanelAlertAndLog.Controls.Add(tableLayoutPanel9, 0, 0);
            tableLayoutPanelAlertAndLog.Controls.Add(tableLayoutPanelDgv, 1, 0);
            tableLayoutPanelAlertAndLog.Dock = DockStyle.Fill;
            tableLayoutPanelAlertAndLog.Location = new Point(3, 516);
            tableLayoutPanelAlertAndLog.Name = "tableLayoutPanelAlertAndLog";
            tableLayoutPanelAlertAndLog.RowCount = 1;
            tableLayoutPanelAlertAndLog.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelAlertAndLog.Size = new Size(1208, 508);
            tableLayoutPanelAlertAndLog.TabIndex = 0;
            // 
            // tableLayoutPanel9
            // 
            tableLayoutPanel9.ColumnCount = 1;
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel9.Controls.Add(label8, 0, 0);
            tableLayoutPanel9.Controls.Add(panel1, 0, 1);
            tableLayoutPanel9.Dock = DockStyle.Fill;
            tableLayoutPanel9.Location = new Point(3, 3);
            tableLayoutPanel9.Name = "tableLayoutPanel9";
            tableLayoutPanel9.RowCount = 2;
            tableLayoutPanel9.RowStyles.Add(new RowStyle());
            tableLayoutPanel9.RowStyles.Add(new RowStyle());
            tableLayoutPanel9.Size = new Size(535, 502);
            tableLayoutPanel9.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(3, 3);
            label8.Margin = new Padding(3, 3, 3, 5);
            label8.Name = "label8";
            label8.Size = new Size(153, 31);
            label8.TabIndex = 0;
            label8.Text = "🔴 状态/告警";
            // 
            // panel1
            // 
            panel1.Controls.Add(tableLayoutPanel13);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 42);
            panel1.Name = "panel1";
            panel1.Size = new Size(529, 457);
            panel1.TabIndex = 1;
            // 
            // tableLayoutPanel13
            // 
            tableLayoutPanel13.ColumnCount = 1;
            tableLayoutPanel13.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel13.Controls.Add(tableLayoutPanel11, 0, 1);
            tableLayoutPanel13.Controls.Add(tableLayoutPanel10, 0, 0);
            tableLayoutPanel13.Dock = DockStyle.Fill;
            tableLayoutPanel13.Location = new Point(0, 0);
            tableLayoutPanel13.Name = "tableLayoutPanel13";
            tableLayoutPanel13.RowCount = 2;
            tableLayoutPanel13.RowStyles.Add(new RowStyle());
            tableLayoutPanel13.RowStyles.Add(new RowStyle());
            tableLayoutPanel13.Size = new Size(529, 457);
            tableLayoutPanel13.TabIndex = 0;
            // 
            // tableLayoutPanel11
            // 
            tableLayoutPanel11.Anchor = AnchorStyles.Top;
            tableLayoutPanel11.AutoSize = true;
            tableLayoutPanel11.ColumnCount = 3;
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel11.Controls.Add(lblHeatingState, 2, 0);
            tableLayoutPanel11.Controls.Add(lblChargeLimitState, 1, 0);
            tableLayoutPanel11.Controls.Add(lblChargeMainState, 0, 0);
            tableLayoutPanel11.Location = new Point(24, 359);
            tableLayoutPanel11.Name = "tableLayoutPanel11";
            tableLayoutPanel11.RowCount = 1;
            tableLayoutPanel11.RowStyles.Add(new RowStyle());
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.Size = new Size(480, 53);
            tableLayoutPanel11.TabIndex = 23;
            // 
            // lblHeatingState
            // 
            lblHeatingState.BackColor = Color.Gainsboro;
            lblHeatingState.BorderStyle = BorderStyle.FixedSingle;
            lblHeatingState.Location = new Point(355, 0);
            lblHeatingState.Margin = new Padding(5, 0, 5, 0);
            lblHeatingState.Name = "lblHeatingState";
            lblHeatingState.Size = new Size(120, 53);
            lblHeatingState.TabIndex = 3;
            lblHeatingState.Text = "加热通道";
            lblHeatingState.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblChargeLimitState
            // 
            lblChargeLimitState.Anchor = AnchorStyles.Top;
            lblChargeLimitState.BackColor = Color.Gainsboro;
            lblChargeLimitState.BorderStyle = BorderStyle.FixedSingle;
            lblChargeLimitState.Location = new Point(180, 0);
            lblChargeLimitState.Margin = new Padding(5, 0, 5, 0);
            lblChargeLimitState.Name = "lblChargeLimitState";
            lblChargeLimitState.Size = new Size(165, 53);
            lblChargeLimitState.TabIndex = 2;
            lblChargeLimitState.Text = "限流回路状态";
            lblChargeLimitState.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblChargeMainState
            // 
            lblChargeMainState.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblChargeMainState.BackColor = Color.Gainsboro;
            lblChargeMainState.BorderStyle = BorderStyle.FixedSingle;
            lblChargeMainState.Location = new Point(5, 0);
            lblChargeMainState.Margin = new Padding(5, 0, 5, 0);
            lblChargeMainState.Name = "lblChargeMainState";
            lblChargeMainState.Size = new Size(165, 53);
            lblChargeMainState.TabIndex = 1;
            lblChargeMainState.Text = "充电回路状态";
            lblChargeMainState.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel10
            // 
            tableLayoutPanel10.AutoSize = true;
            tableLayoutPanel10.ColumnCount = 2;
            tableLayoutPanel10.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel10.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel10.Controls.Add(lblCell7Alarm, 1, 6);
            tableLayoutPanel10.Controls.Add(lblCell6Alarm, 1, 5);
            tableLayoutPanel10.Controls.Add(lblCell5Alarm, 1, 4);
            tableLayoutPanel10.Controls.Add(lblCell4Alarm, 1, 3);
            tableLayoutPanel10.Controls.Add(lblCell3Alarm, 1, 2);
            tableLayoutPanel10.Controls.Add(lblCell2Alarm, 1, 1);
            tableLayoutPanel10.Controls.Add(lblCell1Alarm, 1, 0);
            tableLayoutPanel10.Controls.Add(lblVoltageDiffAlarm, 0, 6);
            tableLayoutPanel10.Controls.Add(lblTempDiffAlarm, 0, 5);
            tableLayoutPanel10.Controls.Add(lblLowTempAlarm, 0, 4);
            tableLayoutPanel10.Controls.Add(lblHighTempAlarm, 0, 3);
            tableLayoutPanel10.Controls.Add(lblDischargeOverCurrentAlarm, 0, 2);
            tableLayoutPanel10.Controls.Add(lblChargeOverCurrentAlarm, 0, 1);
            tableLayoutPanel10.Controls.Add(lblPackOverVoltageAlarm, 0, 0);
            tableLayoutPanel10.Dock = DockStyle.Fill;
            tableLayoutPanel10.Location = new Point(3, 3);
            tableLayoutPanel10.Name = "tableLayoutPanel10";
            tableLayoutPanel10.RowCount = 7;
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel10.Size = new Size(523, 350);
            tableLayoutPanel10.TabIndex = 22;
            // 
            // lblCell7Alarm
            // 
            lblCell7Alarm.BackColor = Color.Gainsboro;
            lblCell7Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell7Alarm.Location = new Point(266, 305);
            lblCell7Alarm.Margin = new Padding(5, 5, 5, 0);
            lblCell7Alarm.Name = "lblCell7Alarm";
            lblCell7Alarm.Size = new Size(188, 40);
            lblCell7Alarm.TabIndex = 17;
            lblCell7Alarm.Text = "单压7告警位";
            lblCell7Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell6Alarm
            // 
            lblCell6Alarm.BackColor = Color.Gainsboro;
            lblCell6Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell6Alarm.Location = new Point(266, 255);
            lblCell6Alarm.Margin = new Padding(5, 5, 5, 0);
            lblCell6Alarm.Name = "lblCell6Alarm";
            lblCell6Alarm.Size = new Size(188, 40);
            lblCell6Alarm.TabIndex = 16;
            lblCell6Alarm.Text = "单压6告警位";
            lblCell6Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell5Alarm
            // 
            lblCell5Alarm.BackColor = Color.Gainsboro;
            lblCell5Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell5Alarm.Location = new Point(266, 205);
            lblCell5Alarm.Margin = new Padding(5, 5, 5, 0);
            lblCell5Alarm.Name = "lblCell5Alarm";
            lblCell5Alarm.Size = new Size(188, 40);
            lblCell5Alarm.TabIndex = 15;
            lblCell5Alarm.Text = "单压5告警位";
            lblCell5Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell4Alarm
            // 
            lblCell4Alarm.BackColor = Color.Gainsboro;
            lblCell4Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell4Alarm.Location = new Point(266, 155);
            lblCell4Alarm.Margin = new Padding(5, 5, 5, 0);
            lblCell4Alarm.Name = "lblCell4Alarm";
            lblCell4Alarm.Size = new Size(188, 40);
            lblCell4Alarm.TabIndex = 14;
            lblCell4Alarm.Text = "单压4告警位";
            lblCell4Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell3Alarm
            // 
            lblCell3Alarm.BackColor = Color.Gainsboro;
            lblCell3Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell3Alarm.Location = new Point(266, 105);
            lblCell3Alarm.Margin = new Padding(5, 5, 5, 0);
            lblCell3Alarm.Name = "lblCell3Alarm";
            lblCell3Alarm.Size = new Size(188, 40);
            lblCell3Alarm.TabIndex = 13;
            lblCell3Alarm.Text = "单压3告警位";
            lblCell3Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell2Alarm
            // 
            lblCell2Alarm.BackColor = Color.Gainsboro;
            lblCell2Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell2Alarm.Location = new Point(266, 55);
            lblCell2Alarm.Margin = new Padding(5, 5, 5, 0);
            lblCell2Alarm.Name = "lblCell2Alarm";
            lblCell2Alarm.Size = new Size(188, 40);
            lblCell2Alarm.TabIndex = 12;
            lblCell2Alarm.Text = "单压2告警位";
            lblCell2Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell1Alarm
            // 
            lblCell1Alarm.BackColor = Color.Gainsboro;
            lblCell1Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell1Alarm.Location = new Point(266, 5);
            lblCell1Alarm.Margin = new Padding(5, 5, 5, 0);
            lblCell1Alarm.Name = "lblCell1Alarm";
            lblCell1Alarm.Size = new Size(188, 40);
            lblCell1Alarm.TabIndex = 11;
            lblCell1Alarm.Text = "单压1告警位";
            lblCell1Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblVoltageDiffAlarm
            // 
            lblVoltageDiffAlarm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblVoltageDiffAlarm.BackColor = Color.Gainsboro;
            lblVoltageDiffAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblVoltageDiffAlarm.Location = new Point(68, 305);
            lblVoltageDiffAlarm.Margin = new Padding(5, 5, 5, 0);
            lblVoltageDiffAlarm.Name = "lblVoltageDiffAlarm";
            lblVoltageDiffAlarm.Size = new Size(188, 40);
            lblVoltageDiffAlarm.TabIndex = 8;
            lblVoltageDiffAlarm.Text = "压差告警";
            lblVoltageDiffAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTempDiffAlarm
            // 
            lblTempDiffAlarm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTempDiffAlarm.BackColor = Color.Gainsboro;
            lblTempDiffAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblTempDiffAlarm.Location = new Point(68, 255);
            lblTempDiffAlarm.Margin = new Padding(5, 5, 5, 0);
            lblTempDiffAlarm.Name = "lblTempDiffAlarm";
            lblTempDiffAlarm.Size = new Size(188, 40);
            lblTempDiffAlarm.TabIndex = 7;
            lblTempDiffAlarm.Text = "温差告警";
            lblTempDiffAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLowTempAlarm
            // 
            lblLowTempAlarm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLowTempAlarm.BackColor = Color.Gainsboro;
            lblLowTempAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblLowTempAlarm.Location = new Point(68, 205);
            lblLowTempAlarm.Margin = new Padding(5, 5, 5, 0);
            lblLowTempAlarm.Name = "lblLowTempAlarm";
            lblLowTempAlarm.Size = new Size(188, 40);
            lblLowTempAlarm.TabIndex = 6;
            lblLowTempAlarm.Text = "低温告警";
            lblLowTempAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHighTempAlarm
            // 
            lblHighTempAlarm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblHighTempAlarm.BackColor = Color.Gainsboro;
            lblHighTempAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblHighTempAlarm.Location = new Point(68, 155);
            lblHighTempAlarm.Margin = new Padding(5, 5, 5, 0);
            lblHighTempAlarm.Name = "lblHighTempAlarm";
            lblHighTempAlarm.Size = new Size(188, 40);
            lblHighTempAlarm.TabIndex = 5;
            lblHighTempAlarm.Text = "高温告警";
            lblHighTempAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDischargeOverCurrentAlarm
            // 
            lblDischargeOverCurrentAlarm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDischargeOverCurrentAlarm.BackColor = Color.Gainsboro;
            lblDischargeOverCurrentAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblDischargeOverCurrentAlarm.Location = new Point(68, 105);
            lblDischargeOverCurrentAlarm.Margin = new Padding(5, 5, 5, 0);
            lblDischargeOverCurrentAlarm.Name = "lblDischargeOverCurrentAlarm";
            lblDischargeOverCurrentAlarm.Size = new Size(188, 40);
            lblDischargeOverCurrentAlarm.TabIndex = 4;
            lblDischargeOverCurrentAlarm.Text = "放电过流告警";
            lblDischargeOverCurrentAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblChargeOverCurrentAlarm
            // 
            lblChargeOverCurrentAlarm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblChargeOverCurrentAlarm.BackColor = Color.Gainsboro;
            lblChargeOverCurrentAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblChargeOverCurrentAlarm.Location = new Point(68, 55);
            lblChargeOverCurrentAlarm.Margin = new Padding(5, 5, 5, 0);
            lblChargeOverCurrentAlarm.Name = "lblChargeOverCurrentAlarm";
            lblChargeOverCurrentAlarm.Size = new Size(188, 40);
            lblChargeOverCurrentAlarm.TabIndex = 3;
            lblChargeOverCurrentAlarm.Text = "充电过流告警";
            lblChargeOverCurrentAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPackOverVoltageAlarm
            // 
            lblPackOverVoltageAlarm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPackOverVoltageAlarm.BackColor = Color.Gainsboro;
            lblPackOverVoltageAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblPackOverVoltageAlarm.Location = new Point(68, 5);
            lblPackOverVoltageAlarm.Margin = new Padding(5, 5, 5, 0);
            lblPackOverVoltageAlarm.Name = "lblPackOverVoltageAlarm";
            lblPackOverVoltageAlarm.Size = new Size(188, 40);
            lblPackOverVoltageAlarm.TabIndex = 1;
            lblPackOverVoltageAlarm.Text = "电池组电压";
            lblPackOverVoltageAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanelDgv
            // 
            tableLayoutPanelDgv.ColumnCount = 1;
            tableLayoutPanelDgv.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelDgv.Controls.Add(dataGridViewLog, 0, 1);
            tableLayoutPanelDgv.Controls.Add(labLog, 0, 0);
            tableLayoutPanelDgv.Dock = DockStyle.Fill;
            tableLayoutPanelDgv.Location = new Point(544, 3);
            tableLayoutPanelDgv.Name = "tableLayoutPanelDgv";
            tableLayoutPanelDgv.RowCount = 2;
            tableLayoutPanelDgv.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanelDgv.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelDgv.Size = new Size(661, 502);
            tableLayoutPanelDgv.TabIndex = 5;
            // 
            // dataGridViewLog
            // 
            dataGridViewLog.AllowUserToAddRows = false;
            dataGridViewLog.AllowUserToDeleteRows = false;
            dataGridViewLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLog.Columns.AddRange(new DataGridViewColumn[] { ColumnLogTime, ColumnLogType, ColumnLogRemark });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewLog.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewLog.Dock = DockStyle.Fill;
            dataGridViewLog.Location = new Point(0, 40);
            dataGridViewLog.Margin = new Padding(0);
            dataGridViewLog.Name = "dataGridViewLog";
            dataGridViewLog.ReadOnly = true;
            dataGridViewLog.RowHeadersVisible = false;
            dataGridViewLog.RowHeadersWidth = 51;
            dataGridViewLog.Size = new Size(661, 462);
            dataGridViewLog.TabIndex = 7;
            // 
            // ColumnLogTime
            // 
            ColumnLogTime.HeaderText = "时间";
            ColumnLogTime.MinimumWidth = 6;
            ColumnLogTime.Name = "ColumnLogTime";
            ColumnLogTime.ReadOnly = true;
            // 
            // ColumnLogType
            // 
            ColumnLogType.HeaderText = "信息";
            ColumnLogType.MinimumWidth = 6;
            ColumnLogType.Name = "ColumnLogType";
            ColumnLogType.ReadOnly = true;
            // 
            // ColumnLogRemark
            // 
            ColumnLogRemark.HeaderText = "备注";
            ColumnLogRemark.MinimumWidth = 6;
            ColumnLogRemark.Name = "ColumnLogRemark";
            ColumnLogRemark.ReadOnly = true;
            // 
            // labLog
            // 
            labLog.AutoSize = true;
            labLog.Location = new Point(3, 0);
            labLog.Name = "labLog";
            labLog.Size = new Size(153, 31);
            labLog.TabIndex = 3;
            labLog.Text = "📝 状态/日志";
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.ColumnCount = 1;
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel7.Controls.Add(groupBoxTrend, 0, 1);
            tableLayoutPanel7.Controls.Add(tableLayoutPanel8, 0, 0);
            tableLayoutPanel7.Dock = DockStyle.Fill;
            tableLayoutPanel7.Location = new Point(3, 3);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 2;
            tableLayoutPanel7.RowStyles.Add(new RowStyle());
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 99.99999F));
            tableLayoutPanel7.Size = new Size(1208, 507);
            tableLayoutPanel7.TabIndex = 1;
            // 
            // groupBoxTrend
            // 
            groupBoxTrend.Controls.Add(panelTrendPlaceholder);
            groupBoxTrend.Dock = DockStyle.Fill;
            groupBoxTrend.Location = new Point(5, 86);
            groupBoxTrend.Margin = new Padding(5);
            groupBoxTrend.Name = "groupBoxTrend";
            groupBoxTrend.Padding = new Padding(5, 13, 5, 5);
            groupBoxTrend.Size = new Size(1198, 416);
            groupBoxTrend.TabIndex = 6;
            groupBoxTrend.TabStop = false;
            groupBoxTrend.Text = "电压/电流曲线";
            // 
            // panelTrendPlaceholder
            // 
            panelTrendPlaceholder.BorderStyle = BorderStyle.FixedSingle;
            panelTrendPlaceholder.Dock = DockStyle.Fill;
            panelTrendPlaceholder.Location = new Point(5, 44);
            panelTrendPlaceholder.Margin = new Padding(0, 5, 5, 5);
            panelTrendPlaceholder.Name = "panelTrendPlaceholder";
            panelTrendPlaceholder.Size = new Size(1188, 367);
            panelTrendPlaceholder.TabIndex = 2;
            // 
            // tableLayoutPanel8
            // 
            tableLayoutPanel8.ColumnCount = 7;
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel8.Controls.Add(btnRefreshData, 6, 0);
            tableLayoutPanel8.Controls.Add(lblRecordCount, 5, 0);
            tableLayoutPanel8.Controls.Add(btnStopRecord, 4, 0);
            tableLayoutPanel8.Controls.Add(btnStartRecord, 3, 0);
            tableLayoutPanel8.Controls.Add(cmbRecordInterval, 2, 0);
            tableLayoutPanel8.Controls.Add(radioRecordByTime, 1, 0);
            tableLayoutPanel8.Controls.Add(radioRecordByFrame, 0, 0);
            tableLayoutPanel8.Dock = DockStyle.Fill;
            tableLayoutPanel8.Location = new Point(3, 3);
            tableLayoutPanel8.Name = "tableLayoutPanel8";
            tableLayoutPanel8.RowCount = 1;
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel8.Size = new Size(1202, 75);
            tableLayoutPanel8.TabIndex = 7;
            // 
            // btnRefreshData
            // 
            btnRefreshData.Anchor = AnchorStyles.Right;
            btnRefreshData.Location = new Point(1043, 7);
            btnRefreshData.Margin = new Padding(10, 0, 10, 0);
            btnRefreshData.Name = "btnRefreshData";
            btnRefreshData.Size = new Size(149, 60);
            btnRefreshData.TabIndex = 28;
            btnRefreshData.Text = "刷新";
            btnRefreshData.UseVisualStyleBackColor = true;
            btnRefreshData.Click += btnRefreshData_Click;
            // 
            // lblRecordCount
            // 
            lblRecordCount.Anchor = AnchorStyles.Left;
            lblRecordCount.AutoSize = true;
            lblRecordCount.Location = new Point(821, 22);
            lblRecordCount.Margin = new Padding(5, 0, 5, 0);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(124, 31);
            lblRecordCount.TabIndex = 27;
            lblRecordCount.Text = "已记录0帧";
            // 
            // btnStopRecord
            // 
            btnStopRecord.Anchor = AnchorStyles.Left;
            btnStopRecord.Location = new Point(657, 7);
            btnStopRecord.Margin = new Padding(10, 0, 10, 0);
            btnStopRecord.Name = "btnStopRecord";
            btnStopRecord.Size = new Size(149, 60);
            btnStopRecord.TabIndex = 24;
            btnStopRecord.Text = "停止记录";
            btnStopRecord.UseVisualStyleBackColor = true;
            btnStopRecord.Click += btnStopRecord_Click;
            // 
            // btnStartRecord
            // 
            btnStartRecord.Anchor = AnchorStyles.Left;
            btnStartRecord.Location = new Point(488, 7);
            btnStartRecord.Margin = new Padding(10, 0, 10, 0);
            btnStartRecord.Name = "btnStartRecord";
            btnStartRecord.Size = new Size(149, 60);
            btnStartRecord.TabIndex = 23;
            btnStartRecord.Text = "记录数据";
            btnStartRecord.UseVisualStyleBackColor = true;
            btnStartRecord.Click += btnStartRecord_Click;
            // 
            // cmbRecordInterval
            // 
            cmbRecordInterval.Anchor = AnchorStyles.Left;
            cmbRecordInterval.FormattingEnabled = true;
            cmbRecordInterval.Items.AddRange(new object[] { "10秒", "30秒", "1分钟", "3分钟", "5分钟", "10分钟", "30分钟", "1小时" });
            cmbRecordInterval.Location = new Point(321, 18);
            cmbRecordInterval.Name = "cmbRecordInterval";
            cmbRecordInterval.Size = new Size(154, 39);
            cmbRecordInterval.TabIndex = 22;
            // 
            // radioRecordByTime
            // 
            radioRecordByTime.Anchor = AnchorStyles.Left;
            radioRecordByTime.AutoSize = true;
            radioRecordByTime.Location = new Point(150, 20);
            radioRecordByTime.Name = "radioRecordByTime";
            radioRecordByTime.Size = new Size(165, 35);
            radioRecordByTime.TabIndex = 21;
            radioRecordByTime.Text = "按时间记录";
            radioRecordByTime.UseVisualStyleBackColor = true;
            radioRecordByTime.CheckedChanged += RadioRecordMode_CheckedChanged;
            // 
            // radioRecordByFrame
            // 
            radioRecordByFrame.Anchor = AnchorStyles.Left;
            radioRecordByFrame.AutoSize = true;
            radioRecordByFrame.Checked = true;
            radioRecordByFrame.Location = new Point(3, 20);
            radioRecordByFrame.Name = "radioRecordByFrame";
            radioRecordByFrame.Size = new Size(141, 35);
            radioRecordByFrame.TabIndex = 20;
            radioRecordByFrame.TabStop = true;
            radioRecordByFrame.Text = "按帧记录";
            radioRecordByFrame.UseVisualStyleBackColor = true;
            radioRecordByFrame.CheckedChanged += RadioRecordMode_CheckedChanged;
            // 
            // tableLayoutPanelleft
            // 
            tableLayoutPanelleft.ColumnCount = 1;
            tableLayoutPanelleft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelleft.Controls.Add(tableLayoutPanelDevie, 0, 0);
            tableLayoutPanelleft.Controls.Add(tableLayoutPanel1, 0, 1);
            tableLayoutPanelleft.Dock = DockStyle.Fill;
            tableLayoutPanelleft.Location = new Point(3, 3);
            tableLayoutPanelleft.Name = "tableLayoutPanelleft";
            tableLayoutPanelleft.RowCount = 2;
            tableLayoutPanelleft.RowStyles.Add(new RowStyle(SizeType.Percent, 21.2268753F));
            tableLayoutPanelleft.RowStyles.Add(new RowStyle(SizeType.Percent, 78.7731247F));
            tableLayoutPanelleft.Size = new Size(650, 1027);
            tableLayoutPanelleft.TabIndex = 0;
            // 
            // tableLayoutPanelDevie
            // 
            tableLayoutPanelDevie.ColumnCount = 1;
            tableLayoutPanelDevie.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelDevie.Controls.Add(panelConnection, 0, 1);
            tableLayoutPanelDevie.Controls.Add(label2, 0, 0);
            tableLayoutPanelDevie.Dock = DockStyle.Fill;
            tableLayoutPanelDevie.Location = new Point(3, 3);
            tableLayoutPanelDevie.Name = "tableLayoutPanelDevie";
            tableLayoutPanelDevie.RowCount = 2;
            tableLayoutPanelDevie.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanelDevie.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelDevie.Size = new Size(644, 212);
            tableLayoutPanelDevie.TabIndex = 3;
            // 
            // panelConnection
            // 
            panelConnection.BorderStyle = BorderStyle.FixedSingle;
            panelConnection.Controls.Add(comboBox1);
            panelConnection.Controls.Add(cansheb);
            panelConnection.Controls.Add(btnRandomData);
            panelConnection.Controls.Add(lblCanIndex);
            panelConnection.Controls.Add(cB_BaudRate);
            panelConnection.Controls.Add(lblBaudRate);
            panelConnection.Controls.Add(cB_CanInd);
            panelConnection.Controls.Add(btnConnect);
            panelConnection.Dock = DockStyle.Fill;
            panelConnection.Location = new Point(3, 43);
            panelConnection.Name = "panelConnection";
            panelConnection.Size = new Size(638, 166);
            panelConnection.TabIndex = 0;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(478, 25);
            comboBox1.Margin = new Padding(5);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 39);
            comboBox1.TabIndex = 7;
            comboBox1.Visible = false;
            // 
            // cansheb
            // 
            cansheb.AutoSize = true;
            cansheb.Location = new Point(352, 33);
            cansheb.Margin = new Padding(5, 0, 5, 0);
            cansheb.Name = "cansheb";
            cansheb.Size = new Size(102, 31);
            cansheb.TabIndex = 6;
            cansheb.Text = "can设备";
            cansheb.Visible = false;
            // 
            // btnRandomData
            // 
            btnRandomData.Location = new Point(488, 87);
            btnRandomData.Margin = new Padding(5);
            btnRandomData.Name = "btnRandomData";
            btnRandomData.Size = new Size(143, 64);
            btnRandomData.TabIndex = 5;
            btnRandomData.Text = "随机数据";
            btnRandomData.UseVisualStyleBackColor = true;
            btnRandomData.Visible = false;
            btnRandomData.Click += btnRandomData_Click;
            // 
            // lblCanIndex
            // 
            lblCanIndex.AutoSize = true;
            lblCanIndex.Location = new Point(64, 34);
            lblCanIndex.Margin = new Padding(5, 0, 5, 0);
            lblCanIndex.Name = "lblCanIndex";
            lblCanIndex.Size = new Size(102, 31);
            lblCanIndex.TabIndex = 0;
            lblCanIndex.Text = "can通道";
            // 
            // cB_BaudRate
            // 
            cB_BaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cB_BaudRate.FormattingEnabled = true;
            cB_BaudRate.Location = new Point(205, 101);
            cB_BaudRate.Margin = new Padding(5);
            cB_BaudRate.Name = "cB_BaudRate";
            cB_BaudRate.Size = new Size(121, 39);
            cB_BaudRate.TabIndex = 3;
            // 
            // lblBaudRate
            // 
            lblBaudRate.AutoSize = true;
            lblBaudRate.Location = new Point(64, 110);
            lblBaudRate.Margin = new Padding(5, 0, 5, 0);
            lblBaudRate.Name = "lblBaudRate";
            lblBaudRate.Size = new Size(86, 31);
            lblBaudRate.TabIndex = 1;
            lblBaudRate.Text = "波特率";
            // 
            // cB_CanInd
            // 
            cB_CanInd.DropDownStyle = ComboBoxStyle.DropDownList;
            cB_CanInd.FormattingEnabled = true;
            cB_CanInd.Location = new Point(205, 25);
            cB_CanInd.Margin = new Padding(5);
            cB_CanInd.Name = "cB_CanInd";
            cB_CanInd.Size = new Size(121, 39);
            cB_CanInd.TabIndex = 2;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(352, 89);
            btnConnect.Margin = new Padding(5);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(149, 60);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "连接can";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(136, 31);
            label2.TabIndex = 1;
            label2.Text = "🔌通讯连接";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(dataGridViewBMS, 0, 1);
            tableLayoutPanel1.Controls.Add(label3, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 221);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(644, 803);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // dataGridViewBMS
            // 
            dataGridViewBMS.AllowUserToAddRows = false;
            dataGridViewBMS.AllowUserToDeleteRows = false;
            dataGridViewBMS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridViewBMS.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewBMS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBMS.Columns.AddRange(new DataGridViewColumn[] { colName, colValue, colUnit });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dataGridViewBMS.DefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewBMS.Dock = DockStyle.Fill;
            dataGridViewBMS.Location = new Point(5, 45);
            dataGridViewBMS.Margin = new Padding(5);
            dataGridViewBMS.Name = "dataGridViewBMS";
            dataGridViewBMS.ReadOnly = true;
            dataGridViewBMS.RowHeadersVisible = false;
            dataGridViewBMS.RowHeadersWidth = 51;
            dataGridViewBMS.Size = new Size(634, 753);
            dataGridViewBMS.TabIndex = 18;
            // 
            // colName
            // 
            colName.FillWeight = 30F;
            colName.HeaderText = "名称";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colValue
            // 
            colValue.FillWeight = 45F;
            colValue.HeaderText = "数值";
            colValue.MinimumWidth = 6;
            colValue.Name = "colValue";
            colValue.ReadOnly = true;
            // 
            // colUnit
            // 
            colUnit.FillWeight = 25F;
            colUnit.HeaderText = "单位";
            colUnit.MinimumWidth = 6;
            colUnit.Name = "colUnit";
            colUnit.ReadOnly = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 0);
            label3.Name = "label3";
            label3.Size = new Size(143, 31);
            label3.TabIndex = 2;
            label3.Text = "📊 详细数据";
            // 
            // groupBoxLog
            // 
            groupBoxLog.Location = new Point(0, 0);
            groupBoxLog.Name = "groupBoxLog";
            groupBoxLog.Size = new Size(200, 100);
            groupBoxLog.TabIndex = 0;
            groupBoxLog.TabStop = false;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageRealtime);
            tabControl1.Controls.Add(tabPageHistory);
            tabControl1.Controls.Add(tabPageDebug);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.ItemSize = new Size(180, 44);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(5);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1894, 1095);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 1;
            tabControl1.DrawItem += tabControl1_DrawItem;
            // 
            // tabPageHistory
            // 
            tabPageHistory.Controls.Add(tableLayoutPanelHis);
            tabPageHistory.Location = new Point(4, 48);
            tabPageHistory.Margin = new Padding(5);
            tabPageHistory.Name = "tabPageHistory";
            tabPageHistory.Padding = new Padding(5);
            tabPageHistory.Size = new Size(1886, 1043);
            tabPageHistory.TabIndex = 1;
            tabPageHistory.Text = "历史查询";
            tabPageHistory.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanelHis
            // 
            tableLayoutPanelHis.ColumnCount = 1;
            tableLayoutPanelHis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelHis.Controls.Add(panelHistoryFilter, 0, 0);
            tableLayoutPanelHis.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanelHis.Dock = DockStyle.Fill;
            tableLayoutPanelHis.Location = new Point(5, 5);
            tableLayoutPanelHis.Name = "tableLayoutPanelHis";
            tableLayoutPanelHis.RowCount = 2;
            tableLayoutPanelHis.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanelHis.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));
            tableLayoutPanelHis.Size = new Size(1876, 1033);
            tableLayoutPanelHis.TabIndex = 16;
            // 
            // panelHistoryFilter
            // 
            panelHistoryFilter.Controls.Add(groupBoxHistoryFilter);
            panelHistoryFilter.Dock = DockStyle.Fill;
            panelHistoryFilter.Location = new Point(3, 3);
            panelHistoryFilter.Name = "panelHistoryFilter";
            panelHistoryFilter.Size = new Size(1870, 252);
            panelHistoryFilter.TabIndex = 15;
            // 
            // groupBoxHistoryFilter
            // 
            groupBoxHistoryFilter.Controls.Add(lblHistoryStartTime);
            groupBoxHistoryFilter.Controls.Add(dtpHistoryStartTime);
            groupBoxHistoryFilter.Controls.Add(dtpHistoryEndTime);
            groupBoxHistoryFilter.Controls.Add(lblHistoryEndTime);
            groupBoxHistoryFilter.Controls.Add(btnBrowseStatusLogDb);
            groupBoxHistoryFilter.Controls.Add(btnBrowseCanFrameDb);
            groupBoxHistoryFilter.Controls.Add(txtStatusLogDbPath);
            groupBoxHistoryFilter.Controls.Add(txtCanFrameDbPath);
            groupBoxHistoryFilter.Controls.Add(lblStatusLogDbPath);
            groupBoxHistoryFilter.Controls.Add(lblCanFrameDbPath);
            groupBoxHistoryFilter.Controls.Add(txtHistoryCanIdFilter);
            groupBoxHistoryFilter.Controls.Add(lblHistoryCanIdFilter);
            groupBoxHistoryFilter.Controls.Add(btnQueryHistory);
            groupBoxHistoryFilter.Dock = DockStyle.Fill;
            groupBoxHistoryFilter.Location = new Point(0, 0);
            groupBoxHistoryFilter.Name = "groupBoxHistoryFilter";
            groupBoxHistoryFilter.Size = new Size(1870, 252);
            groupBoxHistoryFilter.TabIndex = 12;
            groupBoxHistoryFilter.TabStop = false;
            groupBoxHistoryFilter.Text = "查询条件";
            // 
            // lblHistoryStartTime
            // 
            lblHistoryStartTime.AutoSize = true;
            lblHistoryStartTime.Location = new Point(40, 55);
            lblHistoryStartTime.Name = "lblHistoryStartTime";
            lblHistoryStartTime.Size = new Size(110, 31);
            lblHistoryStartTime.TabIndex = 2;
            lblHistoryStartTime.Text = "起始时间";
            // 
            // dtpHistoryStartTime
            // 
            dtpHistoryStartTime.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpHistoryStartTime.Format = DateTimePickerFormat.Custom;
            dtpHistoryStartTime.Location = new Point(156, 50);
            dtpHistoryStartTime.Name = "dtpHistoryStartTime";
            dtpHistoryStartTime.Size = new Size(400, 38);
            dtpHistoryStartTime.TabIndex = 0;
            // 
            // dtpHistoryEndTime
            // 
            dtpHistoryEndTime.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpHistoryEndTime.Format = DateTimePickerFormat.Custom;
            dtpHistoryEndTime.Location = new Point(156, 122);
            dtpHistoryEndTime.Name = "dtpHistoryEndTime";
            dtpHistoryEndTime.Size = new Size(400, 38);
            dtpHistoryEndTime.TabIndex = 1;
            // 
            // lblHistoryEndTime
            // 
            lblHistoryEndTime.AutoSize = true;
            lblHistoryEndTime.Location = new Point(40, 123);
            lblHistoryEndTime.Name = "lblHistoryEndTime";
            lblHistoryEndTime.Size = new Size(110, 31);
            lblHistoryEndTime.TabIndex = 3;
            lblHistoryEndTime.Text = "结束时间";
            // 
            // btnBrowseStatusLogDb
            // 
            btnBrowseStatusLogDb.Location = new Point(1143, 118);
            btnBrowseStatusLogDb.Name = "btnBrowseStatusLogDb";
            btnBrowseStatusLogDb.Size = new Size(120, 40);
            btnBrowseStatusLogDb.TabIndex = 11;
            btnBrowseStatusLogDb.Text = "浏览";
            btnBrowseStatusLogDb.UseVisualStyleBackColor = true;
            btnBrowseStatusLogDb.Click += btnBrowseStatusLogDb_Click;
            // 
            // btnBrowseCanFrameDb
            // 
            btnBrowseCanFrameDb.Location = new Point(1143, 50);
            btnBrowseCanFrameDb.Name = "btnBrowseCanFrameDb";
            btnBrowseCanFrameDb.Size = new Size(120, 40);
            btnBrowseCanFrameDb.TabIndex = 8;
            btnBrowseCanFrameDb.Text = "浏览";
            btnBrowseCanFrameDb.UseVisualStyleBackColor = true;
            btnBrowseCanFrameDb.Click += btnBrowseCanFrameDb_Click;
            // 
            // txtStatusLogDbPath
            // 
            txtStatusLogDbPath.Location = new Point(728, 122);
            txtStatusLogDbPath.Name = "txtStatusLogDbPath";
            txtStatusLogDbPath.Size = new Size(400, 38);
            txtStatusLogDbPath.TabIndex = 10;
            // 
            // txtCanFrameDbPath
            // 
            txtCanFrameDbPath.Location = new Point(728, 52);
            txtCanFrameDbPath.Name = "txtCanFrameDbPath";
            txtCanFrameDbPath.Size = new Size(400, 38);
            txtCanFrameDbPath.TabIndex = 7;
            // 
            // lblStatusLogDbPath
            // 
            lblStatusLogDbPath.AutoSize = true;
            lblStatusLogDbPath.Location = new Point(588, 129);
            lblStatusLogDbPath.Name = "lblStatusLogDbPath";
            lblStatusLogDbPath.Size = new Size(134, 31);
            lblStatusLogDbPath.TabIndex = 9;
            lblStatusLogDbPath.Text = "状态日志库";
            // 
            // lblCanFrameDbPath
            // 
            lblCanFrameDbPath.AutoSize = true;
            lblCanFrameDbPath.Location = new Point(588, 50);
            lblCanFrameDbPath.Name = "lblCanFrameDbPath";
            lblCanFrameDbPath.Size = new Size(110, 31);
            lblCanFrameDbPath.TabIndex = 6;
            lblCanFrameDbPath.Text = "历史帧库";
            // 
            // txtHistoryCanIdFilter
            // 
            txtHistoryCanIdFilter.Location = new Point(1438, 50);
            txtHistoryCanIdFilter.Name = "txtHistoryCanIdFilter";
            txtHistoryCanIdFilter.Size = new Size(237, 38);
            txtHistoryCanIdFilter.TabIndex = 5;
            // 
            // lblHistoryCanIdFilter
            // 
            lblHistoryCanIdFilter.AutoSize = true;
            lblHistoryCanIdFilter.Location = new Point(1316, 50);
            lblHistoryCanIdFilter.Name = "lblHistoryCanIdFilter";
            lblHistoryCanIdFilter.Size = new Size(99, 31);
            lblHistoryCanIdFilter.TabIndex = 4;
            lblHistoryCanIdFilter.Text = "CAN ID";
            // 
            // btnQueryHistory
            // 
            btnQueryHistory.Location = new Point(1714, 39);
            btnQueryHistory.Name = "btnQueryHistory";
            btnQueryHistory.Size = new Size(150, 66);
            btnQueryHistory.TabIndex = 12;
            btnQueryHistory.Text = "查询数据";
            btnQueryHistory.UseVisualStyleBackColor = true;
            btnQueryHistory.Click += btnQueryHistory_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel2.Controls.Add(dgvHistoryStatusLog, 1, 1);
            tableLayoutPanel2.Controls.Add(dgvHistoryCanFrames, 0, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 0, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel6, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 261);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(1870, 769);
            tableLayoutPanel2.TabIndex = 14;
            // 
            // dgvHistoryStatusLog
            // 
            dgvHistoryStatusLog.AllowUserToAddRows = false;
            dgvHistoryStatusLog.AllowUserToDeleteRows = false;
            dgvHistoryStatusLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Control;
            dataGridViewCellStyle5.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvHistoryStatusLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvHistoryStatusLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistoryStatusLog.Columns.AddRange(new DataGridViewColumn[] { colStatusLogTime, colStatusLogText, colStatusLogRemark });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvHistoryStatusLog.DefaultCellStyle = dataGridViewCellStyle6;
            dgvHistoryStatusLog.Dock = DockStyle.Fill;
            dgvHistoryStatusLog.Location = new Point(1127, 58);
            dgvHistoryStatusLog.Margin = new Padding(5);
            dgvHistoryStatusLog.Name = "dgvHistoryStatusLog";
            dgvHistoryStatusLog.ReadOnly = true;
            dgvHistoryStatusLog.RowHeadersVisible = false;
            dgvHistoryStatusLog.RowHeadersWidth = 51;
            dgvHistoryStatusLog.Size = new Size(738, 706);
            dgvHistoryStatusLog.TabIndex = 15;
            // 
            // colStatusLogTime
            // 
            colStatusLogTime.HeaderText = "时间";
            colStatusLogTime.MinimumWidth = 6;
            colStatusLogTime.Name = "colStatusLogTime";
            colStatusLogTime.ReadOnly = true;
            // 
            // colStatusLogText
            // 
            colStatusLogText.HeaderText = "信息";
            colStatusLogText.MinimumWidth = 6;
            colStatusLogText.Name = "colStatusLogText";
            colStatusLogText.ReadOnly = true;
            // 
            // colStatusLogRemark
            // 
            colStatusLogRemark.HeaderText = "备注";
            colStatusLogRemark.MinimumWidth = 6;
            colStatusLogRemark.Name = "colStatusLogRemark";
            colStatusLogRemark.ReadOnly = true;
            // 
            // dgvHistoryCanFrames
            // 
            dgvHistoryCanFrames.AllowUserToAddRows = false;
            dgvHistoryCanFrames.AllowUserToDeleteRows = false;
            dgvHistoryCanFrames.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = SystemColors.Control;
            dataGridViewCellStyle7.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvHistoryCanFrames.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvHistoryCanFrames.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistoryCanFrames.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvHistoryCanFrames.DefaultCellStyle = dataGridViewCellStyle8;
            dgvHistoryCanFrames.Dock = DockStyle.Fill;
            dgvHistoryCanFrames.Location = new Point(5, 58);
            dgvHistoryCanFrames.Margin = new Padding(5);
            dgvHistoryCanFrames.Name = "dgvHistoryCanFrames";
            dgvHistoryCanFrames.ReadOnly = true;
            dgvHistoryCanFrames.RowHeadersVisible = false;
            dgvHistoryCanFrames.RowHeadersWidth = 82;
            dgvHistoryCanFrames.Size = new Size(1112, 706);
            dgvHistoryCanFrames.TabIndex = 14;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.FillWeight = 56.2637253F;
            dataGridViewTextBoxColumn1.HeaderText = "时间";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.FillWeight = 49.2307663F;
            dataGridViewTextBoxColumn2.HeaderText = "canID";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.FillWeight = 140.659332F;
            dataGridViewTextBoxColumn3.HeaderText = "data";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 3;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel4.Controls.Add(btnDeleteHistory, 2, 0);
            tableLayoutPanel4.Controls.Add(lblHistoryTitle, 0, 0);
            tableLayoutPanel4.Controls.Add(btnExportCanFrames, 1, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 3);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new Size(1116, 47);
            tableLayoutPanel4.TabIndex = 16;
            // 
            // btnDeleteHistory
            // 
            btnDeleteHistory.Location = new Point(963, 3);
            btnDeleteHistory.Name = "btnDeleteHistory";
            btnDeleteHistory.Size = new Size(150, 41);
            btnDeleteHistory.TabIndex = 14;
            btnDeleteHistory.Text = "删除数据";
            btnDeleteHistory.UseVisualStyleBackColor = true;
            btnDeleteHistory.Click += btnDeleteHistory_Click;
            // 
            // lblHistoryTitle
            // 
            lblHistoryTitle.Anchor = AnchorStyles.Left;
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Location = new Point(3, 9);
            lblHistoryTitle.Margin = new Padding(3, 3, 3, 0);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(110, 31);
            lblHistoryTitle.TabIndex = 12;
            lblHistoryTitle.Text = "历史记录";
            // 
            // btnExportCanFrames
            // 
            btnExportCanFrames.Anchor = AnchorStyles.Right;
            btnExportCanFrames.Location = new Point(765, 3);
            btnExportCanFrames.Name = "btnExportCanFrames";
            btnExportCanFrames.Size = new Size(192, 41);
            btnExportCanFrames.TabIndex = 10;
            btnExportCanFrames.Text = "导出历史帧";
            btnExportCanFrames.UseVisualStyleBackColor = true;
            btnExportCanFrames.Click += btnExportCanFrames_Click;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 3;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel6.Controls.Add(btnDeleteStatusLog, 2, 0);
            tableLayoutPanel6.Controls.Add(lblStatusLogTitle, 0, 0);
            tableLayoutPanel6.Controls.Add(btnExportStatusLogs, 1, 0);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(1125, 3);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel6.Size = new Size(742, 47);
            tableLayoutPanel6.TabIndex = 17;
            // 
            // btnDeleteStatusLog
            // 
            btnDeleteStatusLog.Location = new Point(589, 3);
            btnDeleteStatusLog.Name = "btnDeleteStatusLog";
            btnDeleteStatusLog.Size = new Size(150, 41);
            btnDeleteStatusLog.TabIndex = 16;
            btnDeleteStatusLog.Text = "删除数据";
            btnDeleteStatusLog.UseVisualStyleBackColor = true;
            btnDeleteStatusLog.Click += btnDeleteStatusLog_Click;
            // 
            // lblStatusLogTitle
            // 
            lblStatusLogTitle.Anchor = AnchorStyles.Left;
            lblStatusLogTitle.AutoSize = true;
            lblStatusLogTitle.Location = new Point(3, 9);
            lblStatusLogTitle.Margin = new Padding(3, 3, 3, 0);
            lblStatusLogTitle.Name = "lblStatusLogTitle";
            lblStatusLogTitle.Size = new Size(110, 31);
            lblStatusLogTitle.TabIndex = 15;
            lblStatusLogTitle.Text = "日志记录";
            // 
            // btnExportStatusLogs
            // 
            btnExportStatusLogs.Anchor = AnchorStyles.Right;
            btnExportStatusLogs.Location = new Point(391, 3);
            btnExportStatusLogs.Name = "btnExportStatusLogs";
            btnExportStatusLogs.Size = new Size(192, 41);
            btnExportStatusLogs.TabIndex = 9;
            btnExportStatusLogs.Text = "导出状态日志";
            btnExportStatusLogs.UseVisualStyleBackColor = true;
            btnExportStatusLogs.Click += btnExportStatusLogs_Click;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tableLayoutPanel3);
            tabPage1.Location = new Point(4, 48);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1886, 1043);
            tabPage1.TabIndex = 3;
            tabPage1.Text = "系统日志";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(dgvSystemLog, 0, 1);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel5, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 3;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111107F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 77.77778F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111107F));
            tableLayoutPanel3.Size = new Size(1880, 1037);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // dgvSystemLog
            // 
            dgvSystemLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSystemLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSystemLog.Columns.AddRange(new DataGridViewColumn[] { colIndex, colTime, colLevel, colSource, colMessage, colException });
            dgvSystemLog.Dock = DockStyle.Fill;
            dgvSystemLog.Location = new Point(3, 118);
            dgvSystemLog.Name = "dgvSystemLog";
            dgvSystemLog.RowHeadersVisible = false;
            dgvSystemLog.RowHeadersWidth = 82;
            dgvSystemLog.Size = new Size(1874, 800);
            dgvSystemLog.TabIndex = 3;
            // 
            // colIndex
            // 
            colIndex.FillWeight = 5F;
            colIndex.HeaderText = "序号";
            colIndex.MinimumWidth = 10;
            colIndex.Name = "colIndex";
            // 
            // colTime
            // 
            colTime.FillWeight = 15F;
            colTime.HeaderText = "时间";
            colTime.MinimumWidth = 10;
            colTime.Name = "colTime";
            // 
            // colLevel
            // 
            colLevel.FillWeight = 8F;
            colLevel.HeaderText = "级别";
            colLevel.MinimumWidth = 10;
            colLevel.Name = "colLevel";
            // 
            // colSource
            // 
            colSource.FillWeight = 7F;
            colSource.HeaderText = "来源";
            colSource.MinimumWidth = 10;
            colSource.Name = "colSource";
            // 
            // colMessage
            // 
            colMessage.FillWeight = 45F;
            colMessage.HeaderText = "消息";
            colMessage.MinimumWidth = 10;
            colMessage.Name = "colMessage";
            // 
            // colException
            // 
            colException.FillWeight = 20F;
            colException.HeaderText = "异常信息";
            colException.MinimumWidth = 10;
            colException.Name = "colException";
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.Anchor = AnchorStyles.Left;
            tableLayoutPanel5.ColumnCount = 6;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel5.Controls.Add(btnClearFilter, 4, 1);
            tableLayoutPanel5.Controls.Add(dtpStartTime, 3, 0);
            tableLayoutPanel5.Controls.Add(label4, 2, 0);
            tableLayoutPanel5.Controls.Add(label5, 2, 1);
            tableLayoutPanel5.Controls.Add(label6, 0, 1);
            tableLayoutPanel5.Controls.Add(label7, 0, 0);
            tableLayoutPanel5.Controls.Add(cmbLevelFilter, 1, 0);
            tableLayoutPanel5.Controls.Add(cmbSourceFilter, 1, 1);
            tableLayoutPanel5.Controls.Add(dtpEndTime, 3, 1);
            tableLayoutPanel5.Controls.Add(btnSearch, 4, 0);
            tableLayoutPanel5.Controls.Add(btnExportAll, 5, 0);
            tableLayoutPanel5.Controls.Add(btnDeleteLogs, 5, 1);
            tableLayoutPanel5.Location = new Point(3, 3);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 2;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new Size(1798, 109);
            tableLayoutPanel5.TabIndex = 2;
            // 
            // btnClearFilter
            // 
            btnClearFilter.Anchor = AnchorStyles.Left;
            btnClearFilter.Location = new Point(890, 57);
            btnClearFilter.Margin = new Padding(10, 3, 10, 3);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(150, 49);
            btnClearFilter.TabIndex = 9;
            btnClearFilter.Text = "清空筛选";
            btnClearFilter.UseVisualStyleBackColor = true;
            btnClearFilter.Click += btnClearFilter_Click;
            // 
            // dtpStartTime
            // 
            dtpStartTime.Anchor = AnchorStyles.Left;
            dtpStartTime.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.Location = new Point(470, 8);
            dtpStartTime.Margin = new Padding(0, 3, 10, 3);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.Size = new Size(400, 38);
            dtpStartTime.TabIndex = 6;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(336, 11);
            label4.Margin = new Padding(10, 3, 0, 3);
            label4.Name = "label4";
            label4.Size = new Size(134, 31);
            label4.TabIndex = 0;
            label4.Text = "起始时间：";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(336, 66);
            label5.Margin = new Padding(10, 3, 0, 3);
            label5.Name = "label5";
            label5.Size = new Size(134, 31);
            label5.TabIndex = 1;
            label5.Text = "结束时间：";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Location = new Point(8, 66);
            label6.Margin = new Padding(8, 3, 3, 3);
            label6.Name = "label6";
            label6.Size = new Size(62, 31);
            label6.TabIndex = 2;
            label6.Text = "来源";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Location = new Point(8, 11);
            label7.Margin = new Padding(8, 3, 3, 3);
            label7.Name = "label7";
            label7.Size = new Size(62, 31);
            label7.TabIndex = 3;
            label7.Text = "级别";
            // 
            // cmbLevelFilter
            // 
            cmbLevelFilter.Anchor = AnchorStyles.Left;
            cmbLevelFilter.FormattingEnabled = true;
            cmbLevelFilter.Items.AddRange(new object[] { "全部", "Info", "Error", "Warning" });
            cmbLevelFilter.Location = new Point(76, 7);
            cmbLevelFilter.Margin = new Padding(3, 3, 8, 3);
            cmbLevelFilter.Name = "cmbLevelFilter";
            cmbLevelFilter.Size = new Size(242, 39);
            cmbLevelFilter.TabIndex = 4;
            // 
            // cmbSourceFilter
            // 
            cmbSourceFilter.Anchor = AnchorStyles.Left;
            cmbSourceFilter.FormattingEnabled = true;
            cmbSourceFilter.Items.AddRange(new object[] { "全部" });
            cmbSourceFilter.Location = new Point(76, 62);
            cmbSourceFilter.Margin = new Padding(3, 3, 8, 3);
            cmbSourceFilter.Name = "cmbSourceFilter";
            cmbSourceFilter.Size = new Size(242, 39);
            cmbSourceFilter.TabIndex = 5;
            // 
            // dtpEndTime
            // 
            dtpEndTime.Anchor = AnchorStyles.Left;
            dtpEndTime.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.Location = new Point(470, 62);
            dtpEndTime.Margin = new Padding(0, 3, 10, 3);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.Size = new Size(400, 38);
            dtpEndTime.TabIndex = 7;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Left;
            btnSearch.Location = new Point(890, 3);
            btnSearch.Margin = new Padding(10, 3, 10, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(150, 48);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "查询";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnExportAll
            // 
            btnExportAll.Anchor = AnchorStyles.Left;
            btnExportAll.Location = new Point(1053, 4);
            btnExportAll.Name = "btnExportAll";
            btnExportAll.Size = new Size(195, 46);
            btnExportAll.TabIndex = 10;
            btnExportAll.Text = "导出当前CSV";
            btnExportAll.UseVisualStyleBackColor = true;
            btnExportAll.Click += btnExportAll_Click;
            // 
            // btnDeleteLogs
            // 
            btnDeleteLogs.Anchor = AnchorStyles.Left;
            btnDeleteLogs.Location = new Point(1053, 58);
            btnDeleteLogs.Name = "btnDeleteLogs";
            btnDeleteLogs.Size = new Size(195, 46);
            btnDeleteLogs.TabIndex = 11;
            btnDeleteLogs.Text = "删除系统日志";
            btnDeleteLogs.UseVisualStyleBackColor = true;
            btnDeleteLogs.Click += btnDeleteLogs_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1894, 1136);
            Controls.Add(tabControl1);
            Controls.Add(statusStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5);
            Name = "MainForm";
            Text = "9T04-T80 EPS_Battery 上位机";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tabPageDebug.ResumeLayout(false);
            panelDebugPlaceholder.ResumeLayout(false);
            tableLayoutPanel12.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            tabPageRealtime.ResumeLayout(false);
            tableLayoutPanelMain.ResumeLayout(false);
            tableLayoutPanelRight.ResumeLayout(false);
            tableLayoutPanelAlertAndLog.ResumeLayout(false);
            tableLayoutPanel9.ResumeLayout(false);
            tableLayoutPanel9.PerformLayout();
            panel1.ResumeLayout(false);
            tableLayoutPanel13.ResumeLayout(false);
            tableLayoutPanel13.PerformLayout();
            tableLayoutPanel11.ResumeLayout(false);
            tableLayoutPanel10.ResumeLayout(false);
            tableLayoutPanelDgv.ResumeLayout(false);
            tableLayoutPanelDgv.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLog).EndInit();
            tableLayoutPanel7.ResumeLayout(false);
            groupBoxTrend.ResumeLayout(false);
            tableLayoutPanel8.ResumeLayout(false);
            tableLayoutPanel8.PerformLayout();
            tableLayoutPanelleft.ResumeLayout(false);
            tableLayoutPanelDevie.ResumeLayout(false);
            tableLayoutPanelDevie.PerformLayout();
            panelConnection.ResumeLayout(false);
            panelConnection.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBMS).EndInit();
            tabControl1.ResumeLayout(false);
            tabPageHistory.ResumeLayout(false);
            tableLayoutPanelHis.ResumeLayout(false);
            panelHistoryFilter.ResumeLayout(false);
            groupBoxHistoryFilter.ResumeLayout(false);
            groupBoxHistoryFilter.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistoryStatusLog).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistoryCanFrames).EndInit();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            tabPage1.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSystemLog).EndInit();
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer_rec;
        private StatusStrip statusStrip1;
        private ToolStripSplitButton toolStripSplitButton1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private TabPage tabPageDebug;
        private Panel panelDebugPlaceholder;
        private TabPage tabPageRealtime;
        private TabControl tabControl1;
        private TableLayoutPanel tableLayoutPanelMain;
        private TableLayoutPanel tableLayoutPanelleft;
        private TableLayoutPanel tableLayoutPanelRight;
        private TableLayoutPanel tableLayoutPanelAlertAndLog;
        private TabPage tabPageHistory;
        private TableLayoutPanel tableLayoutPanelHis;
        private Panel panelHistoryFilter;
        private TableLayoutPanel tableLayoutPanel2;
        private DataGridView dgvHistoryStatusLog;
        private DataGridViewTextBoxColumn colStatusLogTime;
        private DataGridViewTextBoxColumn colStatusLogText;
        private DataGridViewTextBoxColumn colStatusLogRemark;
        private DataGridView dgvHistoryCanFrames;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private Label lblHistoryTitle;
        private Label lblStatusLogTitle;
        private GroupBox groupBoxHistoryFilter;
        private Label lblHistoryQuerySummary;
        private Label lblHistoryStartTime;
        private Button btnExportStatusLogs;
        private DateTimePicker dtpHistoryStartTime;
        private DateTimePicker dtpHistoryEndTime;
        private Label lblHistoryEndTime;
        private Button btnBrowseStatusLogDb;
        private Button btnBrowseCanFrameDb;
        private TextBox txtStatusLogDbPath;
        private TextBox txtCanFrameDbPath;
        private Label lblStatusLogDbPath;
        private Label lblCanFrameDbPath;
        private TextBox txtHistoryCanIdFilter;
        private Label lblHistoryCanIdFilter;
        private Button btnQueryHistory;
        private GroupBox groupBoxLog;
        private Label label1;
        private Button btnBrowseFile;
        private Button btnStartUpgrade;
        private TextBox txtUpgradePath;
        private Label lblCanIndex;
        private Button btnRandomData;
        private Label lblBaudRate;
        private Button btnConnect;
        private ComboBox cB_CanInd;
        private ComboBox cB_BaudRate;
        private TableLayoutPanel tableLayoutPanelDevie;
        private Panel panelConnection;
        private Label label2;
        private GroupBox groupBox;
        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView dataGridViewBMS;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colValue;
        private DataGridViewTextBoxColumn colUnit;
        private Label label3;
        private TableLayoutPanel tableLayoutPanelDgv;
        private DataGridView dataGridViewLog;
        private DataGridViewTextBoxColumn ColumnLogTime;
        private DataGridViewTextBoxColumn ColumnLogType;
        private DataGridViewTextBoxColumn ColumnLogRemark;
        private Label labLog;
        private RichTextBox txtUpgradeLog;
        private ProgressBar progressBarUpgrade;
        private Button butLogClear;
        private TabPage tabPage1;
        private TableLayoutPanel tableLayoutPanel3;
        private DataGridView dgvSystemLog;
        private TableLayoutPanel tableLayoutPanel5;
        private Button btnClearFilter;
        private DateTimePicker dtpStartTime;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox cmbLevelFilter;
        private ComboBox cmbSourceFilter;
        private DateTimePicker dtpEndTime;
        private Button btnSearch;
        private Button btnExportAll;
        private DataGridViewTextBoxColumn colIndex;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colLevel;
        private DataGridViewTextBoxColumn colSource;
        private DataGridViewTextBoxColumn colMessage;
        private DataGridViewTextBoxColumn colException;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel6;
        private TableLayoutPanel tableLayoutPanel7;
        private GroupBox groupBoxTrend;
        private Panel panelTrendPlaceholder;
        private TableLayoutPanel tableLayoutPanel8;
        private Button btnStartRecord;
        private ComboBox cmbRecordInterval;
        private RadioButton radioRecordByTime;
        private RadioButton radioRecordByFrame;
        private Button btnStopRecord;
        private Button btnRefreshData;
        private Label lblRecordCount;
        private ComboBox comboBox1;
        private Label cansheb;
        private TableLayoutPanel tableLayoutPanel9;
        private Label label8;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel13;
        private TableLayoutPanel tableLayoutPanel11;
        private Label lblHeatingState;
        private Label lblChargeLimitState;
        private Label lblChargeMainState;
        private TableLayoutPanel tableLayoutPanel10;
        private Label lblCell7Alarm;
        private Label lblCell6Alarm;
        private Label lblCell5Alarm;
        private Label lblCell4Alarm;
        private Label lblCell3Alarm;
        private Label lblCell2Alarm;
        private Label lblCell1Alarm;
        private Label lblVoltageDiffAlarm;
        private Label lblTempDiffAlarm;
        private Label lblLowTempAlarm;
        private Label lblHighTempAlarm;
        private Label lblDischargeOverCurrentAlarm;
        private Label lblChargeOverCurrentAlarm;
        private Label lblPackOverVoltageAlarm;
        private Button btnDeleteLogs;
        private Button btnDeleteHistory;
        private Button btnExportCanFrames;
        private Button btnDeleteStatusLog;
        private TableLayoutPanel tableLayoutPanel12;
        private Panel panel2;
        private Panel panel3;
        private Label label10;
        private Label label;
        private Button btnResetDefaultPath;
        private Button btnSelectDataFolder;
        private Label lblDataStorePath;
        private TextBox txtDataStorePath;
    }
}



