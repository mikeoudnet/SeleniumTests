using SeleniumTests.Core.Elements;

namespace SeleniumTests.Demoqa.Pages
{
    public class SidePanelPage : BasePage
    {
        private readonly Button _alertsButton = new Button("//a[@href='/alerts']", "Alerts button");
        private readonly Button _nestedFramesButton = new Button("//a[@href='/nestedframes']", "Nested frames button");
        private readonly Button _framesButton = new Button("//a[@href='/frames']", "Frames button");
        private readonly Button _windowsButton = new Button("//a[@href='/browser-windows']", "Windows button");
        private readonly Button _webTablesButton = new Button("//a[@href='/webtables']", "Web tables button");
        private readonly Button _linksButton = new Button("//a[@href='/links']", "Links button");

        private const string _uniqueLocator = "//*[@class='left-panel']";

        private void Expand(string groupName)
        {
            var groupLocator = $"//*[@class='left-pannel']//*[text()='{groupName}']/ancestor::*[3]";
            var ifShown = "//*[contains(@class, 'show')]";

            var groupButton = new Button($"{groupLocator}{ifShown}", $"{groupName} expanded group button");
            if (!groupButton.IsExist())
            {
                var openingButton = new Button(groupLocator, $"{groupName} collapsed group button");
                openingButton.Click();
            }
        }

        public SidePanelPage(string locator = _uniqueLocator) : base(locator) { }

        public void AlertsButtonClick()
        {
            Expand("Alerts, Frame & Windows");
            _alertsButton.NavigateClick();
        }

        public void NestedFramesButtonClick()
        {
            Expand("Alerts, Frame & Windows");
            _nestedFramesButton.NavigateClick();
        }

        public void FramesButtonClick()
        {
            Expand("Alerts, Frame & Windows");
            _framesButton.NavigateClick();
        }

        public void BrowserWindowsButtonClick()
        {
            Expand("Alerts, Frame & Windows");
            _windowsButton.NavigateClick();
        }

        public void WebTablesButtonClick()
        {
            Expand("Elements");
            _webTablesButton.NavigateClick();
        }

        public void LinksButtonClick()
        {
            Expand("Elements");
            _linksButton.NavigateClick();
        }
    }
}
