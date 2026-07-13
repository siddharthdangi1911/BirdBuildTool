using BirdBuildTool.Core.Common;
using System.Collections.Generic;

namespace BirdBuildTool.Core.Common
{
    public static class Logger
    {
        // Change this if you want to hide Debug messages by default
        public static LogLevel MinimumLevel { get; set; } = LogLevel.INFO;
        public static void Log(LogLevel level, string message)
        {
            if (level < MinimumLevel) return;
            ConsoleColor originalColor = Console.ForegroundColor;
            // Pick a color based on severity
            switch (level)
            {
                case LogLevel.DEBUG:
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    break;
                case LogLevel.INFO:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case LogLevel.WARNING:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case LogLevel.ERROR:
                case LogLevel.FATAL:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }
            // Print the message
            string prefix = level == LogLevel.INFO ? "" : $"[{level.ToString().ToUpper()}] ";
            Console.WriteLine($"{prefix}{message}");
            // Restore the original terminal color
            Console.ForegroundColor = originalColor;
        }
        // Helper methods for convenience
        public static void Debug(string message) => Log(LogLevel.DEBUG, message);
        public static void Info(string message) => Log(LogLevel.INFO, message);
        public static void Warning(string message) => Log(LogLevel.WARNING, message);
        public static void Error(string message) => Log(LogLevel.ERROR, message);
        public static void Fatal(string message) => Log(LogLevel.FATAL, message);
    }
}
