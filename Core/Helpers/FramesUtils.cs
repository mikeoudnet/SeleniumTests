using OpenQA.Selenium;
using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Core.Managers;

namespace SeleniumTests.Core.Helpers
{
    public static class FramesUtils
    {
        public static void SwitchTo(string locator, string name)
        {
            FileLogger.Info($"Switching to frame '{name}'");
            WaitHelper.DoFrameActive(By.XPath(locator));
            WaitHelper.IsPageLoaded();
        }
        public static void SwitchToParent()
        {
            FileLogger.Info("Switching from frame to parent content");
            DriverManager.GetDriver().SwitchTo().DefaultContent();
            WaitHelper.IsPageLoaded();
        }
    }
}
