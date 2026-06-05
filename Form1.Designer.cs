namespace W12_EPS_Battery
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            timer_rec = new System.Windows.Forms.Timer(components);
            statusStrip1 = new StatusStrip();
            toolStripSplitButton1 = new ToolStripSplitButton();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            tabControl1 = new TabControl();
            tabPageRealtime = new TabPage();
            groupBoxLog = new GroupBox();
            dataGridViewLog = new DataGridView();
            ColumnLogTime = new DataGridViewTextBoxColumn();
            ColumnLogType = new DataGridViewTextBoxColumn();
            ColumnLogRemark = new DataGridViewTextBoxColumn();
            groupBoxAlarm = new GroupBox();
            lblHeatingState = new Label();
            lblCell7Alarm = new Label();
            lblCell6Alarm = new Label();
            lblCell5Alarm = new Label();
            lblCell4Alarm = new Label();
            lblCell3Alarm = new Label();
            lblCell2Alarm = new Label();
            lblCell1Alarm = new Label();
            lblVoltageDiffAlarm = new Label();
            lblChargeLimitState = new Label();
            lblTempDiffAlarm = new Label();
            lblChargeMainState = new Label();
            lblLowTempAlarm = new Label();
            lblHighTempAlarm = new Label();
            lblDischargeOverCurrentAlarm = new Label();
            lblChargeOverCurrentAlarm = new Label();
            lblPackOverVoltageAlarm = new Label();
            groupBoxTrend = new GroupBox();
            panelTrendPlaceholder = new Panel();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            button2 = new Button();
            button1 = new Button();
            cB_BaudRate = new ComboBox();
            cB_CanInd = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            tabPageHistory = new TabPage();
            panelHistoryMain = new Panel();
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
            btnDeleteHistory = new Button();
            btnExportCanFrames = new Button();
            btnExportStatusLogs = new Button();
            groupBoxHistoryStatusLog = new GroupBox();
            dgvHistoryStatusLog = new DataGridView();
            colStatusLogTime = new DataGridViewTextBoxColumn();
            colStatusLogText = new DataGridViewTextBoxColumn();
            colStatusLogRemark = new DataGridViewTextBoxColumn();
            groupBoxHistoryCanFrames = new GroupBox();
            dgvHistoryCanFrames = new DataGridView();
            historyTimes = new DataGridViewTextBoxColumn();
            canId = new DataGridViewTextBoxColumn();
            historyData = new DataGridViewTextBoxColumn();
            tabPageDebug = new TabPage();
            panelDebugPlaceholder = new Panel();
            statusStrip1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPageRealtime.SuspendLayout();
            groupBoxLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLog).BeginInit();
            groupBoxAlarm.SuspendLayout();
            groupBoxTrend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            tabPageHistory.SuspendLayout();
            panelHistoryMain.SuspendLayout();
            groupBoxHistoryFilter.SuspendLayout();
            groupBoxHistoryStatusLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistoryStatusLog).BeginInit();
            groupBoxHistoryCanFrames.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistoryCanFrames).BeginInit();
            tabPageDebug.SuspendLayout();
            SuspendLayout();
            // 
            // timer_rec
            // 
            timer_rec.Interval = 10;
            timer_rec.Tick += timer_rec_Tick;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripSplitButton1, toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 1095);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(2, 0, 22, 0);
            statusStrip1.Size = new Size(1839, 41);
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
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageRealtime);
            tabControl1.Controls.Add(tabPageHistory);
            tabControl1.Controls.Add(tabPageDebug);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.ItemSize = new Size(180, 44);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(5);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1839, 1095);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 1;
            tabControl1.DrawItem += tabControl1_DrawItem;
            // 
            // tabPageRealtime
            // 
            tabPageRealtime.Controls.Add(groupBoxLog);
            tabPageRealtime.Controls.Add(groupBoxAlarm);
            tabPageRealtime.Controls.Add(groupBoxTrend);
            tabPageRealtime.Controls.Add(dataGridView1);
            tabPageRealtime.Controls.Add(groupBox1);
            tabPageRealtime.Location = new Point(4, 48);
            tabPageRealtime.Margin = new Padding(5);
            tabPageRealtime.Name = "tabPageRealtime";
            tabPageRealtime.Padding = new Padding(5);
            tabPageRealtime.Size = new Size(1831, 1043);
            tabPageRealtime.TabIndex = 0;
            tabPageRealtime.Text = "实时监控";
            tabPageRealtime.UseVisualStyleBackColor = true;
            // 
            // groupBoxLog
            // 
            groupBoxLog.Controls.Add(dataGridViewLog);
            groupBoxLog.Location = new Point(1101, 547);
            groupBoxLog.Margin = new Padding(5);
            groupBoxLog.Name = "groupBoxLog";
            groupBoxLog.Padding = new Padding(5);
            groupBoxLog.Size = new Size(712, 488);
            groupBoxLog.TabIndex = 6;
            groupBoxLog.TabStop = false;
            groupBoxLog.Text = "状态/告警日志";
            // 
            // dataGridViewLog
            // 
            dataGridViewLog.AllowUserToAddRows = false;
            dataGridViewLog.AllowUserToDeleteRows = false;
            dataGridViewLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLog.Columns.AddRange(new DataGridViewColumn[] { ColumnLogTime, ColumnLogType, ColumnLogRemark });
            dataGridViewLog.Dock = DockStyle.Fill;
            dataGridViewLog.Location = new Point(5, 36);
            dataGridViewLog.Margin = new Padding(5);
            dataGridViewLog.Name = "dataGridViewLog";
            dataGridViewLog.ReadOnly = true;
            dataGridViewLog.RowHeadersVisible = false;
            dataGridViewLog.RowHeadersWidth = 51;
            dataGridViewLog.Size = new Size(702, 447);
            dataGridViewLog.TabIndex = 0;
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
            // groupBoxAlarm
            // 
            groupBoxAlarm.Controls.Add(lblHeatingState);
            groupBoxAlarm.Controls.Add(lblCell7Alarm);
            groupBoxAlarm.Controls.Add(lblCell6Alarm);
            groupBoxAlarm.Controls.Add(lblCell5Alarm);
            groupBoxAlarm.Controls.Add(lblCell4Alarm);
            groupBoxAlarm.Controls.Add(lblCell3Alarm);
            groupBoxAlarm.Controls.Add(lblCell2Alarm);
            groupBoxAlarm.Controls.Add(lblCell1Alarm);
            groupBoxAlarm.Controls.Add(lblVoltageDiffAlarm);
            groupBoxAlarm.Controls.Add(lblChargeLimitState);
            groupBoxAlarm.Controls.Add(lblTempDiffAlarm);
            groupBoxAlarm.Controls.Add(lblChargeMainState);
            groupBoxAlarm.Controls.Add(lblLowTempAlarm);
            groupBoxAlarm.Controls.Add(lblHighTempAlarm);
            groupBoxAlarm.Controls.Add(lblDischargeOverCurrentAlarm);
            groupBoxAlarm.Controls.Add(lblChargeOverCurrentAlarm);
            groupBoxAlarm.Controls.Add(lblPackOverVoltageAlarm);
            groupBoxAlarm.Location = new Point(585, 547);
            groupBoxAlarm.Margin = new Padding(5);
            groupBoxAlarm.Name = "groupBoxAlarm";
            groupBoxAlarm.Padding = new Padding(5);
            groupBoxAlarm.Size = new Size(507, 484);
            groupBoxAlarm.TabIndex = 4;
            groupBoxAlarm.TabStop = false;
            groupBoxAlarm.Text = "状态/告警显示";
            // 
            // lblHeatingState
            // 
            lblHeatingState.BackColor = Color.Gainsboro;
            lblHeatingState.BorderStyle = BorderStyle.FixedSingle;
            lblHeatingState.Location = new Point(368, 414);
            lblHeatingState.Margin = new Padding(5, 0, 5, 0);
            lblHeatingState.Name = "lblHeatingState";
            lblHeatingState.Size = new Size(120, 52);
            lblHeatingState.TabIndex = 2;
            lblHeatingState.Text = "加热通道";
            lblHeatingState.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell7Alarm
            // 
            lblCell7Alarm.BackColor = Color.Gainsboro;
            lblCell7Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell7Alarm.Location = new Point(285, 361);
            lblCell7Alarm.Margin = new Padding(5, 0, 5, 0);
            lblCell7Alarm.Name = "lblCell7Alarm";
            lblCell7Alarm.Size = new Size(190, 40);
            lblCell7Alarm.TabIndex = 16;
            lblCell7Alarm.Text = "单压7告警位";
            lblCell7Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell6Alarm
            // 
            lblCell6Alarm.BackColor = Color.Gainsboro;
            lblCell6Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell6Alarm.Location = new Point(285, 306);
            lblCell6Alarm.Margin = new Padding(5, 0, 5, 0);
            lblCell6Alarm.Name = "lblCell6Alarm";
            lblCell6Alarm.Size = new Size(190, 40);
            lblCell6Alarm.TabIndex = 15;
            lblCell6Alarm.Text = "单压6告警位";
            lblCell6Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell5Alarm
            // 
            lblCell5Alarm.BackColor = Color.Gainsboro;
            lblCell5Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell5Alarm.Location = new Point(285, 251);
            lblCell5Alarm.Margin = new Padding(5, 0, 5, 0);
            lblCell5Alarm.Name = "lblCell5Alarm";
            lblCell5Alarm.Size = new Size(190, 40);
            lblCell5Alarm.TabIndex = 14;
            lblCell5Alarm.Text = "单压5告警位";
            lblCell5Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell4Alarm
            // 
            lblCell4Alarm.BackColor = Color.Gainsboro;
            lblCell4Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell4Alarm.Location = new Point(285, 196);
            lblCell4Alarm.Margin = new Padding(5, 0, 5, 0);
            lblCell4Alarm.Name = "lblCell4Alarm";
            lblCell4Alarm.Size = new Size(190, 40);
            lblCell4Alarm.TabIndex = 13;
            lblCell4Alarm.Text = "单压4告警位";
            lblCell4Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell3Alarm
            // 
            lblCell3Alarm.BackColor = Color.Gainsboro;
            lblCell3Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell3Alarm.Location = new Point(285, 141);
            lblCell3Alarm.Margin = new Padding(5, 0, 5, 0);
            lblCell3Alarm.Name = "lblCell3Alarm";
            lblCell3Alarm.Size = new Size(190, 40);
            lblCell3Alarm.TabIndex = 12;
            lblCell3Alarm.Text = "单压3告警位";
            lblCell3Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell2Alarm
            // 
            lblCell2Alarm.BackColor = Color.Gainsboro;
            lblCell2Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell2Alarm.Location = new Point(285, 86);
            lblCell2Alarm.Margin = new Padding(5, 0, 5, 0);
            lblCell2Alarm.Name = "lblCell2Alarm";
            lblCell2Alarm.Size = new Size(190, 40);
            lblCell2Alarm.TabIndex = 11;
            lblCell2Alarm.Text = "单压2告警位";
            lblCell2Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell1Alarm
            // 
            lblCell1Alarm.BackColor = Color.Gainsboro;
            lblCell1Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell1Alarm.Location = new Point(285, 31);
            lblCell1Alarm.Margin = new Padding(5, 0, 5, 0);
            lblCell1Alarm.Name = "lblCell1Alarm";
            lblCell1Alarm.Size = new Size(190, 40);
            lblCell1Alarm.TabIndex = 10;
            lblCell1Alarm.Text = "单压1告警位";
            lblCell1Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblVoltageDiffAlarm
            // 
            lblVoltageDiffAlarm.BackColor = Color.Gainsboro;
            lblVoltageDiffAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblVoltageDiffAlarm.Location = new Point(25, 361);
            lblVoltageDiffAlarm.Margin = new Padding(5, 0, 5, 0);
            lblVoltageDiffAlarm.Name = "lblVoltageDiffAlarm";
            lblVoltageDiffAlarm.Size = new Size(190, 40);
            lblVoltageDiffAlarm.TabIndex = 7;
            lblVoltageDiffAlarm.Text = "压差告警";
            lblVoltageDiffAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblChargeLimitState
            // 
            lblChargeLimitState.BackColor = Color.Gainsboro;
            lblChargeLimitState.BorderStyle = BorderStyle.FixedSingle;
            lblChargeLimitState.Location = new Point(190, 414);
            lblChargeLimitState.Margin = new Padding(5, 0, 5, 0);
            lblChargeLimitState.Name = "lblChargeLimitState";
            lblChargeLimitState.Size = new Size(165, 52);
            lblChargeLimitState.TabIndex = 1;
            lblChargeLimitState.Text = "限流回路状态";
            lblChargeLimitState.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTempDiffAlarm
            // 
            lblTempDiffAlarm.BackColor = Color.Gainsboro;
            lblTempDiffAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblTempDiffAlarm.Location = new Point(25, 306);
            lblTempDiffAlarm.Margin = new Padding(5, 0, 5, 0);
            lblTempDiffAlarm.Name = "lblTempDiffAlarm";
            lblTempDiffAlarm.Size = new Size(190, 40);
            lblTempDiffAlarm.TabIndex = 6;
            lblTempDiffAlarm.Text = "温差告警";
            lblTempDiffAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblChargeMainState
            // 
            lblChargeMainState.BackColor = Color.Gainsboro;
            lblChargeMainState.BorderStyle = BorderStyle.FixedSingle;
            lblChargeMainState.Location = new Point(9, 414);
            lblChargeMainState.Margin = new Padding(5, 0, 5, 0);
            lblChargeMainState.Name = "lblChargeMainState";
            lblChargeMainState.Size = new Size(165, 52);
            lblChargeMainState.TabIndex = 0;
            lblChargeMainState.Text = "充电回路状态";
            lblChargeMainState.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLowTempAlarm
            // 
            lblLowTempAlarm.BackColor = Color.Gainsboro;
            lblLowTempAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblLowTempAlarm.Location = new Point(26, 251);
            lblLowTempAlarm.Margin = new Padding(5, 0, 5, 0);
            lblLowTempAlarm.Name = "lblLowTempAlarm";
            lblLowTempAlarm.Size = new Size(190, 40);
            lblLowTempAlarm.TabIndex = 5;
            lblLowTempAlarm.Text = "低温告警";
            lblLowTempAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHighTempAlarm
            // 
            lblHighTempAlarm.BackColor = Color.Gainsboro;
            lblHighTempAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblHighTempAlarm.Location = new Point(26, 196);
            lblHighTempAlarm.Margin = new Padding(5, 0, 5, 0);
            lblHighTempAlarm.Name = "lblHighTempAlarm";
            lblHighTempAlarm.Size = new Size(190, 40);
            lblHighTempAlarm.TabIndex = 4;
            lblHighTempAlarm.Text = "高温告警";
            lblHighTempAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDischargeOverCurrentAlarm
            // 
            lblDischargeOverCurrentAlarm.BackColor = Color.Gainsboro;
            lblDischargeOverCurrentAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblDischargeOverCurrentAlarm.Location = new Point(26, 141);
            lblDischargeOverCurrentAlarm.Margin = new Padding(5, 0, 5, 0);
            lblDischargeOverCurrentAlarm.Name = "lblDischargeOverCurrentAlarm";
            lblDischargeOverCurrentAlarm.Size = new Size(190, 40);
            lblDischargeOverCurrentAlarm.TabIndex = 3;
            lblDischargeOverCurrentAlarm.Text = "放电过流告警";
            lblDischargeOverCurrentAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblChargeOverCurrentAlarm
            // 
            lblChargeOverCurrentAlarm.BackColor = Color.Gainsboro;
            lblChargeOverCurrentAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblChargeOverCurrentAlarm.Location = new Point(28, 86);
            lblChargeOverCurrentAlarm.Margin = new Padding(5, 0, 5, 0);
            lblChargeOverCurrentAlarm.Name = "lblChargeOverCurrentAlarm";
            lblChargeOverCurrentAlarm.Size = new Size(190, 40);
            lblChargeOverCurrentAlarm.TabIndex = 2;
            lblChargeOverCurrentAlarm.Text = "充电过流告警";
            lblChargeOverCurrentAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPackOverVoltageAlarm
            // 
            lblPackOverVoltageAlarm.BackColor = Color.Gainsboro;
            lblPackOverVoltageAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblPackOverVoltageAlarm.Location = new Point(28, 31);
            lblPackOverVoltageAlarm.Margin = new Padding(5, 0, 5, 0);
            lblPackOverVoltageAlarm.Name = "lblPackOverVoltageAlarm";
            lblPackOverVoltageAlarm.Size = new Size(190, 40);
            lblPackOverVoltageAlarm.TabIndex = 0;
            lblPackOverVoltageAlarm.Text = "电池组电压";
            lblPackOverVoltageAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // groupBoxTrend
            // 
            groupBoxTrend.Controls.Add(panelTrendPlaceholder);
            groupBoxTrend.Location = new Point(585, 43);
            groupBoxTrend.Margin = new Padding(5);
            groupBoxTrend.Name = "groupBoxTrend";
            groupBoxTrend.Padding = new Padding(5);
            groupBoxTrend.Size = new Size(1224, 494);
            groupBoxTrend.TabIndex = 5;
            groupBoxTrend.TabStop = false;
            groupBoxTrend.Text = "电压/电流曲线";
            // 
            // panelTrendPlaceholder
            // 
            panelTrendPlaceholder.BorderStyle = BorderStyle.FixedSingle;
            panelTrendPlaceholder.Dock = DockStyle.Fill;
            panelTrendPlaceholder.Location = new Point(5, 36);
            panelTrendPlaceholder.Margin = new Padding(5);
            panelTrendPlaceholder.Name = "panelTrendPlaceholder";
            panelTrendPlaceholder.Size = new Size(1214, 453);
            panelTrendPlaceholder.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dataGridView1.Location = new Point(36, 264);
            dataGridView1.Margin = new Padding(5);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(510, 654);
            dataGridView1.TabIndex = 2;
            // 
            // Column1
            // 
            Column1.HeaderText = "名称";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "数值";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "单位/备注";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(cB_BaudRate);
            groupBox1.Controls.Add(cB_CanInd);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(36, 43);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(510, 211);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "通讯连接";
            // 
            // button2
            // 
            button2.Location = new Point(325, 122);
            button2.Margin = new Padding(5);
            button2.Name = "button2";
            button2.Size = new Size(149, 60);
            button2.TabIndex = 5;
            button2.Text = "随机数据";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(325, 46);
            button1.Margin = new Padding(5);
            button1.Name = "button1";
            button1.Size = new Size(149, 60);
            button1.TabIndex = 4;
            button1.Text = "连接can";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // cB_BaudRate
            // 
            cB_BaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cB_BaudRate.FormattingEnabled = true;
            cB_BaudRate.Location = new Point(177, 132);
            cB_BaudRate.Margin = new Padding(5);
            cB_BaudRate.Name = "cB_BaudRate";
            cB_BaudRate.Size = new Size(121, 39);
            cB_BaudRate.TabIndex = 3;
            // 
            // cB_CanInd
            // 
            cB_CanInd.DropDownStyle = ComboBoxStyle.DropDownList;
            cB_CanInd.FormattingEnabled = true;
            cB_CanInd.Location = new Point(177, 56);
            cB_CanInd.Margin = new Padding(5);
            cB_CanInd.Name = "cB_CanInd";
            cB_CanInd.Size = new Size(121, 39);
            cB_CanInd.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 136);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(86, 31);
            label2.TabIndex = 1;
            label2.Text = "波特率";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 60);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(102, 31);
            label1.TabIndex = 0;
            label1.Text = "can通道";
            // 
            // tabPageHistory
            // 
            tabPageHistory.Controls.Add(panelHistoryMain);
            tabPageHistory.Location = new Point(4, 48);
            tabPageHistory.Margin = new Padding(5);
            tabPageHistory.Name = "tabPageHistory";
            tabPageHistory.Padding = new Padding(5);
            tabPageHistory.Size = new Size(1831, 1043);
            tabPageHistory.TabIndex = 1;
            tabPageHistory.Text = "历史查询";
            tabPageHistory.UseVisualStyleBackColor = true;
            // 
            // panelHistoryMain
            // 
            panelHistoryMain.BorderStyle = BorderStyle.FixedSingle;
            panelHistoryMain.Controls.Add(groupBoxHistoryFilter);
            panelHistoryMain.Controls.Add(btnExportCanFrames);
            panelHistoryMain.Controls.Add(btnExportStatusLogs);
            panelHistoryMain.Controls.Add(groupBoxHistoryStatusLog);
            panelHistoryMain.Controls.Add(groupBoxHistoryCanFrames);
            panelHistoryMain.Dock = DockStyle.Fill;
            panelHistoryMain.Location = new Point(5, 5);
            panelHistoryMain.Margin = new Padding(5);
            panelHistoryMain.Name = "panelHistoryMain";
            panelHistoryMain.Size = new Size(1821, 1033);
            panelHistoryMain.TabIndex = 0;
            // 
            // groupBoxHistoryFilter
            // 
            groupBoxHistoryFilter.Controls.Add(lblHistoryStartTime);
            groupBoxHistoryFilter.Controls.Add(dtpHistoryStartTime);
            groupBoxHistoryFilter.Controls.Add(dtpHistoryEndTime);
            groupBoxHistoryFilter.Controls.Add(lblHistoryEndTime);
            groupBoxHistoryFilter.Controls.Add(btnBrowseStatusLogDb);
            groupBoxHistoryFilter.Controls.Add(btnDeleteHistory);
            groupBoxHistoryFilter.Controls.Add(btnBrowseCanFrameDb);
            groupBoxHistoryFilter.Controls.Add(txtStatusLogDbPath);
            groupBoxHistoryFilter.Controls.Add(txtCanFrameDbPath);
            groupBoxHistoryFilter.Controls.Add(lblStatusLogDbPath);
            groupBoxHistoryFilter.Controls.Add(lblCanFrameDbPath);
            groupBoxHistoryFilter.Controls.Add(txtHistoryCanIdFilter);
            groupBoxHistoryFilter.Controls.Add(lblHistoryCanIdFilter);
            groupBoxHistoryFilter.Controls.Add(btnQueryHistory);
            groupBoxHistoryFilter.Location = new Point(21, 21);
            groupBoxHistoryFilter.Name = "groupBoxHistoryFilter";
            groupBoxHistoryFilter.Size = new Size(1753, 209);
            groupBoxHistoryFilter.TabIndex = 11;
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
            dtpHistoryEndTime.Location = new Point(782, 49);
            dtpHistoryEndTime.Name = "dtpHistoryEndTime";
            dtpHistoryEndTime.Size = new Size(400, 38);
            dtpHistoryEndTime.TabIndex = 1;
            // 
            // lblHistoryEndTime
            // 
            lblHistoryEndTime.AutoSize = true;
            lblHistoryEndTime.Location = new Point(646, 49);
            lblHistoryEndTime.Name = "lblHistoryEndTime";
            lblHistoryEndTime.Size = new Size(110, 31);
            lblHistoryEndTime.TabIndex = 3;
            lblHistoryEndTime.Text = "结束时间";
            // 
            // btnBrowseStatusLogDb
            // 
            btnBrowseStatusLogDb.Location = new Point(1211, 144);
            btnBrowseStatusLogDb.Name = "btnBrowseStatusLogDb";
            btnBrowseStatusLogDb.Size = new Size(120, 40);
            btnBrowseStatusLogDb.TabIndex = 11;
            btnBrowseStatusLogDb.Text = "浏览";
            btnBrowseStatusLogDb.UseVisualStyleBackColor = true;
            btnBrowseStatusLogDb.Click += btnBrowseStatusLogDb_Click;
            // 
            // btnBrowseCanFrameDb
            // 
            btnBrowseCanFrameDb.Location = new Point(1211, 94);
            btnBrowseCanFrameDb.Name = "btnBrowseCanFrameDb";
            btnBrowseCanFrameDb.Size = new Size(120, 40);
            btnBrowseCanFrameDb.TabIndex = 8;
            btnBrowseCanFrameDb.Text = "浏览";
            btnBrowseCanFrameDb.UseVisualStyleBackColor = true;
            btnBrowseCanFrameDb.Click += btnBrowseCanFrameDb_Click;
            // 
            // txtStatusLogDbPath
            // 
            txtStatusLogDbPath.Location = new Point(156, 146);
            txtStatusLogDbPath.Name = "txtStatusLogDbPath";
            txtStatusLogDbPath.Size = new Size(1026, 38);
            txtStatusLogDbPath.TabIndex = 10;
            // 
            // txtCanFrameDbPath
            // 
            txtCanFrameDbPath.Location = new Point(156, 98);
            txtCanFrameDbPath.Name = "txtCanFrameDbPath";
            txtCanFrameDbPath.Size = new Size(1026, 38);
            txtCanFrameDbPath.TabIndex = 7;
            // 
            // lblStatusLogDbPath
            // 
            lblStatusLogDbPath.AutoSize = true;
            lblStatusLogDbPath.Location = new Point(12, 149);
            lblStatusLogDbPath.Name = "lblStatusLogDbPath";
            lblStatusLogDbPath.Size = new Size(134, 31);
            lblStatusLogDbPath.TabIndex = 9;
            lblStatusLogDbPath.Text = "状态日志库";
            // 
            // lblCanFrameDbPath
            // 
            lblCanFrameDbPath.AutoSize = true;
            lblCanFrameDbPath.Location = new Point(26, 101);
            lblCanFrameDbPath.Name = "lblCanFrameDbPath";
            lblCanFrameDbPath.Size = new Size(110, 31);
            lblCanFrameDbPath.TabIndex = 6;
            lblCanFrameDbPath.Text = "历史帧库";
            // 
            // txtHistoryCanIdFilter
            // 
            txtHistoryCanIdFilter.Location = new Point(1336, 50);
            txtHistoryCanIdFilter.Name = "txtHistoryCanIdFilter";
            txtHistoryCanIdFilter.Size = new Size(237, 38);
            txtHistoryCanIdFilter.TabIndex = 5;
            // 
            // lblHistoryCanIdFilter
            // 
            lblHistoryCanIdFilter.AutoSize = true;
            lblHistoryCanIdFilter.Location = new Point(1211, 53);
            lblHistoryCanIdFilter.Name = "lblHistoryCanIdFilter";
            lblHistoryCanIdFilter.Size = new Size(99, 31);
            lblHistoryCanIdFilter.TabIndex = 4;
            lblHistoryCanIdFilter.Text = "CAN ID";
            // 
            // btnQueryHistory
            // 
            btnQueryHistory.Location = new Point(1592, 49);
            btnQueryHistory.Name = "btnQueryHistory";
            btnQueryHistory.Size = new Size(150, 46);
            btnQueryHistory.TabIndex = 12;
            btnQueryHistory.Text = "查询数据";
            btnQueryHistory.UseVisualStyleBackColor = true;
            btnQueryHistory.Click += btnQueryHistory_Click;
            // 
            // btnDeleteHistory
            // 
            btnDeleteHistory.Location = new Point(1592, 113);
            btnDeleteHistory.Name = "btnDeleteHistory";
            btnDeleteHistory.Size = new Size(150, 46);
            btnDeleteHistory.TabIndex = 13;
            btnDeleteHistory.Text = "删除数据";
            btnDeleteHistory.UseVisualStyleBackColor = true;
            btnDeleteHistory.Click += btnDeleteHistory_Click;
            // 
            // btnExportCanFrames
            // 
            btnExportCanFrames.Location = new Point(856, 246);
            btnExportCanFrames.Name = "btnExportCanFrames";
            btnExportCanFrames.Size = new Size(150, 46);
            btnExportCanFrames.TabIndex = 10;
            btnExportCanFrames.Text = "导出历史帧";
            btnExportCanFrames.UseVisualStyleBackColor = true;
            btnExportCanFrames.Click += btnExportCanFrames_Click;
            // 
            // btnExportStatusLogs
            // 
            btnExportStatusLogs.Location = new Point(1629, 246);
            btnExportStatusLogs.Name = "btnExportStatusLogs";
            btnExportStatusLogs.Size = new Size(150, 46);
            btnExportStatusLogs.TabIndex = 9;
            btnExportStatusLogs.Text = "导出状态日志";
            btnExportStatusLogs.UseVisualStyleBackColor = true;
            btnExportStatusLogs.Click += btnExportStatusLogs_Click;
            // 
            // groupBoxHistoryStatusLog
            // 
            groupBoxHistoryStatusLog.Controls.Add(dgvHistoryStatusLog);
            groupBoxHistoryStatusLog.Location = new Point(1060, 300);
            groupBoxHistoryStatusLog.Margin = new Padding(5);
            groupBoxHistoryStatusLog.Name = "groupBoxHistoryStatusLog";
            groupBoxHistoryStatusLog.Padding = new Padding(5);
            groupBoxHistoryStatusLog.Size = new Size(719, 727);
            groupBoxHistoryStatusLog.TabIndex = 8;
            groupBoxHistoryStatusLog.TabStop = false;
            groupBoxHistoryStatusLog.Text = "状态/告警日志";
            // 
            // dgvHistoryStatusLog
            // 
            dgvHistoryStatusLog.AllowUserToAddRows = false;
            dgvHistoryStatusLog.AllowUserToDeleteRows = false;
            dgvHistoryStatusLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistoryStatusLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistoryStatusLog.Columns.AddRange(new DataGridViewColumn[] { colStatusLogTime, colStatusLogText, colStatusLogRemark });
            dgvHistoryStatusLog.Dock = DockStyle.Fill;
            dgvHistoryStatusLog.Location = new Point(5, 36);
            dgvHistoryStatusLog.Margin = new Padding(5);
            dgvHistoryStatusLog.Name = "dgvHistoryStatusLog";
            dgvHistoryStatusLog.ReadOnly = true;
            dgvHistoryStatusLog.RowHeadersVisible = false;
            dgvHistoryStatusLog.RowHeadersWidth = 51;
            dgvHistoryStatusLog.Size = new Size(709, 686);
            dgvHistoryStatusLog.TabIndex = 0;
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
            // groupBoxHistoryCanFrames
            // 
            groupBoxHistoryCanFrames.Controls.Add(dgvHistoryCanFrames);
            groupBoxHistoryCanFrames.Location = new Point(21, 300);
            groupBoxHistoryCanFrames.Name = "groupBoxHistoryCanFrames";
            groupBoxHistoryCanFrames.Size = new Size(988, 736);
            groupBoxHistoryCanFrames.TabIndex = 7;
            groupBoxHistoryCanFrames.TabStop = false;
            groupBoxHistoryCanFrames.Text = "历史数据";
            // 
            // dgvHistoryCanFrames
            // 
            dgvHistoryCanFrames.AllowUserToAddRows = false;
            dgvHistoryCanFrames.AllowUserToDeleteRows = false;
            dgvHistoryCanFrames.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistoryCanFrames.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistoryCanFrames.Columns.AddRange(new DataGridViewColumn[] { historyTimes, canId, historyData });
            dgvHistoryCanFrames.Dock = DockStyle.Fill;
            dgvHistoryCanFrames.Location = new Point(3, 34);
            dgvHistoryCanFrames.Margin = new Padding(5);
            dgvHistoryCanFrames.Name = "dgvHistoryCanFrames";
            dgvHistoryCanFrames.ReadOnly = true;
            dgvHistoryCanFrames.RowHeadersVisible = false;
            dgvHistoryCanFrames.RowHeadersWidth = 82;
            dgvHistoryCanFrames.Size = new Size(982, 699);
            dgvHistoryCanFrames.TabIndex = 1;
            // 
            // historyTimes
            // 
            historyTimes.FillWeight = 56.2637253F;
            historyTimes.HeaderText = "时间";
            historyTimes.MinimumWidth = 6;
            historyTimes.Name = "historyTimes";
            historyTimes.ReadOnly = true;
            // 
            // canId
            // 
            canId.FillWeight = 49.2307663F;
            canId.HeaderText = "canID";
            canId.MinimumWidth = 6;
            canId.Name = "canId";
            canId.ReadOnly = true;
            // 
            // historyData
            // 
            historyData.FillWeight = 140.659332F;
            historyData.HeaderText = "data";
            historyData.MinimumWidth = 6;
            historyData.Name = "historyData";
            historyData.ReadOnly = true;
            // 
            // tabPageDebug
            // 
            tabPageDebug.Controls.Add(panelDebugPlaceholder);
            tabPageDebug.Location = new Point(4, 48);
            tabPageDebug.Margin = new Padding(5);
            tabPageDebug.Name = "tabPageDebug";
            tabPageDebug.Padding = new Padding(5);
            tabPageDebug.Size = new Size(1831, 1043);
            tabPageDebug.TabIndex = 2;
            tabPageDebug.Text = "调试/配置";
            tabPageDebug.UseVisualStyleBackColor = true;
            // 
            // panelDebugPlaceholder
            // 
            panelDebugPlaceholder.BorderStyle = BorderStyle.FixedSingle;
            panelDebugPlaceholder.Dock = DockStyle.Fill;
            panelDebugPlaceholder.Location = new Point(5, 5);
            panelDebugPlaceholder.Margin = new Padding(5);
            panelDebugPlaceholder.Name = "panelDebugPlaceholder";
            panelDebugPlaceholder.Size = new Size(1821, 1033);
            panelDebugPlaceholder.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(14F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1839, 1136);
            Controls.Add(tabControl1);
            Controls.Add(statusStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5);
            Name = "Form1";
            Text = "W12 EPS Battery 上位机";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPageRealtime.ResumeLayout(false);
            groupBoxLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewLog).EndInit();
            groupBoxAlarm.ResumeLayout(false);
            groupBoxTrend.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabPageHistory.ResumeLayout(false);
            panelHistoryMain.ResumeLayout(false);
            groupBoxHistoryFilter.ResumeLayout(false);
            groupBoxHistoryFilter.PerformLayout();
            groupBoxHistoryStatusLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistoryStatusLog).EndInit();
            groupBoxHistoryCanFrames.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistoryCanFrames).EndInit();
            tabPageDebug.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer_rec;
        private StatusStrip statusStrip1;
        private ToolStripSplitButton toolStripSplitButton1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private TabControl tabControl1;
        private TabPage tabPageRealtime;
        private GroupBox groupBoxTrend;
        private Panel panelTrendPlaceholder;
        private Label lblCell7Alarm;
        private Label lblCell6Alarm;
        private Label lblCell5Alarm;
        private Label lblCell4Alarm;
        private Label lblCell3Alarm;
        private Label lblCell2Alarm;
        private Label lblCell1Alarm;
        private Label lblHeatingState;
        private Label lblChargeLimitState;
        private Label lblChargeMainState;
        private GroupBox groupBoxAlarm;
        private Label lblVoltageDiffAlarm;
        private Label lblTempDiffAlarm;
        private Label lblLowTempAlarm;
        private Label lblHighTempAlarm;
        private Label lblDischargeOverCurrentAlarm;
        private Label lblChargeOverCurrentAlarm;
        private Label lblPackOverVoltageAlarm;
        private GroupBox groupBoxLog;
        private DataGridView dataGridViewLog;
        private DataGridViewTextBoxColumn ColumnLogTime;
        private DataGridViewTextBoxColumn ColumnLogType;
        private DataGridViewTextBoxColumn ColumnLogRemark;
        private TabPage tabPageHistory;
        private TabPage tabPageDebug;
        private Panel panelHistoryMain;
        private Panel panelDebugPlaceholder;
        private GroupBox groupBox1;
        private Label label1;
        private Button button1;
        private ComboBox cB_BaudRate;
        private ComboBox cB_CanInd;
        private Label label2;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Button button2;
        private Label lblHistoryEndTime;
        private Label lblHistoryStartTime;
        private DateTimePicker dtpHistoryEndTime;
        private DateTimePicker dtpHistoryStartTime;
        private Button btnDeleteHistory;
        private Button btnQueryHistory;
        private GroupBox groupBoxHistoryCanFrames;
        private GroupBox groupBoxHistoryStatusLog;
        private DataGridView dgvHistoryStatusLog;
        private DataGridViewTextBoxColumn colStatusLogTime;
        private DataGridViewTextBoxColumn colStatusLogText;
        private DataGridViewTextBoxColumn colStatusLogRemark;
        private Button btnExportStatusLogs;
        private DataGridView dgvHistoryCanFrames;
        private DataGridViewTextBoxColumn historyTimes;
        private DataGridViewTextBoxColumn canId;
        private DataGridViewTextBoxColumn historyData;
        private GroupBox groupBoxHistoryFilter;
        private Button btnExportCanFrames;
        private Button btnBrowseStatusLogDb;
        private Button btnBrowseCanFrameDb;
        private TextBox txtStatusLogDbPath;
        private TextBox txtCanFrameDbPath;
        private Label lblStatusLogDbPath;
        private Label lblCanFrameDbPath;
        private TextBox txtHistoryCanIdFilter;
        private Label lblHistoryCanIdFilter;
    }
}



