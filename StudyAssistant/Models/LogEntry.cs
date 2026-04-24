using System;

namespace StudyAssistant.Models
{
    /// <summary>
    /// Simple log entry model used internally.
    /// </summary>
    public class LogEntry
    {
        #region Fields
        public DateTime Timestamp { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        #endregion

        #region Constructor
        public LogEntry() { Timestamp = DateTime.UtcNow; }
        #endregion
    }
}
