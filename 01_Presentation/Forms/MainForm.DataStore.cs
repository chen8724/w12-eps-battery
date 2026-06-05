using System.IO;

namespace W12_EPS_Battery
{
    public partial class MainForm
    {
        private void ApplyRuntimeDataStoreDirectory(string? dataDirectory)
        {
            DataStorePathSettings.ApplyRuntimeDataDirectory(dataDirectory);

            _canFrameHistory?.ChangeDatabasePath(DataStorePathSettings.CurrentCanHistoryPath);
            _statusLogRepository?.ChangeDatabasePath(DataStorePathSettings.CurrentStatusLogPath);
        }

        private void ApplyConfiguredDataStoreDirectoryToUi()
        {
            txtDataStorePath.Text = DataStorePathSettings.CurrentDataDirectory;
            txtCanFrameDbPath.Text = DataStorePathSettings.CurrentCanHistoryPath;
            txtStatusLogDbPath.Text = DataStorePathSettings.CurrentStatusLogPath;
        }

        private void btnSelectDataFolder_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "请选择数据存储目录，程序会在该目录下自动创建历史帧库和状态日志库。";
            dialog.ShowNewFolderButton = true;
            dialog.UseDescriptionForTitle = true;

            if (Directory.Exists(txtDataStorePath.Text))
            {
                dialog.SelectedPath = txtDataStorePath.Text;
            }

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string selectedPath = dialog.SelectedPath;
            string canHistoryPath = Path.Combine(selectedPath, "W12_EPS_Battery_CanHistory.db");
            string statusLogPath = Path.Combine(selectedPath, "W12_EPS_Battery_StatusLog.db");
            string systemLogPath = Path.Combine(selectedPath, "Logs", "SystemLog.db");

            ApplyRuntimeDataStoreDirectory(selectedPath);
            ApplyConfiguredDataStoreDirectoryToUi();
            DataStorePathSettings.SaveConfiguredDataDirectory(selectedPath);

            string message =
                $"数据存储目录已设置为：\n{selectedPath}\n\n" +
                $"历史帧数据库：\n{canHistoryPath}\n\n" +
                $"状态日志数据库：\n{statusLogPath}\n\n" +
                $"系统日志数据库：\n{systemLogPath}\n\n" +
                "历史帧和状态日志的存储位置已立即生效。\n" +
                "SystemLog.db 需要重启程序后才会使用新路径。";

            MessageBox.Show(message, "存储位置设置成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SystemLogger.Info(nameof(MainForm), $"用户选择数据存储目录：{selectedPath}");
        }

        private void btnResetDefaultPath_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "确定要恢复默认数据存储路径吗？",
                "确认重置",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            ApplyRuntimeDataStoreDirectory(null);
            ApplyConfiguredDataStoreDirectoryToUi();
            DataStorePathSettings.SaveConfiguredDataDirectory(null);

            string defaultCanPath = DataStorePathSettings.GetDefaultCanHistoryPath();
            string defaultStatusPath = DataStorePathSettings.GetDefaultStatusLogPath();

            MessageBox.Show(
                "已恢复默认存储路径。\n\n" +
                $"历史帧库：\n{defaultCanPath}\n\n" +
                $"状态日志库：\n{defaultStatusPath}\n\n" +
                "SystemLog.db 需要重启程序后恢复默认路径。",
                "重置完成",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            SystemLogger.Info(nameof(MainForm), "数据存储目录已重置为默认路径");
        }
    }
}
