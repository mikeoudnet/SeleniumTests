using SeleniumTests.Core.Infrastructure.Logger;
using System.Text;

namespace SeleniumTests.Demoqa.Helpers
{
    public static class Generator
    {
        private static readonly Random _rand = new Random();

        private const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        public static string Line(int count)
        {
            var result = new StringBuilder(count);
            for (int i = 0; i < count; i++)
                result.Append(chars[_rand.Next(chars.Length)]);

            var resultStr = result.ToString();
            FileLogger.Info($"Generated line equals {resultStr}");
            return resultStr;
        }
    }
}
