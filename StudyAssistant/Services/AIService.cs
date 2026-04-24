using StudyAssistant.Interfaces;
using StudyAssistant.Models;
using StudyAssistant.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudyAssistant.Services
{
    /// <summary>
    /// AI-like service that generates MCQs and short questions using text heuristics.
    /// </summary>
    public class AIService : IAIService
    {
        #region Fields
        private readonly ITextProcessor _textProcessor;
        private readonly Random _rng = new Random();
        #endregion

        #region Constructor
        public AIService(ITextProcessor textProcessor)
        {
            _textProcessor = textProcessor ?? throw new ArgumentNullException(nameof(textProcessor));
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Generate MCQs based on the input text.
        /// </summary>
        public List<MCQ> GenerateMCQs(string text, int count = 5)
        {
            try
            {
                var mcqs = new List<MCQ>();
                var keywords = _textProcessor.ExtractKeywords(text, 20);
                var ranked = _textProcessor.RankSentences(text, 10);
                var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                int created = 0;
                int idx = 0;
                while (created < count && (idx < ranked.Count || idx < keywords.Count))
                {
                    string keyword = (idx < keywords.Count) ? keywords[idx] : null;
                    string sentence = (idx < ranked.Count) ? ranked[idx] : null;

                    string answer = keyword;
                    if (string.IsNullOrEmpty(answer) && !string.IsNullOrEmpty(sentence))
                    {
                        var words = TextHelper.WordTokenize(sentence).Where(w => !StopwordFilter.IsStopword(w)).ToList();
                        if (words.Any()) answer = words[_rng.Next(words.Count)];
                    }

                    if (string.IsNullOrEmpty(answer) || used.Contains(answer))
                    {
                        idx++; continue;
                    }

                    used.Add(answer);
                    var qtext = !string.IsNullOrEmpty(sentence) ? CreateClozeQuestion(sentence, answer) : $"Which of the following best describes {answer}?";

                    var options = new List<string> { answer };
                    // pick distractors from other keywords
                    var pool = keywords.Where(k => !k.Equals(answer, StringComparison.OrdinalIgnoreCase)).ToList();
                    while (options.Count < 4 && pool.Any())
                    {
                        var pick = pool[_rng.Next(pool.Count)];
                        if (!options.Contains(pick, StringComparer.OrdinalIgnoreCase)) options.Add(pick);
                        pool.Remove(pick);
                    }

                    // add a synthetic distractor
                    if (options.Count < 4) options.Add(MutateWord(answer));

                    // ensure 4 options
                    while (options.Count < 4) options.Add("Option" + _rng.Next(10, 99));

                    // shuffle
                    var shuffled = options.ToList();
                    Shuffle(shuffled);
                    var correctIndex = shuffled.FindIndex(s => s.Equals(answer, StringComparison.OrdinalIgnoreCase));

                    mcqs.Add(new MCQ(qtext, shuffled, answer, Math.Max(0, correctIndex)));
                    created++; idx++;
                }

                return mcqs;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to generate MCQs", ex);
            }
        }

        /// <summary>
        /// Generate short answer questions.
        /// </summary>
        public List<string> GenerateShortQuestions(string text, int count = 5)
        {
            try
            {
                var ranked = _textProcessor.RankSentences(text, Math.Max(5, count));
                var questions = new List<string>();
                foreach (var s in ranked.Take(count))
                {
                    var q = ConvertToQuestion(s);
                    questions.Add(q);
                }
                return questions;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to generate short questions", ex);
            }
        }
        #endregion

        #region Private Methods
        private string CreateClozeQuestion(string sentence, string answer)
        {
            var idx = sentence.IndexOf(answer, StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                var q = sentence.Remove(idx, answer.Length).Insert(idx, "_____" );
                return q.Trim().TrimEnd('.') + "?";
            }
            return $"Which of the following best describes {answer}?";
        }

        private string MutateWord(string word)
        {
            if (string.IsNullOrEmpty(word)) return "Option" + _rng.Next(10, 99);
            if (word.Length <= 3) return word + "ly";
            return word.Substring(0, Math.Max(1, word.Length - 2)) + "ed";
        }

        private void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                var tmp = list[i]; list[i] = list[j]; list[j] = tmp;
            }
        }

        private string ConvertToQuestion(string sentence)
        {
            var words = TextHelper.WordTokenize(sentence);
            if (words.Contains("is") || words.Contains("are") || words.Contains("was") || words.Contains("were"))
            {
                // simple heuristic
                return "What is the meaning of: " + TextHelper.TruncateForDisplay(sentence, 80);
            }
            // fallback
            return "Explain the concept: " + TextHelper.TruncateForDisplay(sentence, 80);
        }
        #endregion
    }
}
