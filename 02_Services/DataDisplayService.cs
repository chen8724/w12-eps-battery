using System;
using System.Collections.Generic;

namespace W12_EPS_Battery.Services
{
    /// <summary>
    /// 数据显示服务：负责把原始 CAN 帧解析成业务数据，并更新到 BatteryTelemetry 模型
    /// 职责：订阅 CanSessionService.FrameReceived 事件，调用 Parser 解析，修改 Telemetry
    /// </summary>
    internal sealed class DataDisplayService : IDisposable
    {
        // ========== 私有字段 ==========
        private BatteryTelemetry _telemetry;      // ① 这就是 MainForm 递进来的“那个杯子”
        private readonly BatteryProtocolParser _parser;    // ② 翻译官
        private bool _isDisposed;

        // ========== 构造函数 ==========
        /// <summary>
        /// 构造函数：MainForm 把自己的 _telemetry 实例传进来
        /// </summary>
        public DataDisplayService(BatteryTelemetry telemetry)
        {
            _telemetry = telemetry ?? throw new ArgumentNullException(nameof(telemetry));
            _parser = new BatteryProtocolParser();
        }

        // ========== 公开方法 ==========
        /// <summary>
        /// 订阅 CAN 会话服务的事件
        /// </summary>
        public void SubscribeTo(CanSessionService sessionService)
        {
            if (sessionService == null)
                throw new ArgumentNullException(nameof(sessionService));

            sessionService.FrameReceived += OnFrameReceived;
            SystemLogger.Info(nameof(DataDisplayService), "已订阅 FrameReceived 事件");
        }

        /// <summary>
        /// 取消订阅（释放资源时调用）
        /// </summary>
        public void UnsubscribeFrom(CanSessionService sessionService)
        {
            if (sessionService != null)
            {
                sessionService.FrameReceived -= OnFrameReceived;
                SystemLogger.Info(nameof(DataDisplayService), "已取消订阅 FrameReceived 事件");
            }
        }

        public void ReplaceTelemetry(BatteryTelemetry telemetry)
        {
            _telemetry = telemetry ?? throw new ArgumentNullException(nameof(telemetry));
        }

        public void ProcessFrames(List<CanFrame> frames)
        {
            if (_isDisposed || frames == null || frames.Count == 0)
            {
                return;
            }

            foreach (CanFrame frame in frames)
            {
                _parser.Parse(frame, _telemetry);
            }
        }

        // ========== 私有事件处理器 ==========
        /// <summary>
        /// 当 CAN 会话服务收到帧时，这个方法被触发
        /// </summary>
        private void OnFrameReceived(List<CanFrame> frames)
        {
            ProcessFrames(frames);
        }

        // ========== 资源释放 ==========
        public void Dispose()
        {
            if (_isDisposed) return;

            // 注意：这里不主动取消订阅，因为订阅关系由 MainForm 管理
            // 但为了安全，如果有 CanSessionService 引用，可以在这里取消
            _isDisposed = true;
            SystemLogger.Info(nameof(DataDisplayService), "资源已释放");
        }
    }
}
