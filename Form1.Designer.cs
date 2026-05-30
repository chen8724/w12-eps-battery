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
            cB_Channel = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            tabPageHistory = new TabPage();
            panelHistoryPlaceholder = new Panel();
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
            statusStrip1.Location = new Point(0, 707);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1182, 26);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripSplitButton1
            // 
            toolStripSplitButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripSplitButton1.Image = (Image)resources.GetObject("toolStripSplitButton1.Image");
            toolStripSplitButton1.ImageTransparentColor = Color.Magenta;
            toolStripSplitButton1.Name = "toolStripSplitButton1";
            toolStripSplitButton1.Size = new Size(39, 24);
            toolStripSplitButton1.Text = "toolStripSplitButton1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(69, 20);
            toolStripStatusLabel1.Text = "连接状态";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageRealtime);
            tabControl1.Controls.Add(tabPageHistory);
            tabControl1.Controls.Add(tabPageDebug);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1182, 707);
            tabControl1.TabIndex = 1;
            // 
            // tabPageRealtime
            // 
            tabPageRealtime.Controls.Add(groupBoxLog);
            tabPageRealtime.Controls.Add(groupBoxAlarm);
            tabPageRealtime.Controls.Add(groupBoxTrend);
            tabPageRealtime.Controls.Add(dataGridView1);
            tabPageRealtime.Controls.Add(groupBox1);
            tabPageRealtime.Location = new Point(4, 29);
            tabPageRealtime.Name = "tabPageRealtime";
            tabPageRealtime.Padding = new Padding(3);
            tabPageRealtime.Size = new Size(1174, 674);
            tabPageRealtime.TabIndex = 0;
            tabPageRealtime.Text = "实时监控";
            tabPageRealtime.UseVisualStyleBackColor = true;
            // 
            // groupBoxLog
            // 
            groupBoxLog.Controls.Add(dataGridViewLog);
            groupBoxLog.Location = new Point(708, 353);
            groupBoxLog.Name = "groupBoxLog";
            groupBoxLog.Size = new Size(458, 315);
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
            dataGridViewLog.Location = new Point(3, 23);
            dataGridViewLog.Name = "dataGridViewLog";
            dataGridViewLog.ReadOnly = true;
            dataGridViewLog.RowHeadersVisible = false;
            dataGridViewLog.RowHeadersWidth = 51;
            dataGridViewLog.Size = new Size(452, 289);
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
            groupBoxAlarm.Location = new Point(376, 353);
            groupBoxAlarm.Name = "groupBoxAlarm";
            groupBoxAlarm.Size = new Size(326, 312);
            groupBoxAlarm.TabIndex = 4;
            groupBoxAlarm.TabStop = false;
            groupBoxAlarm.Text = "状态/告警显示";
            // 
            // lblHeatingState
            // 
            lblHeatingState.BackColor = Color.Gainsboro;
            lblHeatingState.BorderStyle = BorderStyle.FixedSingle;
            lblHeatingState.Location = new Point(211, 267);
            lblHeatingState.Name = "lblHeatingState";
            lblHeatingState.Size = new Size(103, 34);
            lblHeatingState.TabIndex = 2;
            lblHeatingState.Text = "加热关闭";
            lblHeatingState.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell7Alarm
            // 
            lblCell7Alarm.BackColor = Color.Gainsboro;
            lblCell7Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell7Alarm.Location = new Point(165, 212);
            lblCell7Alarm.Name = "lblCell7Alarm";
            lblCell7Alarm.Size = new Size(149, 22);
            lblCell7Alarm.TabIndex = 16;
            lblCell7Alarm.Text = "单压7告警";
            lblCell7Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell6Alarm
            // 
            lblCell6Alarm.BackColor = Color.Gainsboro;
            lblCell6Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell6Alarm.Location = new Point(165, 180);
            lblCell6Alarm.Name = "lblCell6Alarm";
            lblCell6Alarm.Size = new Size(149, 22);
            lblCell6Alarm.TabIndex = 15;
            lblCell6Alarm.Text = "单压6告警";
            lblCell6Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell5Alarm
            // 
            lblCell5Alarm.BackColor = Color.Gainsboro;
            lblCell5Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell5Alarm.Location = new Point(165, 148);
            lblCell5Alarm.Name = "lblCell5Alarm";
            lblCell5Alarm.Size = new Size(149, 22);
            lblCell5Alarm.TabIndex = 14;
            lblCell5Alarm.Text = "单压5告警";
            lblCell5Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell4Alarm
            // 
            lblCell4Alarm.BackColor = Color.Gainsboro;
            lblCell4Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell4Alarm.Location = new Point(165, 116);
            lblCell4Alarm.Name = "lblCell4Alarm";
            lblCell4Alarm.Size = new Size(149, 22);
            lblCell4Alarm.TabIndex = 13;
            lblCell4Alarm.Text = "单压4告警";
            lblCell4Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell3Alarm
            // 
            lblCell3Alarm.BackColor = Color.Gainsboro;
            lblCell3Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell3Alarm.Location = new Point(165, 84);
            lblCell3Alarm.Name = "lblCell3Alarm";
            lblCell3Alarm.Size = new Size(149, 22);
            lblCell3Alarm.TabIndex = 12;
            lblCell3Alarm.Text = "单压3告警";
            lblCell3Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell2Alarm
            // 
            lblCell2Alarm.BackColor = Color.Gainsboro;
            lblCell2Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell2Alarm.Location = new Point(165, 52);
            lblCell2Alarm.Name = "lblCell2Alarm";
            lblCell2Alarm.Size = new Size(149, 22);
            lblCell2Alarm.TabIndex = 11;
            lblCell2Alarm.Text = "单压2告警";
            lblCell2Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCell1Alarm
            // 
            lblCell1Alarm.BackColor = Color.Gainsboro;
            lblCell1Alarm.BorderStyle = BorderStyle.FixedSingle;
            lblCell1Alarm.Location = new Point(165, 20);
            lblCell1Alarm.Name = "lblCell1Alarm";
            lblCell1Alarm.Size = new Size(149, 22);
            lblCell1Alarm.TabIndex = 10;
            lblCell1Alarm.Text = "单压1告警";
            lblCell1Alarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblVoltageDiffAlarm
            // 
            lblVoltageDiffAlarm.BackColor = Color.Gainsboro;
            lblVoltageDiffAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblVoltageDiffAlarm.Location = new Point(16, 213);
            lblVoltageDiffAlarm.Name = "lblVoltageDiffAlarm";
            lblVoltageDiffAlarm.Size = new Size(122, 22);
            lblVoltageDiffAlarm.TabIndex = 7;
            lblVoltageDiffAlarm.Text = "压差告警";
            lblVoltageDiffAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblChargeLimitState
            // 
            lblChargeLimitState.BackColor = Color.Gainsboro;
            lblChargeLimitState.BorderStyle = BorderStyle.FixedSingle;
            lblChargeLimitState.Location = new Point(98, 267);
            lblChargeLimitState.Name = "lblChargeLimitState";
            lblChargeLimitState.Size = new Size(107, 34);
            lblChargeLimitState.TabIndex = 1;
            lblChargeLimitState.Text = "限流回路异常";
            lblChargeLimitState.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTempDiffAlarm
            // 
            lblTempDiffAlarm.BackColor = Color.Gainsboro;
            lblTempDiffAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblTempDiffAlarm.Location = new Point(16, 181);
            lblTempDiffAlarm.Name = "lblTempDiffAlarm";
            lblTempDiffAlarm.Size = new Size(122, 22);
            lblTempDiffAlarm.TabIndex = 6;
            lblTempDiffAlarm.Text = "温差告警";
            lblTempDiffAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblChargeMainState
            // 
            lblChargeMainState.BackColor = Color.Gainsboro;
            lblChargeMainState.BorderStyle = BorderStyle.FixedSingle;
            lblChargeMainState.Location = new Point(6, 267);
            lblChargeMainState.Name = "lblChargeMainState";
            lblChargeMainState.Size = new Size(86, 34);
            lblChargeMainState.TabIndex = 0;
            lblChargeMainState.Text = "主回路异常";
            lblChargeMainState.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLowTempAlarm
            // 
            lblLowTempAlarm.BackColor = Color.Gainsboro;
            lblLowTempAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblLowTempAlarm.Location = new Point(17, 150);
            lblLowTempAlarm.Name = "lblLowTempAlarm";
            lblLowTempAlarm.Size = new Size(121, 22);
            lblLowTempAlarm.TabIndex = 5;
            lblLowTempAlarm.Text = "低温告警";
            lblLowTempAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHighTempAlarm
            // 
            lblHighTempAlarm.BackColor = Color.Gainsboro;
            lblHighTempAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblHighTempAlarm.Location = new Point(17, 117);
            lblHighTempAlarm.Name = "lblHighTempAlarm";
            lblHighTempAlarm.Size = new Size(122, 22);
            lblHighTempAlarm.TabIndex = 4;
            lblHighTempAlarm.Text = "高温告警";
            lblHighTempAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDischargeOverCurrentAlarm
            // 
            lblDischargeOverCurrentAlarm.BackColor = Color.Gainsboro;
            lblDischargeOverCurrentAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblDischargeOverCurrentAlarm.Location = new Point(17, 82);
            lblDischargeOverCurrentAlarm.Name = "lblDischargeOverCurrentAlarm";
            lblDischargeOverCurrentAlarm.Size = new Size(122, 22);
            lblDischargeOverCurrentAlarm.TabIndex = 3;
            lblDischargeOverCurrentAlarm.Text = "放电过流告警";
            lblDischargeOverCurrentAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblChargeOverCurrentAlarm
            // 
            lblChargeOverCurrentAlarm.BackColor = Color.Gainsboro;
            lblChargeOverCurrentAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblChargeOverCurrentAlarm.Location = new Point(18, 52);
            lblChargeOverCurrentAlarm.Name = "lblChargeOverCurrentAlarm";
            lblChargeOverCurrentAlarm.Size = new Size(122, 22);
            lblChargeOverCurrentAlarm.TabIndex = 2;
            lblChargeOverCurrentAlarm.Text = "充电过流告警";
            lblChargeOverCurrentAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPackOverVoltageAlarm
            // 
            lblPackOverVoltageAlarm.BackColor = Color.Gainsboro;
            lblPackOverVoltageAlarm.BorderStyle = BorderStyle.FixedSingle;
            lblPackOverVoltageAlarm.Location = new Point(18, 20);
            lblPackOverVoltageAlarm.Name = "lblPackOverVoltageAlarm";
            lblPackOverVoltageAlarm.Size = new Size(122, 22);
            lblPackOverVoltageAlarm.TabIndex = 0;
            lblPackOverVoltageAlarm.Text = "电池组正常";
            lblPackOverVoltageAlarm.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // groupBoxTrend
            // 
            groupBoxTrend.Controls.Add(panelTrendPlaceholder);
            groupBoxTrend.Location = new Point(376, 28);
            groupBoxTrend.Name = "groupBoxTrend";
            groupBoxTrend.Size = new Size(787, 319);
            groupBoxTrend.TabIndex = 5;
            groupBoxTrend.TabStop = false;
            groupBoxTrend.Text = "电压/电流曲线";
            // 
            // panelTrendPlaceholder
            // 
            panelTrendPlaceholder.BorderStyle = BorderStyle.FixedSingle;
            panelTrendPlaceholder.Dock = DockStyle.Fill;
            panelTrendPlaceholder.Location = new Point(3, 23);
            panelTrendPlaceholder.Name = "panelTrendPlaceholder";
            panelTrendPlaceholder.Size = new Size(781, 293);
            panelTrendPlaceholder.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dataGridView1.Location = new Point(23, 170);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(328, 484);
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
            groupBox1.Controls.Add(cB_Channel);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(23, 28);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(328, 136);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "通讯连接";
            // 
            // button2
            // 
            button2.Location = new Point(209, 79);
            button2.Name = "button2";
            button2.Size = new Size(96, 39);
            button2.TabIndex = 5;
            button2.Text = "随机数据";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(209, 30);
            button1.Name = "button1";
            button1.Size = new Size(96, 39);
            button1.TabIndex = 4;
            button1.Text = "连接can";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // cB_BaudRate
            // 
            cB_BaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cB_BaudRate.FormattingEnabled = true;
            cB_BaudRate.Location = new Point(114, 85);
            cB_BaudRate.Name = "cB_BaudRate";
            cB_BaudRate.Size = new Size(79, 28);
            cB_BaudRate.TabIndex = 3;
            // 
            // cB_Channel
            // 
            cB_Channel.DropDownStyle = ComboBoxStyle.DropDownList;
            cB_Channel.FormattingEnabled = true;
            cB_Channel.Location = new Point(114, 36);
            cB_Channel.Name = "cB_Channel";
            cB_Channel.Size = new Size(79, 28);
            cB_Channel.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 88);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 1;
            label2.Text = "波特率";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 39);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 0;
            label1.Text = "can通道";
            // 
            // tabPageHistory
            // 
            tabPageHistory.Controls.Add(panelHistoryPlaceholder);
            tabPageHistory.Location = new Point(4, 29);
            tabPageHistory.Name = "tabPageHistory";
            tabPageHistory.Padding = new Padding(3);
            tabPageHistory.Size = new Size(1174, 674);
            tabPageHistory.TabIndex = 1;
            tabPageHistory.Text = "历史查询";
            tabPageHistory.UseVisualStyleBackColor = true;
            // 
            // panelHistoryPlaceholder
            // 
            panelHistoryPlaceholder.BorderStyle = BorderStyle.FixedSingle;
            panelHistoryPlaceholder.Dock = DockStyle.Fill;
            panelHistoryPlaceholder.Location = new Point(3, 3);
            panelHistoryPlaceholder.Name = "panelHistoryPlaceholder";
            panelHistoryPlaceholder.Size = new Size(1168, 668);
            panelHistoryPlaceholder.TabIndex = 0;
            // 
            // tabPageDebug
            // 
            tabPageDebug.Controls.Add(panelDebugPlaceholder);
            tabPageDebug.Location = new Point(4, 29);
            tabPageDebug.Name = "tabPageDebug";
            tabPageDebug.Padding = new Padding(3);
            tabPageDebug.Size = new Size(1174, 674);
            tabPageDebug.TabIndex = 2;
            tabPageDebug.Text = "调试/配置";
            tabPageDebug.UseVisualStyleBackColor = true;
            // 
            // panelDebugPlaceholder
            // 
            panelDebugPlaceholder.BorderStyle = BorderStyle.FixedSingle;
            panelDebugPlaceholder.Dock = DockStyle.Fill;
            panelDebugPlaceholder.Location = new Point(3, 3);
            panelDebugPlaceholder.Name = "panelDebugPlaceholder";
            panelDebugPlaceholder.Size = new Size(1168, 668);
            panelDebugPlaceholder.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 733);
            Controls.Add(tabControl1);
            Controls.Add(statusStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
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
        private Panel panelHistoryPlaceholder;
        private Panel panelDebugPlaceholder;
        private GroupBox groupBox1;
        private Label label1;
        private Button button1;
        private ComboBox cB_BaudRate;
        private ComboBox cB_Channel;
        private Label label2;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Button button2;
    }
}



