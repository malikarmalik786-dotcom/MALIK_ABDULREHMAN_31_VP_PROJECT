using StudyAssistant.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace StudyAssistant.Presentation
{
    /// <summary>
    /// Console UI responsible for rendering the main menu and interacting with the user.
    /// </summary>
    public class ConsoleUI
    {
        #region Fields
        private readonly MenuManager _manager;
        private readonly Interfaces.ILogger _logger;
        private readonly List<string> _menuHistory = new List<string>();
        private readonly Stopwatch _stopwatch = new Stopwatch();
        private const int Width = 60;
        #endregion

        #region Constructor
        public ConsoleUI(MenuManager manager, Interfaces.ILogger logger)
        {
            _manager = manager ?? throw new ArgumentNullException(nameof(manager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Run the main menu loop.
        /// </summary>
        public void Run()
        {
            _stopwatch.Start();
            while (true)
            {
                DrawHeader();
                DrawOptions();
                Console.Write("\nSelect option: ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                var input = Console.ReadLine();
                Console.ResetColor();

                switch (input?.Trim())
                {
                    case "1":
                        HandleSummarize();
                        break;
                    case "2":
                        HandleGenerateMCQ();
                        break;
                    case "3":
                        HandleShortQuestions();
                        break;
                    case "4":
                        HandleViewHistory();
                        break;
                    case "5":
                        HandleSaveSession();
                        break;
                    case "6":
                        HandleLoadSession();
                        break;
                    case "7":
                        Console.Clear();
                        break;
                    case "0":
                        _logger.LogAction("Application exit");
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid option. Try again.");
                        Console.ResetColor();
                        break;
                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }
        #endregion

        #region Private Methods
        private void DrawHeader()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔" + new string('═', Width - 2) + "╗");
            Console.WriteLine("║" + CenterText("AI Study Assistant", Width - 2) + "║");
            Console.WriteLine("╠" + new string('═', Width - 2) + "╣");
            Console.ResetColor();
        }

        private void DrawOptions()
        {
            Console.WriteLine("1) Summarize Text");
            Console.WriteLine("2) Generate MCQs");
            Console.WriteLine("3) Generate Short Questions");
            Console.WriteLine("4) View History");
            Console.WriteLine("5) Save Session (auto)");
            Console.WriteLine("6) Load Sessions");
            Console.WriteLine("7) Clear Screen");
            Console.WriteLine("0) Exit");
            Console.WriteLine(new string('═', Width));
        }

        private void HandleSummarize()
        {
            Console.WriteLine("Enter text (end with empty line):");
            var text = ReadMultiline();
            try
            {
                var session = _manager.SummarizeText(text);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nSummary:\n" + session.Summary);
                Console.ResetColor();
                _menuHistory.Add($"Summarize @ {DateTime.UtcNow:O}");
                _logger.LogInfo("Summarize completed");
            }
            catch (Exception ex)
            {
                _logger.LogError("Summarize error", ex);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Failed to summarize text. See logs.");
                Console.ResetColor();
            }
        }

        private void HandleGenerateMCQ()
        {
            Console.WriteLine("Enter source text (end with empty line):");
            var text = ReadMultiline();
            Console.Write("Would you like to take the quiz after generation? (Y/N): ");
            var ans = Console.ReadLine()?.Trim().ToUpper();
            bool takeQuiz = ans == "Y";

            try
            {
                var session = _manager.GenerateMCQs(text, takeQuiz);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nGenerated {session.MCQs.Count} MCQs.");
                Console.ResetColor();
                _menuHistory.Add($"GenerateMCQs @ {DateTime.UtcNow:O}");
            }
            catch (Exception ex)
            {
                _logger.LogError("MCQ generation error", ex);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Failed to generate MCQs. See logs.");
                Console.ResetColor();
            }
        }

        private void HandleShortQuestions()
        {
            Console.WriteLine("Enter source text (end with empty line):");
            var text = ReadMultiline();
            try
            {
                var session = _manager.GenerateShortQuestions(text);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nShort Questions:");
                foreach (var q in session.ShortQuestions) Console.WriteLine(" - " + q);
                Console.ResetColor();
                _menuHistory.Add($"ShortQuestions @ {DateTime.UtcNow:O}");
            }
            catch (Exception ex)
            {
                _logger.LogError("Short questions error", ex);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Failed to generate short questions. See logs.");
                Console.ResetColor();
            }
        }

        private void HandleViewHistory()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nMenu History:");
            Console.ResetColor();
            foreach (var h in _menuHistory) Console.WriteLine(h);
            Console.WriteLine();
        }

        private void HandleSaveSession()
        {
            Console.WriteLine("Saving sessions to disk...");
            _logger.LogAction("SaveSession invoked");
            _menuHistory.Add($"SaveSession @ {DateTime.UtcNow:O}");
        }

        private void HandleLoadSession()
        {
            Console.WriteLine("Loading sessions from disk (handled by SessionService at startup)");
            _menuHistory.Add($"LoadSession @ {DateTime.UtcNow:O}");
        }

        private string ReadMultiline()
        {
            var lines = new List<string>();
            while (true)
            {
                var line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) break;
                lines.Add(line);
            }
            return string.Join(" ", lines).Trim();
        }

        private string CenterText(string text, int width)
        {
            if (text.Length >= width) return text.Substring(0, width);
            int left = (width - text.Length) / 2;
            return new string(' ', left) + text + new string(' ', width - text.Length - left);
        }
        #endregion
    }
}
