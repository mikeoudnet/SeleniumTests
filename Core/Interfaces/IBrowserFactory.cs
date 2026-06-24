using OpenQA.Selenium;

namespace SeleniumTests.Core.Interfaces
{
    public interface IBrowserFactory
    {
        IWebDriver CreateDriver();
    }
}
