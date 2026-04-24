using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace StudyAssistant.Utilities
{
    /// <summary>
    /// Helpful string extension methods used across the app.
    /// </summary>
    public static class StringExtensions
    {
        #region Public Methods
        /// <summary>
        /// Convert text to title case.
        /// </summary>
        public static string ToTitleCase(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input.ToLower());
        }

        /// <summary>
        /// Count words in a string.
        /// </summary>
        public static int CountWords(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return 0;
            var tokens = input.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            return tokens.Length;
        }

        /// <summary>
        /// Determine if input contains any of the provided terms.
        /// </summary>
        public static bool ContainsAny(this string input, IEnumerable<string> terms)
        {
            if (string.IsNullOrWhiteSpace(input) || terms == null) return false;
            foreach (var t in terms)
            {
                if (string.IsNullOrWhiteSpace(t)) continue;
                if (input.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }
        #endregion
    }
}
