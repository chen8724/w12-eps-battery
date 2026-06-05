using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace W12_EPS_Battery
{
    public partial class MainForm
    {
        private FirmwareUpgradeService? _upgradeService;

        // 延迟初始化服务（避免在构造函数中依赖具体设备）
        private FirmwareUpgradeService GetUpgradeService()
        {
            return _upgradeService ??= new FirmwareUpgradeService(_canDevice);
        }

        private void btnBrowseFile_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "固件文件 (*.bin)|*.bin";
            dialog.Title = "选择升级固件";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtUpgradePath.Text = dialog.FileName;
                SystemLogger.Info(nameof(MainForm), $"选择升级文件: {dialog.FileName}");
            }
        }

        private async void btnStartUpgrade_Click(object sender, EventArgs e)
        {
            bool wasSessionRunning = _canSessionService.IsRunning;

            try
            {
                string filePath = txtUpgradePath.Text;
                var service = GetUpgradeService();

                // 1. UI 调用 BLL 验证，根据结果决定是否继续
                ValidationResult validation = service.ValidateUpgrade(filePath);
                if (!validation.IsValid)
                {
                    SystemLogger.Warning(nameof(MainForm), $"升级前校验失败: {validation.ErrorMessage}");
                    MessageBox.Show(validation.ErrorMessage, "验证失败",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. UI 状态管理
                SetUpgradeUIControls(false);
                _canSessionService.Stop();
                progressBarUpgrade.Value = 0;
                SystemLogger.Info(nameof(MainForm), $"开始固件升级: {filePath}");

                // 3. 异步执行升级（BLL 完成实际工作）
                bool success = await Task.Run(() => service.Upgrade(
                    filePath,
                    percent => this.Invoke(() => progressBarUpgrade.Value = percent),
                    msg => this.Invoke(() => txtUpgradeLog.AppendText(msg + Environment.NewLine))
                ));

                // 4. UI 反馈结果
                if (success)
                {
                    SystemLogger.Info(nameof(MainForm), $"固件升级成功: {filePath}");
                    MessageBox.Show("升级成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    SystemLogger.Error(nameof(MainForm), $"固件升级失败: {filePath}");
                    MessageBox.Show("升级失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(MainForm), "升级过程发生异常", ex);
                MessageBox.Show($"升级过程发生异常：{ex.Message}", "异常",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUpgradeUIControls(true);
                if (_canSessionService.IsConnected && wasSessionRunning)
                {
                    _canSessionService.Start();
                }
            }
        }

        private void SetUpgradeUIControls(bool enabled)
        {
            btnStartUpgrade.Enabled = enabled;
            if (!btnStartUpgrade.Enabled)
            {
                btnStartUpgrade.Text = "升级中";
                btnStartUpgrade.BackColor = Color.Green;
            }
            else 
            {
                btnStartUpgrade.Text = "升级";
                btnStartUpgrade.BackColor = DefaultBackColor;
            }
                btnBrowseFile.Enabled = enabled;
            txtUpgradePath.Enabled = enabled;
        }

        private void txtUpgradePath_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data == null || !e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                return;
            }

            string[]? files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files == null || files.Length == 0)
            {
                return;
            }

            if (files[0].EndsWith(".bin", StringComparison.OrdinalIgnoreCase))
            {
                txtUpgradePath.Text = files[0];
                SystemLogger.Info(nameof(MainForm), $"拖入升级文件: {files[0]}");
            }
            else
            {
                SystemLogger.Warning(nameof(MainForm), $"拖入了非固件文件: {files[0]}");
                MessageBox.Show("请拖入 .bin 格式的固件文件", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtUpgradePath_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop)
                ? DragDropEffects.Copy
                : DragDropEffects.None;
        }

        private void butLogClear_Click(object sender, EventArgs e)
        {
            txtUpgradeLog.Clear();
        }
    }
}
