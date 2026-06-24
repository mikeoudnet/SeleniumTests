using SeleniumTests.Core.Helpers;
using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Core.Managers;

namespace SeleniumTests.Core.Elements
{
    public class Button : Element
    {
        public Button(string locator, string name) : base(locator, name) { }

        public void NavigateClick()
        {
            Click();
            WaitHelper.IsPageLoaded();
            FileLogger.Info($"Redirection to link '{DriverManager.GetDriver().Url}'");
        }
    }
}
