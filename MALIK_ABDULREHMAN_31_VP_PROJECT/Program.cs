using System;
using System.Threading.Tasks;

namespace AIStudyAssistant
{
    // Program: Main entry point for AI Study Assistant console application
    internal static class Program
    {
        // Async Main to allow awaiting AIService methods
        private static async Task Main(string[] args)
        {
            var ai = new AIService();

            while (true)
            {
                ShowMenu();
                Console.Write("Enter choice (1-4): ");
                var input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("Invalid input. Press Enter to continue...");
                    Console.ReadLine();
                    Console.Clear();
                    continue;
                }

                switch (input)
                {
                    case "1":
                        await HandleSummarize(ai);
                        break;
                    case "2":
                        await HandleGenerateMCQs(ai);
                        break;
                    case "3":
                        await HandleShortQuestions(ai);
                        break;
                    case "4":
                        Console.WriteLine("Exiting application. Press any key to close...");
                        Console.ReadKey();
                        return;
                    default:
                        Console.WriteLine("Please select a valid option (1-4).\n");
                        break;
                }

                Console.WriteLine("\nPress Enter to return to the main menu...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        // Display the main menu
        private static void ShowMenu()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("          AI Study Assistant              ");
            Console.WriteLine("=========================================");
            Console.WriteLine("1) Summarize Text");
            Console.WriteLine("2) Generate MCQs");
            Console.WriteLine("3) Generate Short Questions");
            Console.WriteLine("4) Exit");
            Console.WriteLine("-----------------------------------------");
        }

        // Handle the Summarize Text menu option
        private static async Task HandleSummarize(AIService ai)
        {
            Console.WriteLine("\n=== Summarize Text ===");
            Console.WriteLine("Enter your paragraph (end input with an empty line):");
            var text = ReadMultilineInput();
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("No text provided. Returning to menu.");
                return;
            }

            Console.WriteLine("\nGenerating summary...\n");
            var summary = await ai.SummarizeTextAsync(text);
            Console.WriteLine("--- Summary ---\n");
            Console.WriteLine(summary);
        }

        // Handle the Generate MCQs menu option
        private static async Task HandleGenerateMCQs(AIService ai)
        {
            Console.WriteLine("\n=== Generate MCQs ===");
            Console.WriteLine("Enter source text (end input with an empty line):");
            var text = ReadMultilineInput();
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("No text provided. Returning to menu.");
                return;
            }

            Console.Write("How many MCQs would you like (minimum 3): ");
            var countInput = Console.ReadLine();
            int count = 3;
            if (!int.TryParse(countInput, out count) || count < 3)
            {
                count = 3;
            }

            Console.WriteLine("\nGenerating MCQs...\n");
            var mcqs = await ai.GenerateMCQsAsync(text, count);

            if (mcqs == null || mcqs.Count == 0)
            {
                Console.WriteLine("No MCQs generated.");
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
                Console.WriteLine($"   Correct Answer: {mcq.CorrectOption}\n");
                idx++;
            }
        }

        // Handle the Generate Short Questions menu option
        private static async Task HandleShortQuestions(AIService ai)
        {
            Console.WriteLine("\n=== Generate Short Questions ===");
            Console.WriteLine("Enter source text (end input with an empty line):");
            var text = ReadMultilineInput();
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("No text provided. Returning to menu.");
                return;
            }

            Console.WriteLine("\nGenerating short questions...\n");
            var questions = await ai.GenerateShortQuestionsAsync(text, 3, 5);

            if (questions == null || questions.Count == 0)
            {
                Console.WriteLine("No questions generated.");
                return;
            }

            int i = 1;
            foreach (var q in questions)
            {
                Console.WriteLine($"{i}. {q}\n");
                i++;
            }
        }

        // Read multiple lines until the user inputs an empty line
        private static string ReadMultilineInput()
        {
            var lines = new System.Collections.Generic.List<string>();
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
