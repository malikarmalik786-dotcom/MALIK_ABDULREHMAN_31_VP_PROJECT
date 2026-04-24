using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIStudyAssistant.Models;

namespace AIStudyAssistant
{
    // AIService provides fallback AI-like behaviors using string manipulation.
    // No external API or network calls are used.
    public class AIService
    {
        // Summarize text using internal logic (pick top sentences by keyword frequency)
        public Task<string> SummarizeTextAsync(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return Task.FromResult(string.Empty);
            return Task.FromResult(FallbackSummarize(input));
        }

        // Generate MCQs from text (at least 'count' items)
        public Task<List<MCQ>> GenerateMCQsAsync(string input, int count = 3)
        {
            if (string.IsNullOrWhiteSpace(input)) return Task.FromResult(new List<MCQ>());
            return Task.FromResult(FallbackGenerateMCQs(input, count));
        }

        // Generate short questions (3-5)
        public Task<List<string>> GenerateShortQuestionsAsync(string input, int min = 3, int max = 5)
        {
            if (string.IsNullOrWhiteSpace(input)) return Task.FromResult(new List<string>());
            return Task.FromResult(FallbackGenerateShortQuestions(input, min, max));
        }

        // ---------- Fallback Implementations ----------

        // Simple summarizer: score sentences by occurrence of top keywords and return best two
        private string FallbackSummarize(string input)
        {
            var sentences = input.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries)
                                 .Select(s => s.Trim())
                                 .Where(s => s.Length > 0)
                                 .ToList();

            if (!sentences.Any()) return string.Empty;

            var tokens = Tokenize(input);
            var topWords = tokens.GroupBy(t => t)
                                 .OrderByDescending(g => g.Count())
                                 .Take(8)
                                 .Select(g => g.Key)
                                 .ToHashSet();

            var scored = sentences.Select(s => new { Sentence = s, Score = ScoreSentence(s, topWords) })
                                  .OrderByDescending(x => x.Score)
                                  .ToList();

            var take = Math.Min(2, scored.Count);
            var selected = scored.Take(take).Select(x => x.Sentence).ToList();

            // If score is poor, fallback to first two sentences
            if (selected.Count == 0)
            {
                return sentences.Take(2).Aggregate((a, b) => a + ". " + b) + ".";
            }

            return string.Join(". ", selected) + ".";
        }

        // Create MCQs by selecting key terms from sentences and forming distractors
        private List<MCQ> FallbackGenerateMCQs(string input, int count)
        {
            var sentences = input.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries)
                                 .Select(s => s.Trim())
                                 .Where(s => s.Length >= 30)
                                 .ToList();

            var keywords = Tokenize(input).GroupBy(t => t).OrderByDescending(g => g.Count()).Select(g => g.Key).ToList();
            var rng = new Random();
            var results = new List<MCQ>();

            for (int i = 0; i < count; i++)
            {
                string sentence;
                if (i < sentences.Count)
                {
                    sentence = sentences[i];
                }
                else
                {
                    // If not enough sentences, create synthetic sentence from top keywords
                    sentence = string.Join(" ", keywords.Skip(i).Take(6));
                }

                var answer = PickAnswerFromSentence(sentence, keywords, rng);
                if (string.IsNullOrEmpty(answer)) answer = keywords[rng.Next(Math.Max(1, keywords.Count))];

                var questionText = CreateQuestionText(sentence, answer);

                var options = new List<string> { answer };
                while (options.Count < 4)
                {
                    var distractor = CreateDistractor(answer, keywords, rng);
                    if (!options.Contains(distractor)) options.Add(distractor);
                }

                // Shuffle options
                options = options.OrderBy(x => rng.Next()).ToList();
                var correctIndex = options.IndexOf(answer);

                results.Add(new MCQ
                {
                    Question = questionText,
                    Options = options,
                    CorrectOption = "ABCD"[correctIndex].ToString()
                });
            }

