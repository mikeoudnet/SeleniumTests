using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using SeleniumTests.Core.Infrastructure.Data;
using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Core.Managers;

namespace SeleniumTests.Core.Helpers
{
    public static class WaitHelper
    {
        private static TimeSpan _defaultTimeout => TimeSpan.FromSeconds((int)(ConfigDataReader.ConfigData.Timeouts.Explicit ?? 0));

        public static IWebElement IsExist(By locator)
        {
            try
            {
                var wait = new WebDriverWait(DriverManager.GetDriver(), _defaultTimeout);
                return wait.Until(ExpectedConditions.ElementExists(locator));
            }            
            catch (WebDriverTimeoutException)
            {
                FileLogger.Error("Element was not find in the page");
                return null;
            }
        }

        public static IWebElement IsVisible(By locator)
        {
            try
            {
                var wait = new WebDriverWait(DriverManager.GetDriver(), _defaultTimeout);
                return wait.Until(ExpectedConditions.ElementIsVisible(locator));
            }
            catch (WebDriverTimeoutException)
            {
                FileLogger.Error("Element was not find in the page");
                return null;
            }
        }

        public static List<IWebElement> AreVisible(By locator)
        {
            try
            {
                var wait = new WebDriverWait(DriverManager.GetDriver(), _defaultTimeout);
                return wait.Until(ExpectedConditions.VisibilityOfAllElementsLocatedBy(locator)).ToList();
            }
            catch (WebDriverTimeoutException)
            {
                FileLogger.Error("Element was not find in the page");
                return new List<IWebElement>();
            }
        }

        public static IWebElement IsClickable(By locator)
        {
            try
            {
                var wait = new WebDriverWait(DriverManager.GetDriver(), _defaultTimeout);
                return wait.Until(ExpectedConditions.ElementToBeClickable(locator));
            }
            catch (WebDriverTimeoutException)
            {
                FileLogger.Error("Element was not find in the page");
                return null;
            }
        }

        public static void DoFrameActive(By locator)
        {
            try
            {
                var wait = new WebDriverWait(DriverManager.GetDriver(), _defaultTimeout);
                wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(locator));                
            }
            catch (WebDriverTimeoutException)
            {
                FileLogger.Error("Element was not find in the page");
            }
        }

        public static void IsPageLoaded()
        {
            var wait = new WebDriverWait(DriverManager.GetDriver(), _defaultTimeout);
            wait.Until(driver => JavaScriptUtils.GetPageLoadState());
        }
    }
}
