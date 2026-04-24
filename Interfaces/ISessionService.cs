using StudyAssistant.Models;
using System.Collections.Generic;

namespace StudyAssistant.Interfaces
{
    /// <summary>
    /// Session service for saving and retrieving study sessions.
    /// </summary>
    public interface ISessionService
    {
        /// <summary>
        /// Save a study session.
        /// </summary>
        void SaveSession(StudySession session);

        /// <summary>
        /// Load all sessions from memory/storage.
        /// </summary>
        List<StudySession> LoadSession();

        /// <summary>
        /// Get formatted history of sessions.
        /// </summary>
        string GetHistory();
    }
}
