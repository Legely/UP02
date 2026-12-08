using System;
using System.IO;

namespace MyComponents.Logging
{
    /// <summary>Простой файловый логгер: пишет события приложения в лог-файл с отметкой времени.</summary>
    public static class Logger
    {
        private static readonly object SyncRoot = new object();

        /// <summary>Путь к файлу журнала (по умолчанию — рядом с приложением).</summary>
        public static string LogFilePath { get; set; } =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.log");

        /// <summary>Записывает строку в журнал. Уровень: INFO, WARN, ERROR.</summary>
        public static void Log(string level, string message)
        {
            lock (SyncRoot)
            {
                try
                {
                    File.AppendAllText(LogFilePath,
                        string.Format("{0:yyyy-MM-dd HH:mm:ss} [{1}] {2}{3}",
                            DateTime.Now, level, message, Environment.NewLine));
                }
                catch (IOException) { /* журнал не должен ломать приложение */ }
            }
        }

        public static void Info(string message) { Log("INFO", message); }
        public static void Warn(string message) { Log("WARN", message); }
        public static void Error(string message) { Log("ERROR", message); }
    }
}
