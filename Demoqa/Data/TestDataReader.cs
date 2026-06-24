using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Demoqa.Models.Test;
using System.Text.Json;

namespace SeleniumTests.Demoqa.Data
{
    public static class TestDataReader
    {
        private static readonly string path = Path.Combine("Demoqa", "Data", "test.json");

        static TestDataReader()
        {            
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), path);
            TestData = JsonSerializer.Deserialize<TestData>(File.ReadAllText(fullPath));

            if (TestData == null)
                FileLogger.Fatal("Test data file is empty or cause something error else");

            FileLogger.Info("Test data connection is set");
        }

        public static TestData TestData { get; private set; }
    }
}
