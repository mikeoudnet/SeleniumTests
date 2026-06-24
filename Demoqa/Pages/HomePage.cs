using SeleniumTests.Core.Elements;
using SeleniumTests.Core.Helpers;
using SeleniumTests.Demoqa.Pages.Elements;

namespace SeleniumTests.Demoqa.Pages
{
    public class HomePage : BasePage
    {
        private readonly Button _afwButton = new Button("//a[@href='/alertsWindows']", "Alerts, frames & windows button");
        private readonly Button _elementsButton = new Button("//a[@href='/elements']", "Elements button");

        private const string _uniqueLocator = "//img[@class='banner-image']";

        public HomePage(string locator = _uniqueLocator) : base(locator) { }

        public void AfwButtonClick() => _afwButton.NavigateClick();
        public void ElementsButtonClick() => _elementsButton.NavigateClick();

        public void SwitchToPreviousTab() => TabsUtils.SwitchToPrevious();
    }
}
