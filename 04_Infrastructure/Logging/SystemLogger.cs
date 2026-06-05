using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace W12_EPS_Battery
{
    /// <summary>
    /// 系统日志入口类（提供简单的 Info/Warning/Error 方法）
    /// </summary>
    public static class SystemLogger
    {
        private static readonly Lazy<SystemLogRepository> _repository =
            new Lazy<SystemLogRepository>(() => new SystemLogRepository());
        private static readonly object _writeSync = new object();

        private static SystemLogRepository Repository => _repository.Value;

        /// <summary>
        /// 记录 Info 日志（自动获取调用者类名）
        /// </summary>
        public static void Info(string message)
        {
            Log("Info", message, null);
        }

        /// <summary>
        /// 记录 Info 日志（指定来源）
        /// </summary>
        public static void Info(string source, string message)
        {
            Log("Info", message, null, source);
        }

        /// <summary>
        /// 记录 Warning 日志（自动获取调用者类名）
        /// </summary>
        public static void Warning(string message)
        {
            Log("Warning", message, null);
        }

        /// <summary>
        /// 记录 Warning 日志（指定来源）
        /// </summary>
        public static void Warning(string source, string message)
        {
            Log("Warning", message, null, source);
        }

        /// <summary>
        /// 记录 Error 日志（自动获取调用者类名）
        /// </summary>
        public static void Error(string message, Exception? ex = null)
        {
            Log("Error", message, ex);
        }

        /// <summary>
        /// 记录 Error 日志（指定来源）
        /// </summary>
        public static void Error(string source, string message, Exception? ex = null)
        {
            Log("Error", message, ex, source);
        }

        /// <summary>
        /// 核心日志方法
        /// </summary>
        private static void Log(string level, string message, Exception? exception, string? source = null)
        {
            // 确定来源（如果没有指定，从调用栈获取）
            string finalSource = source ?? GetCallerClassName();

            // 格式化时间戳
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");

            // 输出到调试窗口（开发时可以看到）
            Debug.WriteLine($"{timestamp} [{level}] {finalSource}: {message}");

            // 异步保存到数据库（不阻塞调用线程）
            Task.Run(() => {
                try
                {
                    string exceptionStr = exception?.ToString() ?? "";
                    lock (_writeSync)
                    {
                        Repository.Insert(timestamp, level, finalSource, message, exceptionStr);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"日志保存失败: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// 获取调用者的类名
        /// </summary>
        private static string GetCallerClassName()
        {
            try
            {
                // 跳过 SystemLogger 自身的方法帧，找到真正的业务调用者
                var stackTrace = new StackTrace();
                for (int i = 0; i < stackTrace.FrameCount; i++)
                {
                    var frame = stackTrace.GetFrame(i);
                    var method = frame?.GetMethod();
                    var declaringType = method?.DeclaringType;
                    if (declaringType == null)
                    {
                        continue;
                    }

                    if (declaringType != typeof(SystemLogger))
                    {
                        return declaringType.Name;
                    }
                }

                return "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }
    }
}
