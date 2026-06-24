using SeleniumTests.Core.Elements;
using SeleniumTests.Core.Helpers;

namespace SeleniumTests.Demoqa.Pages.Elements
{
    public class LinksPage : BasePage
    {
        private readonly Button _homeButton = new Button("//a[@id='simpleLink']", "Home button");

        private const string _uniqueLocator = "//*[@id='linkWrapper']";

        public LinksPage(string locator = _uniqueLocator) : base(locator) { }

        public void HomeButtonClick() => _homeButton.Click();
        public void SwitchToNextTab() => TabsUtils.SwitchToNext();
    }
}
