using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Core.Models.Config;
using System.Text.Json;

namespace SeleniumTests.Core.Infrastructure.Data
{
    public class ConfigDataReader
    {   
        private static readonly string path = Path.Combine("Core", "Infrastructure", "Data", "config.json");

        static ConfigDataReader()
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), path);
            ConfigData = JsonSerializer.Deserialize<ConfigData>(File.ReadAllText(fullPath));

            if (ConfigData == null)
                FileLogger.Fatal("Configurations file is empty or cause something error else");

            FileLogger.Info("Configuration data connection is set");
        }

        public static ConfigData ConfigData { get; private set; }
    }
}
