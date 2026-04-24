using StudyAssistant.Models;
using System.Collections.Generic;

namespace StudyAssistant.Interfaces
{
    /// <summary>
    /// AI service interface for generating MCQs and short questions.
    /// </summary>
    public interface IAIService
    {
        /// <summary>
        /// Generate multiple-choice questions based on input text.
        /// </summary>
        List<MCQ> GenerateMCQs(string text, int count = 5);

        /// <summary>
        /// Generate short answer questions based on input text.
        /// </summary>
        List<string> GenerateShortQuestions(string text, int count = 5);
    }
}
