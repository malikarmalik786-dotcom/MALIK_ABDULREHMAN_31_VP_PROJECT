using StudyAssistant.Infrastructure;
using StudyAssistant.Presentation;
using StudyAssistant.Services;
using StudyAssistant.Interfaces;
using System;

namespace StudyAssistant
{
    /// <summary>
    /// Application entry point that wires dependencies and starts the UI.
    /// </summary>
    public static class Program
    {
        #region Public Methods
        /// <summary>
        /// Main method with top-level exception handling and manual DI.
        /// </summary>
        public static void Main(string[] args)
        {
            ILogger logger = Logger.Instance;
            try
            {
                // Manual DI
                ITextProcessor textProcessor = new TextProcessor();
                IAIService aiService = new AIService(textProcessor);
                ISessionService sessionService = new SessionService();
                IFileManager fileManager = new FileManager();

                var menuManager = new MenuManager(textProcessor, aiService, sessionService, logger);
                var ui = new ConsoleUI(menuManager, logger);

                ui.Run();
            }
            catch (Exception ex)
            {
                logger.LogError("Fatal application error", ex);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("A fatal error occurred. Check logs for details.");
                Console.ResetColor();
            }
        }
        #endregion
    }
}
