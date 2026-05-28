using System;
using System.IO;
using static Program;

namespace DOS
{
    public static class Logger
    {
        private static string logFilePath;


        public static void Initialize()
        {
            string logDir = "Log";
            if (!Directory.Exists(logDir))
                Directory.CreateDirectory(logDir);

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string fileName = $"serviceDos-{timestamp}.log";
            logFilePath = Path.Combine(logDir, fileName);

            File.WriteAllText(logFilePath, $"=== log {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===\r\n");
        }


        public static void Log(string message)
        {
            if (string.IsNullOrEmpty(logFilePath))
                throw new InvalidOperationException("log failed init!");
        
            

            string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
            File.AppendAllText(logFilePath, logLine + Environment.NewLine);
        }
    }
}