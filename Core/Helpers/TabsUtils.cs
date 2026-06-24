using OpenQA.Selenium;
using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Core.Managers;

namespace SeleniumTests.Core.Helpers
{
    public static class TabsUtils
    {
        public static void SwitchToFirst()
        {
            FileLogger.Info("Switching to first tab");

            DriverManager.GetDriver().SwitchTo().Window(DriverManager.GetDriver().WindowHandles.First());
            WaitHelper.IsPageLoaded();
        }

        public static void SwitchToLast()
        {
            FileLogger.Info("Switching to last opened tab");

            DriverManager.GetDriver().SwitchTo().Window(DriverManager.GetDriver().WindowHandles.Last());
            WaitHelper.IsPageLoaded();
        }

        public static void SwitchToNext()
        {
            var tabs = DriverManager.GetDriver().WindowHandles;
            var index = tabs.IndexOf(DriverManager.GetDriver().CurrentWindowHandle);

            FileLogger.Info("Switching to next tab");
            DriverManager.GetDriver().SwitchTo().Window(DriverManager.GetDriver().WindowHandles[(index + 1) % tabs.Count()]);
            WaitHelper.IsPageLoaded();
        }
        public static void SwitchToPrevious()
        {
            var tabs = DriverManager.GetDriver().WindowHandles;
            var index = tabs.IndexOf(DriverManager.GetDriver().CurrentWindowHandle);

            FileLogger.Info("Switching to previous tab");
            DriverManager.GetDriver().SwitchTo().Window(DriverManager.GetDriver().WindowHandles[(index - 1 + tabs.Count()) % tabs.Count()]);
            WaitHelper.IsPageLoaded();
        }
    }
}
