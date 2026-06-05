using System.Globalization;
using System.Text;

namespace W12_EPS_Battery
{
    public partial class Form1
    {
        private const int HistoryFrameDisplayLimit = 1000;
        private const int StatusLogDisplayLimit = 500;

        private const string MsgQueryFailedTitle = "\u67e5\u8be2\u5931\u8d25";
        private const string MsgDeleteFailedTitle = "\u5220\u9664\u5931\u8d25";
        private const string MsgDeleteDoneTitle = "\u5220\u9664\u5b8c\u6210";
        private const string MsgExportFailedTitle = "\u5bfc\u51fa\u5931\u8d25";
        private const string MsgPathErrorTitle = "\u8def\u5f84\u9519\u8bef";
        private const string MsgTimeRangeErrorTitle = "\u65f6\u95f4\u8303\u56f4\u9519\u8bef";
        private const string MsgConfirmDeleteTitle = "\u786e\u8ba4\u5220\u9664";

        private void InitializeHistoryPage()
        {
            if (IsInDesignMode)
            {
                return;
            }

            txtCanFrameDbPath.Text = CanFrameRepository.GetDefaultDatabasePath();
            txtStatusLogDbPath.Text = StatusLogRepository.GetDefaultDatabasePath();
            txtHistoryCanIdFilter.Text = string.Empty;

            DateTime now = DateTime.Now;
            dtpHistoryStartTime.Value = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
            dtpHistoryEndTime.Value = now;

            dgvHistoryCanFrames.Rows.Clear();
            dgvHistoryStatusLog.Rows.Clear();
        }

