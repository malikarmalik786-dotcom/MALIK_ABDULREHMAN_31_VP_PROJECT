using System;

namespace StudyAssistant.Interfaces
{
    /// <summary>
    /// File management abstraction for saving and loading files.
    /// </summary>
    public interface IFileManager
    {
        /// <summary>
        /// Save content to file path. If append is true, append.
        /// </summary>
        void SaveToFile(string content, string path, bool append = false);

        /// <summary>
        /// Load content from file path.
        /// </summary>
        string LoadFromFile(string path);
    }
}
