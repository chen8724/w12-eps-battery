namespace W12_EPS_Battery
{
    internal sealed class CanFrameHistoryService : IDisposable
    {
        private const string ReceiveDirection = "RX";
        private const string SendDirection = "TX";

        private CanFrameRepository _repository;
        private readonly object _repositorySync = new object();

        public CanFrameHistoryService()
            : this(CanFrameRepository.GetDefaultDatabasePath())
        {
        }

        public CanFrameHistoryService(string databasePath)
        {
            _repository = new CanFrameRepository(databasePath);
        }

        public string DatabasePath
        {
            get
            {
                lock (_repositorySync)
                {
                    return _repository.DatabasePath;
                }
            }
        }

        public void ChangeDatabasePath(string databasePath)
        {
            lock (_repositorySync)
            {
                if (string.Equals(_repository.DatabasePath, databasePath, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                _repository.Dispose();
                _repository = new CanFrameRepository(databasePath);
            }
        }

        public void RecordReceivedFrames(List<CanFrame> frames, uint channel)
        {
            if (frames.Count == 0)
            {
                return;
            }

            try
            {
                lock (_repositorySync)
                {
                    _repository.SaveFrames(frames, ReceiveDirection, channel);
                }
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(CanFrameHistoryService), $"保存接收 CAN 帧失败: {ex.Message}", ex);
            }
        }

        public void RecordSentFrame(CanFrame frame, uint channel)
        {
            try
            {
                frame.Timestamp = DateTime.Now;
                lock (_repositorySync)
                {
                    _repository.SaveFrame(frame, SendDirection, channel);
                }
            }
            catch (Exception ex)
            {
                SystemLogger.Error(nameof(CanFrameHistoryService), $"保存发送 CAN 帧失败: {ex.Message}", ex);
            }
        }

        public void Dispose()
        {
            lock (_repositorySync)
            {
                _repository.Dispose();
            }
        }
    }
}

