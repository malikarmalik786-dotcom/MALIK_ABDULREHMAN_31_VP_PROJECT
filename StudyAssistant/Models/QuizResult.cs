using System.Collections.Generic;

namespace StudyAssistant.Models
{
    /// <summary>
    /// Result of a quiz attempt.
    /// </summary>
    public class QuizResult
    {
        #region Fields
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public List<string> Answers { get; set; } = new List<string>();
        #endregion

        #region Public Methods
        /// <summary>
        /// Percentage score.
        /// </summary>
        public double Percentage => TotalQuestions == 0 ? 0 : (Score / (double)TotalQuestions) * 100.0;
        #endregion
    }
}
