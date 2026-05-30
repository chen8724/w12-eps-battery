namespace W12_EPS_Battery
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
                Console.WriteLine($"淇濆瓨鎺ユ敹CAN甯уけ璐? {ex.Message}");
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
                Console.WriteLine($"淇濆瓨鍙戦€丆AN甯уけ璐? {ex.Message}");
            }
        }

        public void Dispose()
        {
            _repository.Dispose();
        }
    }
}

