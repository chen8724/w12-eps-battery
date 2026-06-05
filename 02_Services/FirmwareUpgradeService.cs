using System;
using System.IO;

namespace W12_EPS_Battery
{
    /// <summary>
    /// 固件升级业务逻辑层
    /// </summary>
    internal class FirmwareUpgradeService
    {
        private readonly CanDevice _canDevice;
        private const int FirmwareStartOffset = 0x4000;   // 固件数据起始偏移（业务规则）
        private const string AllowedExtension = ".bin";    // 允许的文件扩展名

        public FirmwareUpgradeService(CanDevice canDevice)
        {
            _canDevice = canDevice ?? throw new ArgumentNullException(nameof(canDevice));
        }

        /// <summary>
        /// 验证升级前置条件（纯业务规则）
        /// </summary>
        internal ValidationResult ValidateUpgrade(string filePath)
        {
            // 1. CAN 设备必须已连接
            if (!_canDevice.IsConnected)
                return ValidationResult.Fail("CAN 设备未连接，请先连接 CAN 设备");

            // 2. 文件路径不能为空
            if (string.IsNullOrWhiteSpace(filePath))
                return ValidationResult.Fail("未选择固件文件");

            // 3. 文件必须存在
            if (!File.Exists(filePath))
                return ValidationResult.Fail($"固件文件不存在：{filePath}");

            // 4. 文件扩展名必须正确
            if (!filePath.EndsWith(AllowedExtension, StringComparison.OrdinalIgnoreCase))
                return ValidationResult.Fail($"固件文件必须是 {AllowedExtension} 格式");

            // 5. 文件大小必须大于偏移量（确保有有效的固件数据）
            var fileInfo = new FileInfo(filePath);
            if (fileInfo.Length <= FirmwareStartOffset)
                return ValidationResult.Fail($"固件文件大小必须大于 {FirmwareStartOffset} 字节（{FirmwareStartOffset / 1024}KB）");

            return ValidationResult.Ok();
        }

        /// <summary>
        /// 执行固件升级
        /// </summary>
        public bool Upgrade(string binFilePath, Action<int> progressCallback, Action<string> logCallback)
        {
            // 再次验证（防御性）
            var validation = ValidateUpgrade(binFilePath);
            if (!validation.IsValid)
                throw new InvalidOperationException(validation.ErrorMessage);

            var upgrader = new CanUpgrader(_canDevice);
            return upgrader.Upgrade(binFilePath, progressCallback, logCallback);
        }
    }

    /// <summary>
    /// 验证结果封装
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;

        public static ValidationResult Ok() => new ValidationResult { IsValid = true };
        public static ValidationResult Fail(string message) => new ValidationResult { IsValid = false, ErrorMessage = message };
    }
}