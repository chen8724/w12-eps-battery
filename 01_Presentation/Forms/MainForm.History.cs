using System.Globalization;
using System.Text;

namespace W12_EPS_Battery
{
    public partial class MainForm
    {
        private const int HistoryFrameDisplayLimit = 1000;
        private const int StatusLogDisplayLimit = 500;

        private const string MsgQueryFailedTitle = "查询失败";
        private const string MsgDeleteFailedTitle = "删除失败";
        private const string MsgDeleteDoneTitle = "删除完成";
        private const string MsgExportFailedTitle = "导出失败";
        private const string MsgPathErrorTitle = "路径错误";
        private const string MsgTimeRangeErrorTitle = "时间范围错误";
        private const string MsgConfirmDeleteTitle = "确认删除";

        private void InitializeHistoryPage()
        {
            if (IsInDesignMode)
            {
                return;
            }

            ApplyConfiguredDataStoreDirectoryToUi();
            txtHistoryCanIdFilter.Text = string.Empty;

            DateTime now = DateTime.Now;
            dtpHistoryStartTime.Value = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
            dtpHistoryEndTime.Value = now;

            dgvHistoryCanFrames.Rows.Clear();
            dgvHistoryStatusLog.Rows.Clear();
            lblHistoryTitle.Text = "历史记录";
            lblStatusLogTitle.Text = "日志记录";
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

                lblHistoryTitle.Text = frameCount > HistoryFrameDisplayLimit
                    ? $"历史帧 {frameCount} 条，仅显示最近 {HistoryFrameDisplayLimit} 条"
                    : $"历史帧 {frameCount} 条";
                lblStatusLogTitle.Text = logCount > StatusLogDisplayLimit
                    ? $"状态日志 {logCount} 条，仅显示最近 {StatusLogDisplayLimit} 条"
                    : $"状态日志 {logCount} 条";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"历史查询失败：{ex.Message}", MsgQueryFailedTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteHistory_Click(object sender, EventArgs e)
        {
            if (!TryValidateHistoryInputs(out DateTime startTime, out DateTime endTime, out string canFrameDbPath, out _, out _))
            {
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"将删除 {startTime:yyyy-MM-dd HH:mm} 到 {endTime:yyyy-MM-dd HH:mm} 的历史帧数据，是否继续？",
                MsgConfirmDeleteTitle,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int deletedFrames;
                using (CanFrameRepository canFrameRepository = new CanFrameRepository(canFrameDbPath))
                {
                    deletedFrames = canFrameRepository.DeleteFrames(startTime, endTime);
                }

                dgvHistoryCanFrames.Rows.Clear();
                lblHistoryTitle.Text = $"历史记录 (已删除 {deletedFrames} 条)";

                MessageBox.Show(
                    $"删除完成。\n\n历史帧：{deletedFrames} 条",
                    MsgDeleteDoneTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除历史帧失败：{ex.Message}", MsgDeleteFailedTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteStatusLog_Click(object sender, EventArgs e)
        {
            if (!TryValidateHistoryInputs(out DateTime startTime, out DateTime endTime, out _, out string statusLogDbPath, out _))
            {
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"将删除 {startTime:yyyy-MM-dd HH:mm} 到 {endTime:yyyy-MM-dd HH:mm} 的状态日志，是否继续？",
                MsgConfirmDeleteTitle,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int deletedLogs;
                using (StatusLogRepository statusLogRepository = new StatusLogRepository(statusLogDbPath))
                {
                    deletedLogs = statusLogRepository.DeleteLogs(startTime, endTime);
                }

                dgvHistoryStatusLog.Rows.Clear();
                lblStatusLogTitle.Text = $"日志记录 (已删除 {deletedLogs} 条)";

                MessageBox.Show(
                    $"删除完成。\n\n状态日志：{deletedLogs} 条",
                    MsgDeleteDoneTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除状态日志失败：{ex.Message}", MsgDeleteFailedTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportCanFrames_Click(object sender, EventArgs e)
        {
            if (!TryValidateHistoryInputs(out DateTime startTime, out DateTime endTime, out string canFrameDbPath, out _, out string canIdFilter))
            {
                return;
            }

            string? exportPath = SelectCsvPath("导出历史帧", "history_can_frames");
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
                lblHistoryTitle.Text = $"历史帧导出完成：{records.Count} 条";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出历史帧失败：{ex.Message}", MsgExportFailedTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportStatusLogs_Click(object sender, EventArgs e)
        {
            if (!TryValidateHistoryInputs(out DateTime startTime, out DateTime endTime, out _, out string statusLogDbPath, out _))
            {
                return;
            }

            string? exportPath = SelectCsvPath("导出状态日志", "history_status_logs");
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
                lblStatusLogTitle.Text = $"状态日志导出完成：{entries.Count} 条";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出状态日志失败：{ex.Message}", MsgExportFailedTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowseCanFrameDb_Click(object sender, EventArgs e)
        {
            BrowseDatabasePath(txtCanFrameDbPath, "选择历史帧数据库");
        }

        private void btnBrowseStatusLogDb_Click(object sender, EventArgs e)
        {
            BrowseDatabasePath(txtStatusLogDbPath, "选择状态日志数据库");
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
                MessageBox.Show("起始时间不能大于结束时间。", MsgTimeRangeErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!TryValidateDatabasePath(canFrameDbPath, "历史帧数据库"))
            {
                return false;
            }

            if (!TryValidateDatabasePath(statusLogDbPath, "状态日志数据库"))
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
                MessageBox.Show($"{title}路径不能为空。", MsgPathErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!File.Exists(path))
            {
                MessageBox.Show($"{title}文件不存在：\r\n{path}", MsgPathErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.Equals(Path.GetExtension(path), ".db", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"{title}必须是 .db 文件。", MsgPathErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private static string? SelectCsvPath(string title, string filePrefix)
        {
            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = title;
            dialog.Filter = "CSV 文件 (*.csv)|*.csv";
            dialog.FileName = $"{filePrefix}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        private static void BrowseDatabasePath(TextBox targetTextBox, string title)
        {
            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = title;
            dialog.Filter = "SQLite 数据库 (*.db)|*.db|所有文件 (*.*)|*.*";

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
