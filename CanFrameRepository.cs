using Microsoft.Data.Sqlite;
using System.Globalization;

namespace W12_EPS_Battery
{
    internal sealed class CanFrameRepository : IDisposable
    {
        private const string DatabaseFileName = "W12_EPS_Battery_CanHistory.db";

        private readonly SqliteConnection _connection;

        public string DatabasePath { get; }

        public CanFrameRepository()
        {
            string historyDirectory = GetDefaultHistoryDirectory();
            Directory.CreateDirectory(historyDirectory);
            DatabasePath = Path.Combine(historyDirectory, DatabaseFileName);

            _connection = new SqliteConnection($"Data Source={DatabasePath}");
            _connection.Open();
            InitializeDatabase();
        }

        public void SaveFrames(IEnumerable<CanFrame> frames, string direction, uint channel)
        {
            using SqliteTransaction transaction = _connection.BeginTransaction();
            using SqliteCommand command = _connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText =
                """
                INSERT INTO CanFrameLog
                (
                    Timestamp,
                    CanId,
                    Data,
                    Direction,
                    FrameFormat,
                    Channel,
                    DataLength,
                    IsRemoteFrame
                )
                VALUES
                (
                    @Timestamp,
                    @CanId,
                    @Data,
                    @Direction,
                    @FrameFormat,
                    @Channel,
                    @DataLength,
                    @IsRemoteFrame
                );
                """;

            SqliteParameter timestamp = command.Parameters.Add("@Timestamp", SqliteType.Text);
            SqliteParameter canId = command.Parameters.Add("@CanId", SqliteType.Text);
            SqliteParameter data = command.Parameters.Add("@Data", SqliteType.Text);
            SqliteParameter directionParam = command.Parameters.Add("@Direction", SqliteType.Text);
            SqliteParameter frameFormat = command.Parameters.Add("@FrameFormat", SqliteType.Text);
            SqliteParameter channelParam = command.Parameters.Add("@Channel", SqliteType.Integer);
            SqliteParameter dataLength = command.Parameters.Add("@DataLength", SqliteType.Integer);
            SqliteParameter isRemoteFrame = command.Parameters.Add("@IsRemoteFrame", SqliteType.Integer);

            foreach (CanFrame frame in frames)
            {
                DateTime frameTime = frame.Timestamp == DateTime.MinValue ? DateTime.Now : frame.Timestamp;

                timestamp.Value = frameTime.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
                canId.Value = $"0x{frame.CanId:X8}";
                data.Value = FormatData(frame);
                directionParam.Value = direction;
                frameFormat.Value = frame.IsExtendedFrame ? "Extended" : "Standard";
                channelParam.Value = channel;
                dataLength.Value = frame.DataLength;
                isRemoteFrame.Value = frame.IsRemoteFrame ? 1 : 0;

                command.ExecuteNonQuery();
            }

            transaction.Commit();
        }

        public void SaveFrame(CanFrame frame, string direction, uint channel)
        {
            SaveFrames(new[] { frame }, direction, channel);
        }

        public void Dispose()
        {
            _connection.Dispose();
        }

        private void InitializeDatabase()
        {
            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText =
                """
                CREATE TABLE IF NOT EXISTS CanFrameLog
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Timestamp TEXT NOT NULL,
                    CanId TEXT NOT NULL,
                    Data TEXT NOT NULL,
                    Direction TEXT NOT NULL,
                    FrameFormat TEXT NOT NULL,
                    Channel INTEGER NOT NULL,
                    DataLength INTEGER NOT NULL,
                    IsRemoteFrame INTEGER NOT NULL
                );

                CREATE INDEX IF NOT EXISTS IX_CanFrameLog_Timestamp
                ON CanFrameLog(Timestamp);
                """;

            command.ExecuteNonQuery();
        }

        private static string FormatData(CanFrame frame)
        {
            int dataLength = Math.Min(frame.DataLength, (byte)8);
            byte[] data = frame.Data ?? Array.Empty<byte>();

            if (dataLength <= 0)
            {
                return string.Empty;
            }

            string[] bytes = new string[dataLength];
            for (int i = 0; i < dataLength; i++)
            {
                bytes[i] = i < data.Length ? data[i].ToString("X2") : "00";
            }

            return string.Join(" ", bytes);
        }

        private static string GetDefaultHistoryDirectory()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localAppData, "W12_EPS_Battery", "CanHistory");
        }
    }
}

