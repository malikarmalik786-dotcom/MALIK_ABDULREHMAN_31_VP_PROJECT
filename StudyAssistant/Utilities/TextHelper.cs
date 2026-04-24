using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace StudyAssistant.Utilities
{
    /// <summary>
    /// Text helper methods for tokenization and normalization.
    /// </summary>
    public static class TextHelper
    {
        #region Public Methods
        /// <summary>
        /// Split input text into sentences using punctuation delimiters.
        /// </summary>
        public static List<string> SentenceTokenize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new List<string>();
            var parts = Regex.Split(text.Trim(), @"(?<=[\.\!\?])\s+");
            return parts.Select(p => NormalizePunctuation(p).Trim()).Where(p => p.Length > 0).ToList();
        }

        /// <summary>
        /// Tokenize a sentence into words using word boundaries.
        /// </summary>
        public static List<string> WordTokenize(string sentence)
        {
            if (string.IsNullOrWhiteSpace(sentence)) return new List<string>();
            var matches = Regex.Matches(sentence, "\\b\\w+\\b");
            var list = new List<string>();
            foreach (Match m in matches) list.Add(m.Value.ToLowerInvariant());
            return list;
        }

        /// <summary>
        /// Normalize punctuation: collapse multiple spaces and normalize quotes.
        /// </summary>
        public static string NormalizePunctuation(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            var s = text.Replace('\r', ' ').Replace('\n', ' ');
            s = Regex.Replace(s, "[\u2018\u2019\u201A\u201B]", "'");
            s = Regex.Replace(s, "[\u201C\u201D\u201E\u201F]", '"'.ToString());
            s = Regex.Replace(s, "\\s+", " ");
            return s.Trim();
        }

        /// <summary>
        /// Truncate text for display keeping whole words when possible.
        /// </summary>
        public static string TruncateForDisplay(string text, int maxLen)
        {
            if (string.IsNullOrEmpty(text) || maxLen <= 0) return string.Empty;
            if (text.Length <= maxLen) return text;
            var truncated = text.Substring(0, maxLen);
            var lastSpace = truncated.LastIndexOf(' ');
            if (lastSpace > 0) truncated = truncated.Substring(0, lastSpace);
            return truncated + "...";
        }
        #endregion
    }
}
