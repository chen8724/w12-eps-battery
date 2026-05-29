namespace W12_7S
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
            groupBox1 = new GroupBox();
            button1 = new Button();
            cB_BaudRate = new ComboBox();
            cB_Channel = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            tabPageHistory = new TabPage();
            panelHistoryPlaceholder = new Panel();
            tabPageDebug = new TabPage();
            panelDebugPlaceholder = new Panel();
            statusStrip1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPageRealtime.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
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
            statusStrip1.Location = new Point(0, 527);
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
            tabControl1.Size = new Size(1182, 527);
            tabControl1.TabIndex = 1;
            // 
            // tabPageRealtime
            // 
            tabPageRealtime.Controls.Add(dataGridView1);
            tabPageRealtime.Controls.Add(groupBox1);
            tabPageRealtime.Location = new Point(4, 29);
            tabPageRealtime.Name = "tabPageRealtime";
            tabPageRealtime.Padding = new Padding(3);
            tabPageRealtime.Size = new Size(1174, 494);
            tabPageRealtime.TabIndex = 0;
            tabPageRealtime.Text = "实时监控";
            tabPageRealtime.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(cB_BaudRate);
            groupBox1.Controls.Add(cB_Channel);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(23, 28);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(365, 161);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "通讯连接";
            // 
            // button1
            // 
            button1.Location = new Point(246, 37);
            button1.Name = "button1";
            button1.Size = new Size(96, 76);
            button1.TabIndex = 4;
            button1.Text = "连接can";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // cB_BaudRate
            // 
            cB_BaudRate.FormattingEnabled = true;
            cB_BaudRate.Location = new Point(114, 85);
            cB_BaudRate.Name = "cB_BaudRate";
            cB_BaudRate.Size = new Size(102, 28);
            cB_BaudRate.TabIndex = 3;
            cB_BaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // cB_Channel
            // 
            cB_Channel.FormattingEnabled = true;
            cB_Channel.Location = new Point(114, 36);
            cB_Channel.Name = "cB_Channel";
            cB_Channel.Size = new Size(102, 28);
            cB_Channel.TabIndex = 2;
            cB_Channel.DropDownStyle = ComboBoxStyle.DropDownList;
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
            label1.Size = new Size(72, 20);
            label1.TabIndex = 0;
            label1.Text = "can通道";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;\r\n            dataGridView1.AllowUserToDeleteRows = false;\r\n            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;\r\n            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dataGridView1.Location = new Point(425, 28);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.ReadOnly = true;\r\n            dataGridView1.RowHeadersVisible = false;\r\n            dataGridView1.Size = new Size(713, 431);
            dataGridView1.TabIndex = 2;
            // 
            // Column1
            // 
            Column1.HeaderText = "名称";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "数值";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "单位/备注";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // tabPageHistory
            // 
            tabPageHistory.Controls.Add(panelHistoryPlaceholder);
            tabPageHistory.Location = new Point(4, 29);
            tabPageHistory.Name = "tabPageHistory";
            tabPageHistory.Padding = new Padding(3);
            tabPageHistory.Size = new Size(1174, 494);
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
            panelHistoryPlaceholder.Size = new Size(1168, 488);
            panelHistoryPlaceholder.TabIndex = 0;
            // 
            // tabPageDebug
            // 
            tabPageDebug.Controls.Add(panelDebugPlaceholder);
            tabPageDebug.Location = new Point(4, 29);
            tabPageDebug.Name = "tabPageDebug";
            tabPageDebug.Padding = new Padding(3);
            tabPageDebug.Size = new Size(1174, 494);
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
            panelDebugPlaceholder.Size = new Size(1168, 488);
            panelDebugPlaceholder.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 553);
            Controls.Add(tabControl1);
            Controls.Add(statusStrip1);
            Name = "Form1";
            Text = "W12_7S上位机";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPageRealtime.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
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
    }
}

