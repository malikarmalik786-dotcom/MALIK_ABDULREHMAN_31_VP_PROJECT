using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIStudyAssistant
{
    // Displays and handles the main menu and user interactions
    public class MenuHandler
    {
        private readonly AIService _aiService;

        public MenuHandler(AIService aiService)
        {
            _aiService = aiService;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                ShowHeader();
                ShowMenu();

                Console.Write("Select an option (1-4): ");
                var choice = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(choice))
                {
                    Console.WriteLine("Invalid input. Please try again.\n");
                    continue;
                }

                switch (choice.Trim())
                {
                    case "1":
                        await HandleSummarizeAsync();
                        break;
                    case "2":
                        await HandleGenerateMCQsAsync();
                        break;
                    case "3":
                        await HandleShortQuestionsAsync();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid selection. Please choose 1-4.\n");
                        break;
                }

                Console.WriteLine("Press Enter to return to the main menu...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        private void ShowHeader()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("          AI Study Assistant             ");
            Console.WriteLine("=========================================");
        }

        private void ShowMenu()
        {
            Console.WriteLine("1. Summarize Text");
            Console.WriteLine("2. Generate MCQs");
            Console.WriteLine("3. Generate Short Questions");
            Console.WriteLine("4. Exit\n");
        }

        private async Task HandleSummarizeAsync()
        {
            Console.WriteLine("\n=== Summarize Text ===");
            Console.WriteLine("Enter the paragraph to summarize (blank line to finish):");

            var text = ReadMultilineInput();
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("No text provided. Returning to menu.\n");
                return;
            }

            Console.WriteLine("\nGenerating summary...\n");
            var summary = await _aiService.SummarizeTextAsync(text);

            Console.WriteLine("--- Summary ---");
            Console.WriteLine(summary + "\n");
        }

        private async Task HandleGenerateMCQsAsync()
        {
            Console.WriteLine("\n=== Generate MCQs ===");
            Console.WriteLine("Enter source text (blank line to finish):");

            var text = ReadMultilineInput();
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("No text provided. Returning to menu.\n");
                return;
            }

            Console.Write("How many MCQs would you like (minimum 3)? ");
            var countInput = Console.ReadLine();
            int count = 3;
            if (!int.TryParse(countInput, out count) || count < 3) count = 3;

            Console.WriteLine("\nGenerating MCQs...\n");
            var mcqs = await _aiService.GenerateMCQsAsync(text, count);

            if (mcqs == null || !mcqs.Any())
            {
                Console.WriteLine("No MCQs generated.\n");
                return;
            }

            int idx = 1;
            foreach (var mcq in mcqs)
            {
                Console.WriteLine($"Q{idx}. {mcq.Question}");
                var labels = new[] { 'A', 'B', 'C', 'D' };
                for (int i = 0; i < mcq.Options.Count && i < 4; i++)
                {
                    Console.WriteLine($"   {labels[i]}. {mcq.Options[i]}");
                }
                Console.WriteLine($"   Answer: {mcq.CorrectOption}\n");
                idx++;
            }
        }

        private async Task HandleShortQuestionsAsync()
        {
            Console.WriteLine("\n=== Generate Short Questions ===");
            Console.WriteLine("Enter source text (blank line to finish):");

            var text = ReadMultilineInput();
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("No text provided. Returning to menu.\n");
                return;
            }

            Console.WriteLine("\nGenerating short questions...\n");
            var questions = await _aiService.GenerateShortQuestionsAsync(text, 3, 5);

            if (questions == null || !questions.Any())
            {
                Console.WriteLine("No questions generated.\n");
                return;
            }

            int i = 1;
            foreach (var q in questions)
            {
                Console.WriteLine($"{i}. {q}\n");
                i++;
            }
        }

        // Reads multiple lines until a blank line is entered
        private string ReadMultilineInput()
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
    }
}
