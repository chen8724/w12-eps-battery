using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
namespace W12_EPS_Battery
{
    public partial class MainForm
    {
        private const int SystemLogPageSize = 500;
        private const int SystemLogExportLimit = 10000;

        // 刷新日志列表
        private void RefreshSystemLog()
        {
            using var repo = new SystemLogRepository();
            
            // 获取筛选条件
            string? levelFilter = cmbLevelFilter.SelectedIndex == 0 ? null : cmbLevelFilter.SelectedItem?.ToString();
            string? sourceFilter = cmbSourceFilter.SelectedIndex == 0 ? null : cmbSourceFilter.SelectedItem?.ToString();
            DateTime? startTime = dtpStartTime.Value;
            DateTime? endTime = dtpEndTime.Value;

            if (startTime > endTime)
            {
                MessageBox.Show("开始时间不能晚于结束时间。", "系统日志", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            // 查询日志
            var logs = repo.GetLogs(SystemLogPageSize, levelFilter, sourceFilter, startTime, endTime);
            
            // 显示到表格
            dgvSystemLog.Rows.Clear();
            int index = 1;
            foreach (var log in logs)
            {
                dgvSystemLog.Rows.Add(
                    index++,           // 序号
                    log.Timestamp,     // 时间
                    log.Level,         // 级别
                    log.Source,        // 来源
                    log.Message,       // 消息
                    log.Exception ?? "" // 异常信息
                );
            }
        }
        
        // 查询按钮点击
        private void btnSearch_Click(object sender, EventArgs e)
        {
            RefreshSystemLog();
        }
        
        // 清空筛选按钮点击
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            cmbLevelFilter.SelectedIndex = 0;
            cmbSourceFilter.SelectedIndex = 0;
            dtpStartTime.Value = DateTime.Today.AddDays(-7);
            dtpEndTime.Value = DateTime.Now;
            RefreshSystemLog();
        }
        
        // 导出按钮点击
        private void btnExportAll_Click(object sender, EventArgs e)
        {
            using var repo = new SystemLogRepository();
            string? levelFilter = cmbLevelFilter.SelectedIndex == 0 ? null : cmbLevelFilter.SelectedItem?.ToString();
            string? sourceFilter = cmbSourceFilter.SelectedIndex == 0 ? null : cmbSourceFilter.SelectedItem?.ToString();
            DateTime startTime = dtpStartTime.Value;
            DateTime endTime = dtpEndTime.Value;

            if (startTime > endTime)
            {
                MessageBox.Show("开始时间不能晚于结束时间。", "系统日志", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var logs = repo.GetLogs(SystemLogExportLimit, levelFilter, sourceFilter, startTime, endTime);
            
            using var saveDialog = new SaveFileDialog();
            saveDialog.Filter = "CSV 文件 (*.csv)|*.csv";
            saveDialog.FileName = $"SystemLog_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                using var writer = new StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8);
                writer.WriteLine("时间,级别,来源,消息,异常信息");
                foreach (var log in logs)
                {
                    writer.WriteLine($"\"{EscapeCsv(log.Timestamp)}\",\"{EscapeCsv(log.Level)}\",\"{EscapeCsv(log.Source)}\",\"{EscapeCsv(log.Message)}\",\"{EscapeCsv(log.Exception ?? string.Empty)}\"");
                }
                MessageBox.Show($"已导出 {logs.Count} 条日志", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        
        // 刷新来源下拉框（从数据库读取所有来源）
        private void LoadSourceFilter()
        {
            using var repo = new SystemLogRepository();
            var sources = repo.GetDistinctSources();
            
            cmbSourceFilter.Items.Clear();
            cmbSourceFilter.Items.Add("全部");
            foreach (var source in sources)
            {
                cmbSourceFilter.Items.Add(source);
            }
            cmbSourceFilter.SelectedIndex = 0;
        }

        private static string EscapeCsv(string value)
        {
            return value.Replace("\"", "\"\"");
        }
        private void btnDeleteLogs_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "确定要删除当前筛选条件下的所有系统日志吗？\n\n此操作不可恢复！",
                "确认删除",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var repo = new SystemLogRepository();

                string? levelFilter = cmbLevelFilter.SelectedIndex == 0 ? null : cmbLevelFilter.SelectedItem?.ToString();
                string? sourceFilter = cmbSourceFilter.SelectedIndex == 0 ? null : cmbSourceFilter.SelectedItem?.ToString();
                DateTime startTime = dtpStartTime.Value;
                DateTime endTime = dtpEndTime.Value;

                if (startTime > endTime)
                {
                    MessageBox.Show("开始时间不能晚于结束时间。", "系统日志", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int deletedCount = repo.DeleteLogsByFilter(levelFilter, sourceFilter, startTime, endTime);
                RefreshSystemLog();

                MessageBox.Show($"已删除 {deletedCount} 条日志。", "删除完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SystemLogger.Info(nameof(MainForm), $"删除系统日志 {deletedCount} 条");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除日志失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SystemLogger.Error(nameof(MainForm), "删除系统日志失败", ex);
            }
        }
    }
}
