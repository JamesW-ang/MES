using System;
using System.IO;
using System.Text;
using System.Threading;

namespace MESFrame.Common
{
    /// <summary>
    /// 日志记录器：文件日志 + 数据库日志
    /// </summary>
    public static class Logger
    {
        private static readonly object _lock = new object();
        private static string _logDirectory = "Logs";
        private static LogLevel _minLevel = LogLevel.Info;

        public enum LogLevel
        {
            Debug = 0,
            Info = 1,
            Warning = 2,
            Error = 3,
            Fatal = 4
        }

        static Logger()
        {
            if (!Directory.Exists(_logDirectory))
                Directory.CreateDirectory(_logDirectory);
        }

        public static void SetMinLevel(LogLevel level) => _minLevel = level;

        public static void Debug(string message, Exception? ex = null, string? module = null)
            => WriteLog(LogLevel.Debug, message, ex, module);

        public static void Info(string message, Exception? ex = null, string? module = null)
            => WriteLog(LogLevel.Info, message, ex, module);

        public static void Warning(string message, Exception? ex = null, string? module = null)
            => WriteLog(LogLevel.Warning, message, ex, module);

        public static void Error(string message, Exception? ex = null, string? module = null)
            => WriteLog(LogLevel.Error, message, ex, module);

        public static void Fatal(string message, Exception? ex = null, string? module = null)
            => WriteLog(LogLevel.Fatal, message, ex, module);

        private static void WriteLog(LogLevel level, string message, Exception? ex, string? module)
        {
            if (level < _minLevel) return;

            try
            {
                var logEntry = new LogEntry
                {
                    Level = level,
                    Message = message,
                    Exception = ex,
                    Module = module ?? "System",
                    Timestamp = DateTime.Now
                };

                // 写入文件日志
                WriteToFile(logEntry);

                // 写入数据库日志（Error级别以上）
                if (level >= LogLevel.Error)
                    WriteToDatabase(logEntry);
            }
            catch
            {
                // 日志记录失败时静默处理，避免循环错误
            }
        }

        private static void WriteToFile(LogEntry entry)
        {
            lock (_lock)
            {
                string fileName = Path.Combine(_logDirectory, $"MES_{DateTime.Now:yyyyMMdd}.log");
                var sb = new StringBuilder();
                sb.AppendLine($"[{entry.Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{entry.Level}] [{entry.Module}] {entry.Message}");
                if (entry.Exception != null)
                {
                    sb.AppendLine($"异常类型: {entry.Exception.GetType().Name}");
                    sb.AppendLine($"异常消息: {entry.Exception.Message}");
                    sb.AppendLine($"堆栈跟踪: {entry.Exception.StackTrace}");
                    if (entry.Exception.InnerException != null)
                    {
                        sb.AppendLine($"内部异常: {entry.Exception.InnerException.Message}");
                    }
                }
                sb.AppendLine(new string('-', 80));

                File.AppendAllText(fileName, sb.ToString(), Encoding.UTF8);
            }
        }

        private static void WriteToDatabase(LogEntry entry)
        {
            try
            {
                DAL.ErrorLogDAL.InsertErrorLog(new Models.ErrorLog
                {
                    Level = entry.Level.ToString(),
                    Module = entry.Module,
                    Message = entry.Message,
                    ExceptionType = entry.Exception?.GetType().Name,
                    ExceptionMessage = entry.Exception?.Message,
                    StackTrace = entry.Exception?.StackTrace,
                    CreateTime = entry.Timestamp
                });
            }
            catch
            {
                // 数据库写入失败时忽略，避免循环
            }
        }

        private class LogEntry
        {
            public LogLevel Level { get; set; }
            public string Message { get; set; } = string.Empty;
            public Exception? Exception { get; set; }
            public string Module { get; set; } = string.Empty;
            public DateTime Timestamp { get; set; }
        }
    }
}
