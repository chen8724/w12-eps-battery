using Microsoft.Data.Sqlite;

namespace W12_EPS_Battery
{
    internal sealed class SystemLogRepository : IDisposable
    {
        private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";
        private readonly object _dbSync = new object();
        private SqliteConnection _connection;
        private string _databasePath;

        public SystemLogRepository(string? databasePath = null)
        {
            _databasePath = string.IsNullOrWhiteSpace(databasePath)
                ? GetDefaultDatabasePath()
                : databasePath;

            string? directory = Path.GetDirectoryName(_databasePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            _connection = new SqliteConnection($"Data Source={_databasePath}");
            _connection.Open();
            CreateTableIfNotExists();
        }

        public string DatabasePath => _databasePath;

        public void Insert(string timestamp, string level, string source, string message, string? exception)
        {
            const string sql =
                """
                INSERT INTO SystemLog (Timestamp, Level, Source, Message, Exception)
                VALUES (@timestamp, @level, @source, @message, @exception);
                """;

            lock (_dbSync)
            {
                using SqliteCommand command = _connection.CreateCommand();
                command.CommandText = sql;
                command.Parameters.AddWithValue("@timestamp", timestamp);
                command.Parameters.AddWithValue("@level", level);
                command.Parameters.AddWithValue("@source", source);
                command.Parameters.AddWithValue("@message", message);
                command.Parameters.AddWithValue("@exception", exception ?? string.Empty);
                command.ExecuteNonQuery();
            }
        }

        public List<SystemLogEntry> GetLogs(int limit = 500, string? levelFilter = null, string? sourceFilter = null, DateTime? startTime = null, DateTime? endTime = null)
        {
            List<SystemLogEntry> logs = new List<SystemLogEntry>();
            List<string> conditions = new List<string>();

            if (!string.IsNullOrWhiteSpace(levelFilter))
            {
                conditions.Add("Level = @level");
            }

            if (!string.IsNullOrWhiteSpace(sourceFilter))
            {
                conditions.Add("Source = @source");
            }

            if (startTime.HasValue)
            {
                conditions.Add("Timestamp >= @startTime");
            }

            if (endTime.HasValue)
            {
                conditions.Add("Timestamp <= @endTime");
            }

            string whereClause = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : string.Empty;
            string sql =
                $"""
                SELECT Id, Timestamp, Level, Source, Message, Exception
                FROM SystemLog
                {whereClause}
                ORDER BY Timestamp DESC, Id DESC
                LIMIT @limit;
                """;

            lock (_dbSync)
            {
                using SqliteCommand command = _connection.CreateCommand();
                command.CommandText = sql;
                command.Parameters.AddWithValue("@limit", limit);

                if (!string.IsNullOrWhiteSpace(levelFilter))
                {
                    command.Parameters.AddWithValue("@level", levelFilter);
                }

                if (!string.IsNullOrWhiteSpace(sourceFilter))
                {
                    command.Parameters.AddWithValue("@source", sourceFilter);
                }

                if (startTime.HasValue)
                {
                    command.Parameters.AddWithValue("@startTime", ToDbTime(startTime.Value));
                }

                if (endTime.HasValue)
                {
                    command.Parameters.AddWithValue("@endTime", ToDbTime(endTime.Value));
                }

                using SqliteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    logs.Add(new SystemLogEntry
                    {
                        Id = reader.GetInt64(0),
                        Timestamp = reader.GetString(1),
                        Level = reader.GetString(2),
                        Source = reader.GetString(3),
                        Message = reader.GetString(4),
                        Exception = reader.IsDBNull(5) ? null : reader.GetString(5)
                    });
                }
            }

            return logs;
        }

        public List<string> GetDistinctSources()
        {
            List<string> sources = new List<string>();

            lock (_dbSync)
            {
                using SqliteCommand command = _connection.CreateCommand();
                command.CommandText = "SELECT DISTINCT Source FROM SystemLog ORDER BY Source;";

                using SqliteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string source = reader.GetString(0);
                    if (!string.IsNullOrWhiteSpace(source))
                    {
                        sources.Add(source);
                    }
                }
            }

            return sources;
        }

        public int DeleteLogsByFilter(string? levelFilter, string? sourceFilter, DateTime? startTime, DateTime? endTime)
        {
            List<string> conditions = new List<string>();

            if (!string.IsNullOrWhiteSpace(levelFilter))
            {
                conditions.Add("Level = @level");
            }

            if (!string.IsNullOrWhiteSpace(sourceFilter))
            {
                conditions.Add("Source = @source");
            }

            if (startTime.HasValue)
            {
                conditions.Add("Timestamp >= @startTime");
            }

            if (endTime.HasValue)
            {
                conditions.Add("Timestamp <= @endTime");
            }

            string whereClause = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : string.Empty;
            string sql = $"DELETE FROM SystemLog {whereClause};";

            lock (_dbSync)
            {
                using SqliteCommand command = _connection.CreateCommand();
                command.CommandText = sql;

                if (!string.IsNullOrWhiteSpace(levelFilter))
                {
                    command.Parameters.AddWithValue("@level", levelFilter);
                }

                if (!string.IsNullOrWhiteSpace(sourceFilter))
                {
                    command.Parameters.AddWithValue("@source", sourceFilter);
                }

                if (startTime.HasValue)
                {
                    command.Parameters.AddWithValue("@startTime", ToDbTime(startTime.Value));
                }

                if (endTime.HasValue)
                {
                    command.Parameters.AddWithValue("@endTime", ToDbTime(endTime.Value));
                }

                return command.ExecuteNonQuery();
            }
        }

        public bool ChangeDatabasePath(string newPath)
        {
            try
            {
                lock (_dbSync)
                {
                    _connection.Close();
                    _connection.Dispose();

                    if (File.Exists(_databasePath))
                    {
                        string? newDirectory = Path.GetDirectoryName(newPath);
                        if (!string.IsNullOrWhiteSpace(newDirectory))
                        {
                            Directory.CreateDirectory(newDirectory);
                        }

                        File.Copy(_databasePath, newPath, true);
                    }

                    _databasePath = newPath;
                    _connection = new SqliteConnection($"Data Source={_databasePath}");
                    _connection.Open();
                    CreateTableIfNotExists();
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            lock (_dbSync)
            {
                _connection.Close();
                _connection.Dispose();
            }
        }

        private static string GetDefaultDatabasePath()
        {
            DataStorePathSettings.InitializeRuntimePaths();
            return DataStorePathSettings.CurrentSystemLogPath;
        }

        private void CreateTableIfNotExists()
        {
            const string sql =
                """
                CREATE TABLE IF NOT EXISTS SystemLog (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Timestamp TEXT NOT NULL,
                    Level TEXT NOT NULL,
                    Source TEXT NOT NULL,
                    Message TEXT NOT NULL,
                    Exception TEXT
                );

                CREATE INDEX IF NOT EXISTS IX_SystemLog_Timestamp ON SystemLog(Timestamp);
                CREATE INDEX IF NOT EXISTS IX_SystemLog_Level ON SystemLog(Level);
                CREATE INDEX IF NOT EXISTS IX_SystemLog_Source ON SystemLog(Source);
                """;

            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        private static string ToDbTime(DateTime value)
        {
            return value.ToString(TimestampFormat);
        }
    }
}
