using OpenQA.Selenium;
using SeleniumTests.Core.Factories;
using SeleniumTests.Core.Infrastructure.Data;
using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Core.Interfaces;

namespace SeleniumTests.Core.Managers
{
    public static class DriverManager
    {
        private static IWebDriver _driver;

        private static IBrowserFactory GetFactory(string browser)
        {
            switch (browser)
            {
                case "chrome":
                    FileLogger.Info("It is setted browser for " + browser);
                    return new ChromeBrowserFactory();
                case "firefox":
                    FileLogger.Info("It is setted browser for " + browser);
                    return new FirefoxBrowserFactory();
                default:
                    FileLogger.Fatal(browser + " is not a browser or the browser is not supported by framework");
                    return null;
            }            
        }

        public static IWebDriver GetDriver()
        {
            if (_driver == null)
            {
                _driver = GetFactory(ConfigDataReader.ConfigData.Browser).CreateDriver();

                FileLogger.Info("Driver initializated");
            }

            return _driver;
        }
        public static void QuitDriver()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver = null;

                FileLogger.Info("Driver cleared");
            }
        }
    }
}
