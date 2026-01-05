using log4net;
using log4net.Config;

namespace LogSaver
{
    /// <summary>
    /// File Appender Handler implemented as Singleton to gather all logs in single file from application
    /// </summary>
    public class FileAppenderHandler
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(FileAppenderHandler));
        private static string LoggerLocation = "LogSaver\\LoggerConfig.xml";

        private static readonly Lazy<FileAppenderHandler> lazy
        = new Lazy<FileAppenderHandler>(() => new FileAppenderHandler() );

        /// <summary>
        /// Get FileAppender Instance
        /// </summary>
        public static FileAppenderHandler Instance => lazy.Value;

        /// <summary>
        /// File Appender Handler
        /// </summary>
        private FileAppenderHandler()
        {
            string rootFileLocation = Path.GetFullPath(Path.Combine(Environment.CurrentDirectory, @"..\..\..\..\"));
            string loggerLocation = Path.Combine(rootFileLocation, LoggerLocation);
            XmlConfigurator.Configure(new FileInfo(loggerLocation));
        }

        /// <summary>
        /// Log simple message in white color to commandline and full information to log file
        /// </summary>
        /// <param name="message">Message to show&save</param>
        public static void LogInfo(string message) { _log.InfoFormat(message); }

        /// <summary>
        /// Get user input data
        /// </summary>
        /// <returns>Users input</returns>
        public static string GetInfo()
        {
            var userInputValue = Console.ReadLine();
            _log.InfoFormat($"Inserted value is: {userInputValue}");
            return userInputValue ?? "";
        }

        /// <summary>
        /// Get user input value
        /// </summary>
        /// <returns>Users input</returns>
        public static int GetValue()
        {
            var userInputValue = Console.ReadLine();
            _log.InfoFormat($"Inserted value is: {userInputValue}");
            return Convert.ToInt32(userInputValue);
        }

        /// <summary>
        /// Log warning message in yellow color to commandline and full information to log file
        /// </summary>
        /// <param name="message">Message to show&save</param>
        public static void LogWarning(string message) { _log.Warn(message); }

        /// <summary>
        /// Log error message in red color to commandline and full information to log file
        /// </summary>
        /// <param name="message">Message to show&save</param>
        public void LogError(string message) { _log.Error(message); }

        /// <summary>
        /// Log fatal message in dark red color to commandline and full information to log file
        /// </summary>
        /// <param name="message">Message to show&save</param>
        public void LogFatal(string message) { _log.Fatal(message);  }
    }
}
