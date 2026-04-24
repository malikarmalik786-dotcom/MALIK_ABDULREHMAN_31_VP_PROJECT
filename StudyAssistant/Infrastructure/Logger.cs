using StudyAssistant.Interfaces;
using System;
using System.IO;

namespace StudyAssistant.Infrastructure
{
    /// <summary>
    /// Simple file-based logger implementing ILogger.
    /// </summary>
    public sealed class Logger : ILogger
    {
        #region Fields
        private static readonly object _sync = new object();
        private static Logger? _instance;
        private readonly string _logDir;
        private readonly string _logPath;
        #endregion

        #region Constructor
        private Logger()
        {
            _logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            if (!Directory.Exists(_logDir)) Directory.CreateDirectory(_logDir);
            _logPath = Path.Combine(_logDir, "app.log");
        }

        /// <summary>
        /// Get singleton instance.
        /// </summary>
        public static Logger Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_sync)
                    {
                        if (_instance == null) _instance = new Logger();
                    }
                }
                return _instance;
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Log informational message.
        /// </summary>
        public void LogInfo(string message)
        {
            Write("INFO", message);
        }

        /// <summary>
        /// Log error with optional exception.
        /// </summary>
        public void LogError(string message, Exception? ex = null)
        {
            Write("ERROR", message + (ex != null ? $" | Exception: {ex.Message}" : string.Empty));
        }

        /// <summary>
        /// Log business action.
        /// </summary>
        public void LogAction(string action)
        {
            Write("ACTION", action);
        }
        #endregion

        #region Private Methods
        private void Write(string level, string message)
        {
            try
            {
                lock (_sync)
                {
                    var line = $"{DateTime.UtcNow:O} [{level}] {message}{Environment.NewLine}";
                    File.AppendAllText(_logPath, line);
                }
            }
            catch
            {
                // Swallow logging exceptions to avoid recursive failures
            }
        }
        #endregion
    }
}
