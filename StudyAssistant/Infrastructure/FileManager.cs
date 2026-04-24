using StudyAssistant.Interfaces;
using System;
using System.IO;

namespace StudyAssistant.Infrastructure
{
    /// <summary>
    /// Simple file manager to save and load content.
    /// </summary>
    public class FileManager : IFileManager
    {
        #region Fields
        private readonly string _outDir;
        #endregion

        #region Constructor
        public FileManager()
        {
            _outDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "output");
            if (!Directory.Exists(_outDir)) Directory.CreateDirectory(_outDir);
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Save content to a file. If append true, append; otherwise overwrite.
        /// </summary>
        public void SaveToFile(string content, string path, bool append = false)
        {
            try
            {
                var full = Path.IsPathRooted(path) ? path : Path.Combine(_outDir, path);
                var header = $"Saved: {DateTime.UtcNow:O}{Environment.NewLine}";
                if (append && File.Exists(full))
                {
                    File.AppendAllText(full, header + content + Environment.NewLine);
                }
                else
                {
                    File.WriteAllText(full, header + content + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                throw new IOException("Failed to save file", ex);
            }
        }

        /// <summary>
        /// Load content from file path.
        /// </summary>
        public string LoadFromFile(string path)
        {
            try
            {
                var full = Path.IsPathRooted(path) ? path : Path.Combine(_outDir, path);
                if (!File.Exists(full)) throw new FileNotFoundException("File not found", full);
                return File.ReadAllText(full);
            }
            catch (FileNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new IOException("Failed to load file", ex);
            }
        }
        #endregion
    }
}
