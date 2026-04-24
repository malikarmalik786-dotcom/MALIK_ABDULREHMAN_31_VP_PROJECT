using System.Collections.Generic;

namespace StudyAssistant.Interfaces
{
    /// <summary>
    /// Text processing abstraction for summarization and keyword extraction.
    /// </summary>
    public interface ITextProcessor
    {
        /// <summary>
        /// Summarize the provided text and return the top sentences as a summary.
        /// </summary>
        string Summarize(string text, int maxSentences = 2);

        /// <summary>
        /// Extract top keywords from the text.
        /// </summary>
        List<string> ExtractKeywords(string text, int maxKeywords = 10);

        /// <summary>
        /// Rank sentences by importance and return list of sentences.
        /// </summary>
        List<string> RankSentences(string text, int maxSentences = 5);
    }
}