        private void btnQueryHistory_Click(object sender, EventArgs e)
        {
            if (!TryValidateHistoryInputs(out DateTime startTime, out DateTime endTime, out string canFrameDbPath, out string statusLogDbPath, out string canIdFilter))
            {
                return;
            }

            try
            {
                using CanFrameRepository canFrameRepository = new CanFrameRepository(canFrameDbPath);
                using StatusLogRepository statusLogRepository = new StatusLogRepository(statusLogDbPath);

                IReadOnlyList<CanFrameHistoryRecord> frameRecords = canFrameRepository.GetFrames(startTime, endTime, canIdFilter, HistoryFrameDisplayLimit);
                IReadOnlyList<StatusLogEntry> logEntries = statusLogRepository.GetLogs(startTime, endTime, StatusLogDisplayLimit);

                int frameCount = canFrameRepository.CountFrames(startTime, endTime, canIdFilter);
                int logCount = statusLogRepository.CountLogs(startTime, endTime);

                FillHistoryCanFramesGrid(frameRecords);
                FillHistoryStatusLogGrid(logEntries);

                string frameMessage = frameCount > HistoryFrameDisplayLimit
                    ? $"\u5386\u53f2\u5e27 {frameCount} \u6761\uff0c\u4ec5\u663e\u793a\u6700\u8fd1 {HistoryFrameDisplayLimit} \u6761"
                    : $"\u5386\u53f2\u5e27 {frameCount} \u6761";
                string logMessage = logCount > StatusLogDisplayLimit
                    ? $"\u72b6\u6001\u65e5\u5fd7 {logCount} \u6761\uff0c\u4ec5\u663e\u793a\u6700\u8fd1 {StatusLogDisplayLimit} \u6761"
                    : $"\u72b6\u6001\u65e5\u5fd7 {logCount} \u6761";

                UpdateConnectionStatus($"\u5386\u53f2\u67e5\u8be2\u5b8c\u6210 {frameMessage} / {logMessage}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"\u5386\u53f2\u67e5\u8be2\u5931\u8d25\uff1a{ex.Message}", MsgQueryFailedTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteHistory_Click(object sender, EventArgs e)
        {
            if (!TryValidateHistoryInputs(out DateTime startTime, out DateTime endTime, out string canFrameDbPath, out string statusLogDbPath, out _))
            {
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "\u5c06\u5220\u9664\u5f53\u524d\u65f6\u95f4\u8303\u56f4\u5185\u7684\u5386\u53f2\u5e27\u548c\u72b6\u6001\u65e5\u5fd7\uff0c\u662f\u5426\u7ee7\u7eed\uff1f",
                MsgConfirmDeleteTitle,
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.OK)
            {
                return;
            }

            try
            {
                int deletedFrames;
                int deletedLogs;

                using (CanFrameRepository canFrameRepository = new CanFrameRepository(canFrameDbPath))
                {
                    deletedFrames = canFrameRepository.DeleteFrames(startTime, endTime);
                }

                using (StatusLogRepository statusLogRepository = new StatusLogRepository(statusLogDbPath))
                {
                    deletedLogs = statusLogRepository.DeleteLogs(startTime, endTime);
                }

                dgvHistoryCanFrames.Rows.Clear();
                dgvHistoryStatusLog.Rows.Clear();

                UpdateConnectionStatus($"\u5386\u53f2\u5220\u9664\u5b8c\u6210 \u5386\u53f2\u5e27 {deletedFrames} \u6761 / \u72b6\u6001\u65e5\u5fd7 {deletedLogs} \u6761");
                MessageBox.Show(
                    $"\u5220\u9664\u5b8c\u6210\u3002\r\n\u5386\u53f2\u5e27\uff1a{deletedFrames} \u6761\r\n\u72b6\u6001\u65e5\u5fd7\uff1a{deletedLogs} \u6761",
                    MsgDeleteDoneTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"\u5220\u9664\u5386\u53f2\u6570\u636e\u5931\u8d25\uff1a{ex.Message}", MsgDeleteFailedTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportCanFrames_Click(object sender, EventArgs e)
        {
            if (!TryValidateHistoryInputs(out DateTime startTime, out DateTime endTime, out string canFrameDbPath, out _, out string canIdFilter))
            {
                return;
            }

            string? exportPath = SelectCsvPath("\u5bfc\u51fa\u5386\u53f2\u5e27", "history_can_frames");
            if (string.IsNullOrWhiteSpace(exportPath))
            {
                return;
            }

            try
            {
                using CanFrameRepository repository = new CanFrameRepository(canFrameDbPath);
                IReadOnlyList<CanFrameHistoryRecord> records = repository.GetFramesForExport(startTime, endTime, canIdFilter);

                StringBuilder builder = new StringBuilder();
                builder.AppendLine("Id,Timestamp,CanId,Data,Direction,FrameFormat,Channel,DataLength,IsRemoteFrame");
                foreach (CanFrameHistoryRecord record in records)
                {
                    builder.AppendLine(string.Join(",",
                        record.Id.ToString(CultureInfo.InvariantCulture),
                        CsvEscape(record.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)),
                        CsvEscape(record.CanId),
                        CsvEscape(record.Data),
                        CsvEscape(record.Direction),
                        CsvEscape(record.FrameFormat),
                        record.Channel.ToString(CultureInfo.InvariantCulture),
                        record.DataLength.ToString(CultureInfo.InvariantCulture),
                        record.IsRemoteFrame ? "1" : "0"));
                }

                File.WriteAllText(exportPath, builder.ToString(), Encoding.UTF8);
                UpdateConnectionStatus($"\u5386\u53f2\u5e27\u5bfc\u51fa\u5b8c\u6210 {records.Count} \u6761");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"\u5bfc\u51fa\u5386\u53f2\u5e27\u5931\u8d25\uff1a{ex.Message}", MsgExportFailedTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportStatusLogs_Click(object sender, EventArgs e)
        {
            if (!TryValidateHistoryInputs(out DateTime startTime, out DateTime endTime, out _, out string statusLogDbPath, out _))
            {
                return;
            }

            string? exportPath = SelectCsvPath("\u5bfc\u51fa\u72b6\u6001\u65e5\u5fd7", "history_status_logs");
            if (string.IsNullOrWhiteSpace(exportPath))
            {
                return;
            }

            try
            {
                using StatusLogRepository repository = new StatusLogRepository(statusLogDbPath);
                IReadOnlyList<StatusLogEntry> entries = repository.GetLogsForExport(startTime, endTime);

                StringBuilder builder = new StringBuilder();
                builder.AppendLine("Timestamp,LogKey,LogText,Remark");
                foreach (StatusLogEntry entry in entries)
                {
                    builder.AppendLine(string.Join(",",
                        CsvEscape(entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)),
                        CsvEscape(entry.Key),
                        CsvEscape(entry.Text),
                        CsvEscape(entry.Remark)));
                }

                File.WriteAllText(exportPath, builder.ToString(), Encoding.UTF8);
                UpdateConnectionStatus($"\u72b6\u6001\u65e5\u5fd7\u5bfc\u51fa\u5b8c\u6210 {entries.Count} \u6761");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"\u5bfc\u51fa\u72b6\u6001\u65e5\u5fd7\u5931\u8d25\uff1a{ex.Message}", MsgExportFailedTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowseCanFrameDb_Click(object sender, EventArgs e)
        {
            BrowseDatabasePath(txtCanFrameDbPath, "\u9009\u62e9\u5386\u53f2\u5e27\u6570\u636e\u5e93");
        }

        private void btnBrowseStatusLogDb_Click(object sender, EventArgs e)
        {
            BrowseDatabasePath(txtStatusLogDbPath, "\u9009\u62e9\u72b6\u6001\u65e5\u5fd7\u6570\u636e\u5e93");
        }

        private void FillHistoryCanFramesGrid(IReadOnlyList<CanFrameHistoryRecord> records)
        {
            dgvHistoryCanFrames.Rows.Clear();

            foreach (CanFrameHistoryRecord record in records)
            {
                dgvHistoryCanFrames.Rows.Add(
                    record.Timestamp.ToString("MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                    record.CanId,
                    record.Data);
            }
        }

        private void FillHistoryStatusLogGrid(IReadOnlyList<StatusLogEntry> entries)
        {
            dgvHistoryStatusLog.Rows.Clear();

            foreach (StatusLogEntry entry in entries)
            {
                dgvHistoryStatusLog.Rows.Add(
                    entry.Timestamp.ToString("MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                    entry.Text,
                    entry.Remark);
            }
        }

        private bool TryValidateHistoryInputs(out DateTime startTime, out DateTime endTime, out string canFrameDbPath, out string statusLogDbPath, out string canIdFilter)
        {
            startTime = dtpHistoryStartTime.Value;
            endTime = dtpHistoryEndTime.Value;
            canFrameDbPath = txtCanFrameDbPath.Text.Trim();
            statusLogDbPath = txtStatusLogDbPath.Text.Trim();
            canIdFilter = NormalizeCanIdFilter(txtHistoryCanIdFilter.Text);

            if (startTime > endTime)
            {
                MessageBox.Show("\u8d77\u59cb\u65f6\u95f4\u4e0d\u80fd\u5927\u4e8e\u7ed3\u675f\u65f6\u95f4\u3002", MsgTimeRangeErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!TryValidateDatabasePath(canFrameDbPath, "\u5386\u53f2\u5e27\u6570\u636e\u5e93"))
            {
                return false;
            }

            if (!TryValidateDatabasePath(statusLogDbPath, "\u72b6\u6001\u65e5\u5fd7\u6570\u636e\u5e93"))
            {
                return false;
            }

            return true;
        }

        private static string NormalizeCanIdFilter(string? rawValue)
        {
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                return string.Empty;
            }

            string normalized = rawValue.Trim();
            if (normalized.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                normalized = normalized[2..];
            }

            if (!uint.TryParse(normalized, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint canId))
            {
                return rawValue.Trim();
            }

            return $"0x{canId:X8}";
        }

        private static bool TryValidateDatabasePath(string path, string title)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                MessageBox.Show($"{title}\u8def\u5f84\u4e0d\u80fd\u4e3a\u7a7a\u3002", MsgPathErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!File.Exists(path))
            {
                MessageBox.Show($"{title}\u6587\u4ef6\u4e0d\u5b58\u5728\uff1a\r\n{path}", MsgPathErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.Equals(Path.GetExtension(path), ".db", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"{title}\u5fc5\u987b\u662f .db \u6587\u4ef6\u3002", MsgPathErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private static string? SelectCsvPath(string title, string filePrefix)
        {
            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = title;
            dialog.Filter = "CSV \u6587\u4ef6 (*.csv)|*.csv";
            dialog.FileName = $"{filePrefix}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        private static void BrowseDatabasePath(TextBox targetTextBox, string title)
        {
            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = title;
            dialog.Filter = "SQLite \u6570\u636e\u5e93 (*.db)|*.db|\u6240\u6709\u6587\u4ef6 (*.*)|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                targetTextBox.Text = dialog.FileName;
            }
        }

        private static string CsvEscape(string value)
        {
            string normalized = value.Replace("\"", "\"\"");
            return $"\"{normalized}\"";
        }
    }
}
