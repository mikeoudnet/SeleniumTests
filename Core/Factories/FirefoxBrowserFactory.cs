using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using SeleniumTests.Core.Infrastructure.Data;
using SeleniumTests.Core.Interfaces;

namespace SeleniumTests.Core.Factories
{
    public class FirefoxBrowserFactory : IBrowserFactory
    {
        public IWebDriver CreateDriver()
        {
            var options = new FirefoxOptions();
            foreach (string opt in ConfigDataReader.ConfigData.Settings.Arguments)
            {
                options.AddArgument(opt);
            }

            IWebDriver driver = new FirefoxDriver(options);
            if (ConfigDataReader.ConfigData.Settings.Maximize)
                driver.Manage().Window.Maximize();

            if (ConfigDataReader.ConfigData.Timeouts.PageLoad != null)
                driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds((int)ConfigDataReader.ConfigData.Timeouts.PageLoad);
            if (ConfigDataReader.ConfigData.Timeouts.Implicit != null)
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds((int)ConfigDataReader.ConfigData.Timeouts.Implicit);

            return driver;
        }
    }
}
