namespace W12_7S
{
    internal sealed class CanFrameHistoryService : IDisposable
    {
        private const string ReceiveDirection = "RX";
        private const string SendDirection = "TX";

        private readonly CanFrameRepository _repository = new CanFrameRepository();

        public void RecordReceivedFrames(List<CanFrame> frames, uint channel)
        {
            if (frames.Count == 0)
            {
                return;
            }

            try
            {
                _repository.SaveFrames(frames, ReceiveDirection, channel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"保存接收CAN帧失败: {ex.Message}");
            }
        }

        public void RecordSentFrame(CanFrame frame, uint channel)
        {
            try
            {
                frame.Timestamp = DateTime.Now;
                _repository.SaveFrame(frame, SendDirection, channel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"保存发送CAN帧失败: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _repository.Dispose();
        }
    }
}
