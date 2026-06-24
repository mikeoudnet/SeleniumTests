using OpenQA.Selenium;
using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Core.Managers;

namespace SeleniumTests.Core.Helpers
{
    public static class AlertsUtils
    {
        public static bool IsAlertPresent()
        {
            try
            {
                FileLogger.Info("Checking of active alert on screen");

                DriverManager.GetDriver().SwitchTo().Alert();
                return true;
            }
            catch (NoAlertPresentException)
            {
                FileLogger.Warn("Failing to try switch the driver to alerts mode");

                return false;
            }
        }

        public static string? GetText()
        {
            FileLogger.Info("Switching to alert for text reading");

            var alert = DriverManager.GetDriver().SwitchTo().Alert();
            var text = alert.Text;
            FileLogger.Info($"Text in the alert: '{text}'");

            return text;
        }

        public static void PressAlertButtonAccept()
        {
            FileLogger.Info("Switching to alert");

            DriverManager.GetDriver().SwitchTo().Alert().Accept();
            FileLogger.Info("Alert is closed by Accept button");
        }

        public static void TypeTextToAlert(string text)
        {
            FileLogger.Info("Switching to alert");

            var alert = DriverManager.GetDriver().SwitchTo().Alert();
            alert.SendKeys(text);
            alert.Accept();
            FileLogger.Info($"Alert got text '{text}' and was closed by Accept button");
        }

    }
}
