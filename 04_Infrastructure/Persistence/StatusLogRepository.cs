using Microsoft.Data.Sqlite;
using System.Globalization;

namespace W12_EPS_Battery
{
    internal sealed class StatusLogRepository : IDisposable
    {
        private const string DatabaseFileName = "W12_EPS_Battery_StatusLog.db";

        private SqliteConnection _connection;

        public string DatabasePath { get; private set; }

        public StatusLogRepository()
            : this(GetDefaultDatabasePath())
        {
        }

        public StatusLogRepository(string databasePath)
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
            string databasePath = DataStorePathSettings.CurrentStatusLogPath;
            string? directory = Path.GetDirectoryName(databasePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            return databasePath;
        }

        public void SaveLog(StatusLogEntry entry)
        {
            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO StatusLog
                (
                    Timestamp,
                    LogKey,
                    LogText,
                    Remark
                )
                VALUES
                (
                    @Timestamp,
                    @LogKey,
                    @LogText,
                    @Remark
                );
                """;

            command.Parameters.AddWithValue("@Timestamp", ToDbTime(entry.Timestamp));
            command.Parameters.AddWithValue("@LogKey", entry.Key);
            command.Parameters.AddWithValue("@LogText", entry.Text);
            command.Parameters.AddWithValue("@Remark", entry.Remark);
            command.ExecuteNonQuery();
        }

        public IReadOnlyList<StatusLogEntry> GetRecentLogs(int limit)
        {
            return GetLogsCore(
                """
                SELECT Timestamp, LogKey, LogText, Remark
                FROM StatusLog
                ORDER BY Timestamp DESC, Id DESC
                LIMIT @Limit;
                """,
                command => command.Parameters.AddWithValue("@Limit", limit));
        }

        public IReadOnlyList<StatusLogEntry> GetLogs(DateTime startTime, DateTime endTime, int limit)
        {
            return GetLogsCore(
                """
                SELECT Timestamp, LogKey, LogText, Remark
                FROM StatusLog
                WHERE Timestamp >= @StartTime AND Timestamp <= @EndTime
                ORDER BY Timestamp DESC, Id DESC
                LIMIT @Limit;
                """,
                command =>
                {
                    command.Parameters.AddWithValue("@StartTime", ToDbTime(startTime));
                    command.Parameters.AddWithValue("@EndTime", ToDbTime(endTime));
                    command.Parameters.AddWithValue("@Limit", limit);
                });
        }

        public IReadOnlyList<StatusLogEntry> GetLogsForExport(DateTime startTime, DateTime endTime)
        {
            return GetLogsCore(
                """
                SELECT Timestamp, LogKey, LogText, Remark
                FROM StatusLog
                WHERE Timestamp >= @StartTime AND Timestamp <= @EndTime
                ORDER BY Timestamp DESC, Id DESC;
                """,
                command =>
                {
                    command.Parameters.AddWithValue("@StartTime", ToDbTime(startTime));
                    command.Parameters.AddWithValue("@EndTime", ToDbTime(endTime));
                });
        }

        public int CountLogs(DateTime startTime, DateTime endTime)
        {
            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText =
                """
                SELECT COUNT(1)
                FROM StatusLog
                WHERE Timestamp >= @StartTime AND Timestamp <= @EndTime;
                """;
            command.Parameters.AddWithValue("@StartTime", ToDbTime(startTime));
            command.Parameters.AddWithValue("@EndTime", ToDbTime(endTime));
            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        public int DeleteLogs(DateTime startTime, DateTime endTime)
        {
            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText =
                """
                DELETE FROM StatusLog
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

        public void ChangeDatabasePath(string databasePath)
        {
            if (string.Equals(DatabasePath, databasePath, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            _connection.Dispose();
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

        private IReadOnlyList<StatusLogEntry> GetLogsCore(string commandText, Action<SqliteCommand> bindParameters)
        {
            List<StatusLogEntry> entries = new List<StatusLogEntry>();

            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText = commandText;
            bindParameters(command);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                string timestampText = reader.GetString(0);
                entries.Add(new StatusLogEntry
                {
                    Timestamp = DateTime.ParseExact(timestampText, "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture),
                    Key = reader.GetString(1),
                    Text = reader.GetString(2),
                    Remark = reader.GetString(3)
                });
            }

            return entries;
        }

        private void InitializeDatabase()
        {
            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText =
                """
                CREATE TABLE IF NOT EXISTS StatusLog
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Timestamp TEXT NOT NULL,
                    LogKey TEXT NOT NULL,
                    LogText TEXT NOT NULL,
                    Remark TEXT NOT NULL
                );

                CREATE INDEX IF NOT EXISTS IX_StatusLog_Timestamp
                ON StatusLog(Timestamp);
                """;

            command.ExecuteNonQuery();
        }

        private static string ToDbTime(DateTime value)
        {
            return value.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
        }

    }
}
