using SeleniumTests.Core.Helpers;
using SeleniumTests.Core.Managers;

namespace SeleniumTests.Demoqa.Pages.Elements
{
    public class SamplePage : BasePage
    {
        private const string _uniqueLocator = "//*[contains(text(), 'This is a sample page')]";

        public SamplePage(string locator = _uniqueLocator) : base(locator) { }

        public void SwitchToPreviousTab() => TabsUtils.SwitchToFirst();
        public void CloseTab() => DriverManager.GetDriver().Close();
    }
}
