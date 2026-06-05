namespace W12_EPS_Battery
{
    public partial class MainForm
    {
        private static readonly Color AppBackgroundColor = ColorTranslator.FromHtml("#EEF1F4");
        private static readonly Color NavigationBackgroundColor = ColorTranslator.FromHtml("#D9E0E7");
        private static readonly Color GroupSurfaceColor = ColorTranslator.FromHtml("#F8F9FB");
        private static readonly Color GroupTitleBackgroundColor = ColorTranslator.FromHtml("#EEF2F6");
        private static readonly Color ContentBackgroundColor = ColorTranslator.FromHtml("#FFFFFF");
        private static readonly Color TableHeaderBackgroundColor = ColorTranslator.FromHtml("#DFE5EB");
        private static readonly Color TableAlternateRowColor = ColorTranslator.FromHtml("#F7F9FB");
        private static readonly Color GridLineColor = ColorTranslator.FromHtml("#C6CED6");
        private static readonly Color BorderColor = ColorTranslator.FromHtml("#AEB8C2");
        private static readonly Color PrimaryTextColor = ColorTranslator.FromHtml("#1F2933");
        private static readonly Color SecondaryTextColor = ColorTranslator.FromHtml("#667085");
        private static readonly Color ButtonPrimaryColor = ColorTranslator.FromHtml("#D9E0E7");
        private static readonly Color ButtonSecondaryColor = ColorTranslator.FromHtml("#F8F9FB");
        private static readonly Color ButtonHoverColor = ColorTranslator.FromHtml("#E7EDF3");
        private static readonly Color IndicatorIdleColor = Color.Gainsboro;
        private static readonly Color IndicatorNormalColor = Color.LightGreen;
        private static readonly Color IndicatorAlertColor = Color.LightCoral;

        private readonly Dictionary<GroupBox, string> _groupBoxTitles = new Dictionary<GroupBox, string>();

        private void ApplyIndustrialTheme()
        {
            BackColor = AppBackgroundColor;
            ForeColor = PrimaryTextColor;

            statusStrip1.BackColor = NavigationBackgroundColor;
            statusStrip1.ForeColor = PrimaryTextColor;
            toolStripStatusLabel1.ForeColor = PrimaryTextColor;

            tabControl1.BackColor = NavigationBackgroundColor;
            tabControl1.ForeColor = PrimaryTextColor;

            ApplyTabPageTheme(tabPageRealtime);
            ApplyTabPageTheme(tabPageHistory);
            ApplyTabPageTheme(tabPageDebug);

          //  ApplyPanelTheme(panelHistoryMain);
            ApplyPanelTheme(panelDebugPlaceholder);
            ApplyPanelTheme(panelTrendPlaceholder);

            
            ApplyGroupBoxTheme(groupBoxTrend);
           
            ApplyGroupBoxTheme(groupBoxLog);
            ApplyGroupBoxTheme(groupBoxHistoryFilter);
            //ApplyGroupBoxTheme(groupBoxHistoryCanFrames);
           // ApplyGroupBoxTheme(groupBoxHistoryStatusLog);

            ApplyButtonTheme(btnConnect, true);
            ApplyButtonTheme(btnRandomData);
            ApplyButtonTheme(btnQueryHistory, true);
            ApplyButtonTheme(btnDeleteHistory);
            ApplyButtonTheme(btnExportCanFrames);
            ApplyButtonTheme(btnExportStatusLogs);
            ApplyButtonTheme(btnBrowseCanFrameDb);
            ApplyButtonTheme(btnBrowseStatusLogDb);
            ApplyButtonTheme(btnSelectDataFolder, true);
            ApplyButtonTheme(btnResetDefaultPath);

            ApplyTextBoxTheme(txtCanFrameDbPath);
            ApplyTextBoxTheme(txtStatusLogDbPath);
            ApplyTextBoxTheme(txtHistoryCanIdFilter);
            ApplyTextBoxTheme(txtDataStorePath);

            ApplyComboBoxTheme(cB_BaudRate);
            ApplyComboBoxTheme(cB_CanInd);

            ApplyDateTimePickerTheme(dtpHistoryStartTime);
            ApplyDateTimePickerTheme(dtpHistoryEndTime);

            ApplyDataGridViewTheme(dataGridViewBMS);
            ApplyDataGridViewTheme(dataGridViewLog);
            ApplyDataGridViewTheme(dgvHistoryCanFrames);
            ApplyDataGridViewTheme(dgvHistoryStatusLog);

            ApplyIndicatorLabelTheme(lblChargeMainState);
            ApplyIndicatorLabelTheme(lblChargeLimitState);
            ApplyIndicatorLabelTheme(lblHeatingState);
            ApplyIndicatorLabelTheme(lblPackOverVoltageAlarm);
            ApplyIndicatorLabelTheme(lblChargeOverCurrentAlarm);
            ApplyIndicatorLabelTheme(lblDischargeOverCurrentAlarm);
            ApplyIndicatorLabelTheme(lblHighTempAlarm);
            ApplyIndicatorLabelTheme(lblLowTempAlarm);
            ApplyIndicatorLabelTheme(lblTempDiffAlarm);
            ApplyIndicatorLabelTheme(lblVoltageDiffAlarm);
            ApplyIndicatorLabelTheme(lblCell1Alarm);
            ApplyIndicatorLabelTheme(lblCell2Alarm);
            ApplyIndicatorLabelTheme(lblCell3Alarm);
            ApplyIndicatorLabelTheme(lblCell4Alarm);
            ApplyIndicatorLabelTheme(lblCell5Alarm);
            ApplyIndicatorLabelTheme(lblCell6Alarm);
            ApplyIndicatorLabelTheme(lblCell7Alarm);

            ApplyCaptionLabelTheme(lblCanIndex);
            ApplyCaptionLabelTheme(lblBaudRate);
            ApplyCaptionLabelTheme(lblHistoryStartTime);
            ApplyCaptionLabelTheme(lblHistoryEndTime);
            ApplyCaptionLabelTheme(lblCanFrameDbPath);
            ApplyCaptionLabelTheme(lblStatusLogDbPath);
            ApplyCaptionLabelTheme(lblHistoryCanIdFilter);
            ApplyCaptionLabelTheme(lblDataStorePath);
            ApplyCaptionLabelTheme(label);

            label10.BackColor = GroupSurfaceColor;
            label10.ForeColor = SecondaryTextColor;


            dataGridViewBMS.Columns[0].DefaultCellStyle.ForeColor = SecondaryTextColor;
            dataGridViewBMS.Columns[2].DefaultCellStyle.ForeColor = SecondaryTextColor;
        }

        private static void ApplyTabPageTheme(TabPage page)
        {
            page.UseVisualStyleBackColor = false;
            page.BackColor = AppBackgroundColor;
            page.ForeColor = PrimaryTextColor;
        }

        private static void ApplyPanelTheme(Panel panel)
        {
            panel.BackColor = AppBackgroundColor;
            panel.ForeColor = PrimaryTextColor;
        }

        private void ApplyGroupBoxTheme(GroupBox? groupBox)
        {
            if (groupBox is null)
            {
                return;
            }

            if (!_groupBoxTitles.ContainsKey(groupBox))
            {
                _groupBoxTitles[groupBox] = groupBox.Text;
                groupBox.Text = string.Empty;
                groupBox.Paint += GroupBoxTheme_Paint;
            }

            groupBox.BackColor = GroupSurfaceColor;
            groupBox.ForeColor = PrimaryTextColor;
        }

        private static void ApplyButtonTheme(Button button, bool primary = false)
        {
            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = BorderColor;
            button.FlatAppearance.MouseOverBackColor = ButtonHoverColor;
            button.FlatAppearance.MouseDownBackColor = NavigationBackgroundColor;
            button.BackColor = primary ? ButtonPrimaryColor : ButtonSecondaryColor;
            button.ForeColor = PrimaryTextColor;
        }

        private static void ApplyTextBoxTheme(TextBox textBox)
        {
            textBox.BackColor = ContentBackgroundColor;
            textBox.ForeColor = PrimaryTextColor;
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }

        private static void ApplyComboBoxTheme(ComboBox comboBox)
        {
            comboBox.BackColor = ContentBackgroundColor;
            comboBox.ForeColor = PrimaryTextColor;
            comboBox.FlatStyle = FlatStyle.Flat;
        }

        private static void ApplyDateTimePickerTheme(DateTimePicker picker)
        {
            picker.CalendarMonthBackground = ContentBackgroundColor;
            picker.CalendarTitleBackColor = NavigationBackgroundColor;
            picker.CalendarTitleForeColor = PrimaryTextColor;
            picker.CalendarForeColor = PrimaryTextColor;
            picker.CalendarTrailingForeColor = SecondaryTextColor;
        }

        private static void ApplyDataGridViewTheme(DataGridView grid)
        {
            grid.BackgroundColor = ContentBackgroundColor;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = GridLineColor;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersDefaultCellStyle.BackColor = TableHeaderBackgroundColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = PrimaryTextColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = TableHeaderBackgroundColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = PrimaryTextColor;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font(grid.Font, FontStyle.Bold);

            grid.DefaultCellStyle.BackColor = ContentBackgroundColor;
            grid.DefaultCellStyle.ForeColor = PrimaryTextColor;
            grid.DefaultCellStyle.SelectionBackColor = NavigationBackgroundColor;
            grid.DefaultCellStyle.SelectionForeColor = PrimaryTextColor;
            grid.DefaultCellStyle.Padding = new Padding(2, 1, 2, 1);

            grid.AlternatingRowsDefaultCellStyle.BackColor = TableAlternateRowColor;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = PrimaryTextColor;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = NavigationBackgroundColor;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = PrimaryTextColor;
        }

        private static void ApplyIndicatorLabelTheme(Label label)
        {
            label.BackColor = IndicatorIdleColor;
            label.ForeColor = PrimaryTextColor;
            label.BorderStyle = BorderStyle.FixedSingle;
        }

        private static void ApplyCaptionLabelTheme(Label label)
        {
            label.ForeColor = PrimaryTextColor;
            label.BackColor = Color.Transparent;
        }

        private void GroupBoxTheme_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not GroupBox groupBox || !_groupBoxTitles.TryGetValue(groupBox, out string? title))
            {
                return;
            }

            Rectangle bounds = groupBox.ClientRectangle;
            Rectangle titleBounds = new Rectangle(1, 1, bounds.Width - 2, 42);
            Rectangle borderBounds = new Rectangle(0, 0, bounds.Width - 1, bounds.Height - 1);

            e.Graphics.Clear(GroupSurfaceColor);

            using SolidBrush bodyBrush = new SolidBrush(GroupSurfaceColor);
            using SolidBrush titleBrush = new SolidBrush(GroupTitleBackgroundColor);
            using Pen borderPen = new Pen(BorderColor);

            e.Graphics.FillRectangle(bodyBrush, bounds);
            e.Graphics.FillRectangle(titleBrush, titleBounds);
            e.Graphics.DrawRectangle(borderPen, borderBounds);
            e.Graphics.DrawLine(borderPen, titleBounds.Left, titleBounds.Bottom, titleBounds.Right, titleBounds.Bottom);

            TextRenderer.DrawText(
                e.Graphics,
                title,
                groupBox.Font,
                new Rectangle(12, 8, bounds.Width - 24, 28),
                PrimaryTextColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void ResetConnectButtonAppearance()
        {
            btnConnect.BackColor = ButtonPrimaryColor;
            btnConnect.ForeColor = PrimaryTextColor;
        }
    }
}
