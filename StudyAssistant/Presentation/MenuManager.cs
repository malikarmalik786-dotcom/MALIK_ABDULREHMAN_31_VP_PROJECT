using StudyAssistant.Interfaces;
using StudyAssistant.Models;
using StudyAssistant.Utilities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace StudyAssistant.Presentation
{
    /// <summary>
    /// Menu manager routes commands to services and validates input.
    /// </summary>
    public class MenuManager
    {
        #region Fields
        private readonly ITextProcessor _textProcessor;
        private readonly IAIService _aiService;
        private readonly ISessionService _sessionService;
        private readonly Interfaces.ILogger _logger;
        #endregion

        #region Constructor
        public MenuManager(ITextProcessor textProcessor, IAIService aiService, ISessionService sessionService, Interfaces.ILogger logger)
        {
            _textProcessor = textProcessor;
            _aiService = aiService;
            _sessionService = sessionService;
            _logger = logger;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Summarize the given text and return StudySession.
        /// </summary>
        public StudySession SummarizeText(string input)
        {
            try
            {
                ValidateInput(input);
                var sw = Stopwatch.StartNew();
                var summary = _textProcessor.Summarize(input, 2);
                var keywords = _textProcessor.ExtractKeywords(input, 10);
                sw.Stop();

                var session = new StudySession
                {
                    InputText = input,
                    Summary = summary,
                    Keywords = keywords
                };
                _sessionService.SaveSession(session);
                _logger.LogAction("Summarize executed");
                return session;
            }
            catch (Exception ex)
            {
                _logger.LogError("Summarize failed", ex);
                throw;
            }
        }

        /// <summary>
        /// Generate MCQs and optionally run interactive quiz.
        /// </summary>
        public StudySession GenerateMCQs(string input, bool offerQuiz)
        {
            try
            {
                ValidateInput(input);
                var mcqs = _aiService.GenerateMCQs(input, 5);
                var keywords = _textProcessor.ExtractKeywords(input, 10);
                var summary = _textProcessor.Summarize(input, 2);

                var session = new StudySession
                {
                    InputText = input,
                    Summary = summary,
                    Keywords = keywords,
                    MCQs = mcqs
                };

                _sessionService.SaveSession(session);
                _logger.LogAction("GenerateMCQs executed");

                if (offerQuiz)
                {
                    RunInteractiveQuiz(mcqs, session);
                }

                return session;
            }
            catch (Exception ex)
            {
                _logger.LogError("Generate MCQs failed", ex);
                throw;
            }
        }

        /// <summary>
        /// Generate short questions from input text.
        /// </summary>
        public StudySession GenerateShortQuestions(string input)
        {
            try
            {
                ValidateInput(input);
                var questions = _aiService.GenerateShortQuestions(input, 5);
                var keywords = _textProcessor.ExtractKeywords(input, 10);
                var summary = _textProcessor.Summarize(input, 2);

                var session = new StudySession
                {
                    InputText = input,
                    Summary = summary,
                    Keywords = keywords,
                    ShortQuestions = questions
                };

                _sessionService.SaveSession(session);
                _logger.LogAction("GenerateShortQuestions executed");
                return session;
            }
            catch (Exception ex)
            {
                _logger.LogError("Generate short questions failed", ex);
                throw;
            }
        }

        /// <summary>
        /// Return session history string.
        /// </summary>
        public string ViewHistory()
        {
            try
            {
                return _sessionService.GetHistory();
            }
            catch (Exception ex)
            {
                _logger.LogError("View history failed", ex);
                return "Failed to retrieve history.";
            }
        }

        #endregion

        #region Private Methods
        private void ValidateInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Length < 50) throw new ArgumentException("Input must be at least 50 characters.");
            if (input.Length > 10000) throw new ArgumentException("Input exceeds maximum length of 10,000 characters.");
        }

        private void RunInteractiveQuiz(List<MCQ> mcqs, StudySession session)
        {
            if (mcqs == null || mcqs.Count == 0) return;
            var result = new StudyAssistant.Models.QuizResult { TotalQuestions = mcqs.Count };

            for (int i = 0; i < mcqs.Count; i++)
            {
                var m = mcqs[i];
                Console.WriteLine($"Q{i + 1}. {m.Question}");
                var labels = new[] { 'A', 'B', 'C', 'D' };
                for (int j = 0; j < m.Options.Count && j < 4; j++) Console.WriteLine($"  {labels[j]}. {m.Options[j]}");

                string ans;
                while (true)
                {
                    Console.Write("Your answer (A-D): ");
                    ans = Console.ReadLine()?.Trim().ToUpper();
                    if (!string.IsNullOrEmpty(ans) && "ABCD".Contains(ans)) break;
                    Console.WriteLine("Invalid choice. Enter A, B, C, or D.");
                }

                result.Answers.Add(ans);
                var chosenIndex = "ABCD".IndexOf(ans);
                if (chosenIndex >= 0 && m.Options[chosenIndex].Equals(m.CorrectAnswer, StringComparison.OrdinalIgnoreCase))
                {
                    result.Score++;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✓ Correct\n");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"✗ Incorrect. Correct: {m.CorrectAnswer}\n");
                    Console.ResetColor();
                }
            }

            Console.WriteLine($"Quiz complete. Score: {result.Score}/{result.TotalQuestions} ({result.Percentage:F1}%)");
            // attach to session as short note
            session.ShortQuestions.Add($"Last quiz: {result.Score}/{result.TotalQuestions} ({result.Percentage:F1}%)");
        }
        #endregion
    }
}
