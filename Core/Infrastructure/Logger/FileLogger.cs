using NLog;
using NLog.Config;

namespace SeleniumTests.Core.Infrastructure.Logger
{
    public static class FileLogger
    {
        private static readonly ILogger Logger;

        private static readonly string path = Path.Combine("Core", "Infrastructure", "Logger", "nlogconfig.xml");

        private static string MessageFormatting(string message, string level)
        {
            return $"{DateTime.Now:dd-MM-yyyy-HH-mm-ss} [{level.ToUpper()}] : {message}";
        }

        static FileLogger()
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), path);
            LogManager.Configuration = new XmlLoggingConfiguration(fullPath);
            Logger = LogManager.GetCurrentClassLogger();
        }

        public static void Info(string message)
        {
            message = MessageFormatting(message, "info");
            Logger.Info(message);
        }

        public static void Warn(string message)
        {
            message = MessageFormatting(message, "warn");
            Logger.Warn(message);
        }

        public static void Error(string message)
        {
            message = MessageFormatting(message, "error");
            Logger.Error(message);
        }

        public static void Fatal(string message)
        {
            var messageForLog = MessageFormatting(message, "fatal");
            Logger.Fatal(messageForLog);

            throw new InvalidOperationException(messageForLog);
        }

        public static void Test(string message)
        {
            message = MessageFormatting(message, "test");
            Logger.Trace(message);
        }

        public static void Divide()
        {
            for (int i = 0; i < 3; i++)
                Logger.Trace(string.Empty);
        }
    }
}
