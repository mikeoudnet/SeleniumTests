using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumTests.Core.Infrastructure.Data;
using SeleniumTests.Core.Interfaces;

namespace SeleniumTests.Core.Factories
{
    public class ChromeBrowserFactory : IBrowserFactory
    {
        public IWebDriver CreateDriver()
        {
            var options = new ChromeOptions();
            foreach (string opt in ConfigDataReader.ConfigData.Settings.Arguments) 
            { 
                options.AddArgument(opt); 
            }
            
            IWebDriver driver = new ChromeDriver(options);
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
