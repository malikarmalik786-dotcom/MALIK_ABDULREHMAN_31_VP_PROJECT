using System.Collections.Generic;

namespace StudyAssistant.Models
{
    /// <summary>
    /// Multiple choice question model.
    /// </summary>
    public record MCQ(string Question, List<string> Options, string CorrectAnswer, int CorrectIndex);
}
