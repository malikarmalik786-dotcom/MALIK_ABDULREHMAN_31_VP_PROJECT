using StudyAssistant.Interfaces;
using StudyAssistant.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace StudyAssistant.Services
{
    /// <summary>
    /// Manages study sessions in memory and persists them.
    /// </summary>
    public class SessionService : ISessionService
    {
        #region Fields
        private readonly List<StudySession> _sessions = new List<StudySession>();
        private readonly string _storagePath;
        #endregion

        #region Constructor
        public SessionService()
        {
            _storagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "output", "sessions.json");
            // load existing if present
            try
            {
                if (File.Exists(_storagePath))
                {
                    var txt = File.ReadAllText(_storagePath);
                    var arr = JsonSerializer.Deserialize<List<StudySession>>(txt);
                    if (arr != null) _sessions.AddRange(arr);
                }
            }
            catch
            {
                // ignore load errors
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Save session to memory and persist to disk.
        /// </summary>
        public void SaveSession(StudySession session)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            _sessions.Add(session);
            Persist();
        }

        /// <summary>
        /// Load sessions from memory.
        /// </summary>
        public List<StudySession> LoadSession()
        {
            return _sessions.ToList();
        }

        /// <summary>
        /// Return formatted history of sessions.
        /// </summary>
        public string GetHistory()
        {
            if (!_sessions.Any()) return "No sessions recorded.";
            return string.Join(Environment.NewLine, _sessions.Select(s => s.ToString()));
        }
        #endregion

        #region Private Methods
        private void Persist()
        {
            try
            {
                var dir = Path.GetDirectoryName(_storagePath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                var txt = JsonSerializer.Serialize(_sessions, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_storagePath, txt);
            }
            catch
            {
                // ignore persistence errors
            }
        }
        #endregion
    }
}