            return results;
        }

        // Create 3-5 short questions by asking about top keywords and main idea
        private List<string> FallbackGenerateShortQuestions(string input, int min, int max)
        {
            var tokens = Tokenize(input).GroupBy(t => t).OrderByDescending(g => g.Count()).Select(g => g.Key).ToList();
            var questions = new List<string>();

            for (int i = 0; i < Math.Min(max, tokens.Count); i++)
            {
                questions.Add($"What is the importance of '{tokens[i]}' in the passage?");
            }

            // Ensure at least min questions
            while (questions.Count < min)
            {
                questions.Add("Summarize the main idea of the passage in one or two sentences.");
            }

            return questions.Take(max).ToList();
        }

        // Tokenize text into lowercase words, removing short/stop words
        private List<string> Tokenize(string input)
        {
            var stop = new HashSet<string> { "the", "and", "for", "that", "with", "this", "from", "which", "would", "there", "their", "about", "into", "after", "before", "were", "have", "has" };
            var words = input.ToLower().Split(new[] { ' ', '\n', '\r', '\t', ',', ';', ':', '"', '\'', '(', ')' }, StringSplitOptions.RemoveEmptyEntries)
                           .Select(w => new string(w.Where(char.IsLetterOrDigit).ToArray()))
                           .Where(w => w.Length > 2 && !stop.Contains(w))
                           .ToList();
            return words;
        }

        // Score sentence by counting occurrences of top words
        private int ScoreSentence(string sentence, HashSet<string> topWords)
        {
            var words = sentence.ToLower().Split(new[] { ' ', ',', ';', ':' }, StringSplitOptions.RemoveEmptyEntries).Select(w => new string(w.Where(char.IsLetterOrDigit).ToArray()));
            int score = 0;
            foreach (var w in words)
            {
                if (topWords.Contains(w)) score++;
            }
            return score;
        }

        // Pick answer candidate from sentence: most common token present in sentence
        private string PickAnswerFromSentence(string sentence, List<string> globalKeywords, Random rng)
        {
            var words = sentence.ToLower().Split(new[] { ' ', ',', ';', ':' }, StringSplitOptions.RemoveEmptyEntries)
                              .Select(w => new string(w.Where(char.IsLetterOrDigit).ToArray()))
                              .Where(w => w.Length > 2)
                              .ToList();

            // Prefer words that are in globalKeywords (frequent in text)
            var candidate = words.OrderByDescending(w => globalKeywords.IndexOf(w) >= 0 ? globalKeywords.IndexOf(w) : int.MaxValue).FirstOrDefault();
            if (!string.IsNullOrEmpty(candidate)) return candidate;

            // fallback random word
            return words.Any() ? words[rng.Next(words.Count)] : string.Empty;
        }

        // Replace answer in sentence with blank to form a question
        private string CreateQuestionText(string sentence, string answer)
        {
            if (string.IsNullOrEmpty(answer)) return sentence + "?";
            var idx = sentence.IndexOf(answer, StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                var question = sentence.Remove(idx, answer.Length).Insert(idx, "_____" );
                return question.Trim() + "?";
            }
            return sentence.Trim() + "?";
        }

        // Create distractor by simple transformations or picking another keyword
        private string CreateDistractor(string answer, List<string> keywords, Random rng)
        {
            if (string.IsNullOrEmpty(answer)) return "Option" + rng.Next(10, 99);

            // try variations
            var variations = new List<string>
            {
                answer + "s",
                answer + "ing",
                answer + "ed",
                "pseudo" + answer
            };

            // pick one not equal to answer
            var pick = variations[rng.Next(variations.Count)];
            if (pick.Equals(answer, StringComparison.OrdinalIgnoreCase))
            {
                // pick another keyword
                var other = keywords.Where(k => !k.Equals(answer, StringComparison.OrdinalIgnoreCase)).ToList();
                if (other.Any()) return other[rng.Next(other.Count)];
            }

            return pick;
        }
    }
}
