using System;
using System.Collections.Generic;
using System.IO;

namespace LoggerSystemDesign
{
    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }

    public interface ILoggerTarget
    {
        void Log(string message, LogLevel level);
    }

    // Internal classes, hidden from outside the assembly
    internal class FileTarget : ILoggerTarget
    {
        private readonly string _filePath;
        private static readonly object _fileLock = new object();
        public FileTarget(string filePath)
        {
            _filePath = filePath;
        }

        public void Log(string message, LogLevel level)
        {
            string logMessage = $"[{level}] {message} {DateTime.Now}";
            lock (_fileLock)
            {
                File.AppendAllText(_filePath, logMessage + Environment.NewLine);
            }
        }
    }

    internal class ConsoleTarget : ILoggerTarget
    {
        private static readonly object _consoleLock = new object();

        public void Log(string message, LogLevel level)
        {
            string logMessage = $"[{level}] {message} {DateTime.Now}";
            lock (_consoleLock)
            {
                Console.WriteLine(logMessage);
            }
        }
    }

    public class Logger
    {
        private readonly List<ILoggerTarget> _targets = new List<ILoggerTarget>();
        public void AddTarget(ILoggerTarget target)
        {
            _targets.Add(target);
        }
        
        public void AddConsoleTarget()
        {
            AddTarget(new ConsoleTarget());
        }

        public void AddFileTarget(string filePath)
        {
            AddTarget(new FileTarget(filePath));
        }

        public void Log(string message, LogLevel level)
        {
            foreach (var target in _targets)
            {
                target.Log(message, level);
            }
        }
    }

    public class Program
    {
        static void Main78789(string[] args)
        {
         
            Logger logger = new Logger();
            // User-friendly methods
            logger.AddConsoleTarget();
            logger.AddFileTarget("log.txt");

            logger.Log("This is an info message.", LogLevel.Info);
            logger.Log("This is a warning message.", LogLevel.Warning);
            logger.Log("This is an error message.", LogLevel.Error);

        }
    }
}
