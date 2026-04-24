using System;
using System.Collections.Generic;
using System.Text.Json;

namespace StudyAssistant.Models
{
    /// <summary>
    /// Represents a study session containing analysis results.
    /// </summary>
    public class StudySession
    {
        #region Fields
        public Guid Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string InputText { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public List<string> Keywords { get; set; } = new List<string>();
        public List<MCQ> MCQs { get; set; } = new List<MCQ>();
        public List<string> ShortQuestions { get; set; } = new List<string>();
        #endregion

        #region Constructor
        public StudySession()
        {
            Id = Guid.NewGuid();
            Timestamp = DateTime.UtcNow;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Return JSON string of the session.
        /// </summary>
        public string ToJson()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        }

        /// <summary>
        /// Human readable summary of the session.
        /// </summary>
        public override string ToString()
        {
            return $"[{Timestamp:O}] Session {Id} - Summary: {Summary}";
        }
        #endregion
    }
}
