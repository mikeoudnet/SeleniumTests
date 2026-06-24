using SeleniumTests.Core.Elements;
using SeleniumTests.Core.Helpers;

namespace SeleniumTests.Demoqa.Pages
{
    public class AlertsPage : BasePage
    {        

        private readonly Button _testCommonAlertButton = new Button("//button[@id='alertButton']", "Button with common alert");
        private readonly Button _testConfirmAlertButton = new Button("//button[@id='confirmButton']", "Button with confirm alert");
        private readonly Button _testPromptAlertButton = new Button("//button[@id='promtButton']", "Button with prompt alert");

        private readonly Label _confirmText = new Label("//*[@id='confirmResult']", "Confirm text");
        private readonly Label _promptText = new Label("//*[@id='promptResult']", "Prompt text");

        private const string _uniqueLocator = "//*[@id='javascriptAlertsWrapper']//*[text()='Alerts']";

        public AlertsPage(string locator = _uniqueLocator) : base(locator) { }

        public void ClickTestCommonAlertButton() => _testCommonAlertButton.Click();
        public void ClickTestConfirmAlertButton() => _testConfirmAlertButton.Click();
        public void ClickTestPromptAlertButton() => _testPromptAlertButton.Click();

        public bool IsAlertActive() => AlertsUtils.IsAlertPresent();
        public string ReadAlert() => AlertsUtils.GetText();
        public void KillAlertByAccept() => AlertsUtils.PressAlertButtonAccept();
        public void FillAlertByText(string text) => AlertsUtils.TypeTextToAlert(text);

        public string GetConfirmResultText() => _confirmText.GetText();
        public string GetPromptResult() => _promptText.GetText();        
    }
}
