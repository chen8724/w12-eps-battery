using Microsoft.Data.Sqlite;
using System.Globalization;

namespace W12_EPS_Battery
{
    internal sealed class CanFrameHistoryRecord
    {
        public long Id { get; set; }

        public DateTime Timestamp { get; set; }

        public string CanId { get; set; } = string.Empty;

        public string Data { get; set; } = string.Empty;

        public string Direction { get; set; } = string.Empty;

        public string FrameFormat { get; set; } = string.Empty;

        public int Channel { get; set; }

        public int DataLength { get; set; }

        public bool IsRemoteFrame { get; set; }
    }

    internal sealed class CanFrameRepository : IDisposable
    {
        private const string DatabaseFileName = "W12_EPS_Battery_CanHistory.db";

        private readonly SqliteConnection _connection;

        public string DatabasePath { get; }

        public CanFrameRepository()
            : this(GetDefaultDatabasePath())
        {
        }

        public CanFrameRepository(string databasePath)
        {
            DatabasePath = databasePath;

            string? directory = Path.GetDirectoryName(databasePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            _connection = new SqliteConnection($"Data Source={DatabasePath}");
            _connection.Open();
            InitializeDatabase();
        }

        public static string GetDefaultDatabasePath()
        {
            string historyDirectory = GetDefaultHistoryDirectory();
            Directory.CreateDirectory(historyDirectory);
            return Path.Combine(historyDirectory, DatabaseFileName);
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
                channelParam.Value = (int)channel;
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

        public IReadOnlyList<CanFrameHistoryRecord> GetFrames(DateTime startTime, DateTime endTime, string? canIdFilter, int limit)
        {
            List<CanFrameHistoryRecord> records = new List<CanFrameHistoryRecord>();

            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText =
                """
                SELECT Id, Timestamp, CanId, Data, Direction, FrameFormat, Channel, DataLength, IsRemoteFrame
                FROM CanFrameLog
                WHERE Timestamp >= @StartTime AND Timestamp <= @EndTime
                  AND (@CanId = '' OR CanId = @CanId)
                ORDER BY Timestamp DESC, Id DESC
                LIMIT @Limit;
                """;
            command.Parameters.AddWithValue("@StartTime", ToDbTime(startTime));
            command.Parameters.AddWithValue("@EndTime", ToDbTime(endTime));
            command.Parameters.AddWithValue("@CanId", canIdFilter ?? string.Empty);
            command.Parameters.AddWithValue("@Limit", limit);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                records.Add(ReadRecord(reader));
            }

            return records;
        }

        public IReadOnlyList<CanFrameHistoryRecord> GetFramesForExport(DateTime startTime, DateTime endTime, string? canIdFilter)
        {
            List<CanFrameHistoryRecord> records = new List<CanFrameHistoryRecord>();

            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText =
                """
                SELECT Id, Timestamp, CanId, Data, Direction, FrameFormat, Channel, DataLength, IsRemoteFrame
                FROM CanFrameLog
                WHERE Timestamp >= @StartTime AND Timestamp <= @EndTime
                  AND (@CanId = '' OR CanId = @CanId)
                ORDER BY Timestamp DESC, Id DESC;
                """;
            command.Parameters.AddWithValue("@StartTime", ToDbTime(startTime));
            command.Parameters.AddWithValue("@EndTime", ToDbTime(endTime));
            command.Parameters.AddWithValue("@CanId", canIdFilter ?? string.Empty);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                records.Add(ReadRecord(reader));
            }

            return records;
        }

        public int CountFrames(DateTime startTime, DateTime endTime, string? canIdFilter)
        {
            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText =
                """
                SELECT COUNT(1)
                FROM CanFrameLog
                WHERE Timestamp >= @StartTime AND Timestamp <= @EndTime
                  AND (@CanId = '' OR CanId = @CanId);
                """;
            command.Parameters.AddWithValue("@StartTime", ToDbTime(startTime));
            command.Parameters.AddWithValue("@EndTime", ToDbTime(endTime));
            command.Parameters.AddWithValue("@CanId", canIdFilter ?? string.Empty);
            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        public int DeleteFrames(DateTime startTime, DateTime endTime)
        {
            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText =
                """
                DELETE FROM CanFrameLog
                WHERE Timestamp >= @StartTime AND Timestamp <= @EndTime;
                """;
            command.Parameters.AddWithValue("@StartTime", ToDbTime(startTime));
            command.Parameters.AddWithValue("@EndTime", ToDbTime(endTime));
            return command.ExecuteNonQuery();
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

        private static CanFrameHistoryRecord ReadRecord(SqliteDataReader reader)
        {
            string timestampText = reader.GetString(1);
            return new CanFrameHistoryRecord
            {
                Id = reader.GetInt64(0),
                Timestamp = DateTime.ParseExact(timestampText, "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture),
                CanId = reader.GetString(2),
                Data = reader.GetString(3),
                Direction = reader.GetString(4),
                FrameFormat = reader.GetString(5),
                Channel = reader.GetInt32(6),
                DataLength = reader.GetInt32(7),
                IsRemoteFrame = reader.GetInt32(8) != 0
            };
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

        private static string ToDbTime(DateTime value)
        {
            return value.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
        }

        private static string GetDefaultHistoryDirectory()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localAppData, "W12_EPS_Battery", "CanHistory");
        }
    }
}
