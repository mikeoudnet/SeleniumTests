using SeleniumTests.Core.Elements;
using SeleniumTests.Core.Helpers;
using SeleniumTests.Core.Managers;

namespace SeleniumTests.Demoqa.Pages
{
    public class WindowsPage : BasePage
    {
        private readonly Button _newTabButton = new Button("//button[@id='tabButton']", "New tab button");

        private const string _uniqueLocator = "//*[@id='browserWindows']";

        public WindowsPage(string locator = _uniqueLocator) : base(locator) { }

        public void NewTabButtonClick() => _newTabButton.Click();                
        public void SwitchToNewTab() => TabsUtils.SwitchToLast();        

        public string GetCurrentTabUrl() => DriverManager.GetDriver().Url;
    }
}
