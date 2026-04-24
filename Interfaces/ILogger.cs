using System;

namespace StudyAssistant.Interfaces
{
    /// <summary>
    /// Logging abstraction used across the application.
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// Log an informational message.
        /// </summary>
        void LogInfo(string message);

        /// <summary>
        /// Log an error with optional exception.
        /// </summary>
        void LogError(string message, Exception? ex = null);

        /// <summary>
        /// Log an action (business-level event).
        /// </summary>
        void LogAction(string action);
    }
}
