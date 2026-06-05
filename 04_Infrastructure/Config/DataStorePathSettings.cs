namespace W12_EPS_Battery
{
    internal static class DataStorePathSettings
    {
        private const string AppFolderName = "W12_EPS_Battery";
        private const string ConfigFileName = "datapath.config";
        private const string CanHistoryDatabaseFileName = "W12_EPS_Battery_CanHistory.db";
        private const string StatusLogDatabaseFileName = "W12_EPS_Battery_StatusLog.db";
        private const string SystemLogDatabaseFileName = "SystemLog.db";

        private static readonly object SyncRoot = new object();

        private static bool _initialized;
        private static string _currentDataDirectory = GetDefaultDataDirectory();
        private static string _currentCanHistoryPath = GetDefaultCanHistoryPath();
        private static string _currentStatusLogPath = GetDefaultStatusLogPath();
        private static string _currentSystemLogPath = GetDefaultSystemLogPath();

        public static string CurrentDataDirectory
        {
            get
            {
                InitializeRuntimePaths();
                return _currentDataDirectory;
            }
        }

        public static string CurrentCanHistoryPath
        {
            get
            {
                InitializeRuntimePaths();
                return _currentCanHistoryPath;
            }
        }

        public static string CurrentStatusLogPath
        {
            get
            {
                InitializeRuntimePaths();
                return _currentStatusLogPath;
            }
        }

        public static string CurrentSystemLogPath
        {
            get
            {
                InitializeRuntimePaths();
                return _currentSystemLogPath;
            }
        }

        public static void InitializeRuntimePaths()
        {
            lock (SyncRoot)
            {
                if (_initialized)
                {
                    return;
                }

                string? configuredDirectory = LoadConfiguredDataDirectoryFromDisk();
                ApplyRuntimeDataDirectoryCore(configuredDirectory, updateSystemLogPath: true);
                _initialized = true;
            }
        }

        public static void ApplyRuntimeDataDirectory(string? dataDirectory)
        {
            InitializeRuntimePaths();

            lock (SyncRoot)
            {
                ApplyRuntimeDataDirectoryCore(dataDirectory, updateSystemLogPath: false);
            }
        }

        public static void SaveConfiguredDataDirectory(string? dataDirectory)
        {
            string? normalizedDirectory = NormalizeDataDirectory(dataDirectory);
            string configFilePath = GetConfigFilePath();
            string configDirectory = Path.GetDirectoryName(configFilePath) ?? GetDefaultDataDirectory();
            Directory.CreateDirectory(configDirectory);

            if (string.IsNullOrWhiteSpace(normalizedDirectory))
            {
                if (File.Exists(configFilePath))
                {
                    File.Delete(configFilePath);
                }

                return;
            }

            Directory.CreateDirectory(normalizedDirectory);
            File.WriteAllText(configFilePath, normalizedDirectory);
        }

        public static string GetConfigFilePath()
        {
            return Path.Combine(GetDefaultDataDirectory(), ConfigFileName);
        }

        public static string GetDefaultDataDirectory()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localAppData, AppFolderName);
        }

        public static string GetDefaultCanHistoryPath()
        {
            return Path.Combine(GetDefaultDataDirectory(), "CanHistory", CanHistoryDatabaseFileName);
        }

        public static string GetDefaultStatusLogPath()
        {
            return Path.Combine(GetDefaultDataDirectory(), "Logs", StatusLogDatabaseFileName);
        }

        public static string GetDefaultSystemLogPath()
        {
            return Path.Combine(GetDefaultDataDirectory(), "Logs", SystemLogDatabaseFileName);
        }

        public static string GetPendingSystemLogPath(string? dataDirectory)
        {
            string? normalizedDirectory = NormalizeDataDirectory(dataDirectory);
            return normalizedDirectory == null
                ? GetDefaultSystemLogPath()
                : Path.Combine(normalizedDirectory, "Logs", SystemLogDatabaseFileName);
        }

        private static void ApplyRuntimeDataDirectoryCore(string? dataDirectory, bool updateSystemLogPath)
        {
            string? normalizedDirectory = NormalizeDataDirectory(dataDirectory);

            _currentDataDirectory = normalizedDirectory ?? GetDefaultDataDirectory();
            _currentCanHistoryPath = normalizedDirectory == null
                ? GetDefaultCanHistoryPath()
                : Path.Combine(normalizedDirectory, CanHistoryDatabaseFileName);
            _currentStatusLogPath = normalizedDirectory == null
                ? GetDefaultStatusLogPath()
                : Path.Combine(normalizedDirectory, StatusLogDatabaseFileName);

            if (updateSystemLogPath)
            {
                _currentSystemLogPath = GetPendingSystemLogPath(normalizedDirectory);
            }
        }

        private static string? LoadConfiguredDataDirectoryFromDisk()
        {
            string configFilePath = GetConfigFilePath();
            if (!File.Exists(configFilePath))
            {
                return null;
            }

            string storedValue = File.ReadAllText(configFilePath).Trim();
            return NormalizeDataDirectory(storedValue);
        }

        private static string? NormalizeDataDirectory(string? dataDirectory)
        {
            if (string.IsNullOrWhiteSpace(dataDirectory))
            {
                return null;
            }

            return dataDirectory.Trim();
        }
    }
}
