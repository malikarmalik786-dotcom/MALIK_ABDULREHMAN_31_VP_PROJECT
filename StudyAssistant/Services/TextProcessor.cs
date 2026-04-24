using StudyAssistant.Interfaces;
using StudyAssistant.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace StudyAssistant.Services
{
    /// <summary>
    /// Text processor implements basic extractive summarization and keyword extraction.
    /// </summary>
    public class TextProcessor : ITextProcessor
    {
        #region Fields
        private readonly int _minWordLength = 3;
        #endregion

        #region Constructor
        public TextProcessor() { }
        #endregion

        #region Public Methods
        /// <summary>
        /// Summarize text by ranking sentences and returning top N.
        /// </summary>
        public string Summarize(string text, int maxSentences = 2)
        {
            try
            {
                var ranked = RankSentences(text, maxSentences);
                return string.Join(" ", ranked);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Summarization failed", ex);
            }
        }

        /// <summary>
        /// Extract top keywords by frequency excluding stopwords.
        /// </summary>
        public List<string> ExtractKeywords(string text, int maxKeywords = 10)
        {
            try
            {
                var words = TextHelper.WordTokenize(TextHelper.NormalizePunctuation(text));
                var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (var w in words)
                {
                    if (w.Length < _minWordLength) continue;
                    if (StopwordFilter.IsStopword(w)) continue;
                    if (!dict.ContainsKey(w)) dict[w] = 0;
                    dict[w]++;
                }
                return dict.OrderByDescending(kv => kv.Value).Take(maxKeywords).Select(kv => kv.Key).ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Keyword extraction failed", ex);
            }
        }

        /// <summary>
        /// Rank sentences using a TF-like scoring of their non-stop words.
        /// </summary>
        public List<string> RankSentences(string text, int maxSentences = 5)
        {
            try
            {
                var sentences = TextHelper.SentenceTokenize(text);
                var words = TextHelper.WordTokenize(TextHelper.NormalizePunctuation(text));
                var freq = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (var w in words)
                {
                    if (StopwordFilter.IsStopword(w) || w.Length < _minWordLength) continue;
                    if (!freq.ContainsKey(w)) freq[w] = 0;
                    freq[w]++;
                }

                // Score sentences
                var scored = new List<(string Sentence, double Score)>();
                foreach (var s in sentences)
                {
                    var tokens = TextHelper.WordTokenize(s);
                    double score = 0;
                    foreach (var t in tokens)
                    {
                        if (StopwordFilter.IsStopword(t) || t.Length < _minWordLength) continue;
                        if (freq.TryGetValue(t, out var f)) score += f;
                    }
                    scored.Add((s, score));
                }

                return scored.OrderByDescending(x => x.Score).Take(maxSentences).Select(x => x.Sentence).ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Sentence ranking failed", ex);
            }
        }
        #endregion
    }
}
