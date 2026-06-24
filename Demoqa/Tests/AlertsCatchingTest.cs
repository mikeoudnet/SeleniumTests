using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Demoqa.Data;
using SeleniumTests.Demoqa.Helpers;
using SeleniumTests.Demoqa.Pages;

namespace SeleniumTests.Demoqa.Tests
{
    public class AlertsCatchingTest : BaseTest
    {
        [Test]
        [Order(1)]
        public void Test()
        {
            var homePage = new HomePage();
            var sidePanel = new SidePanelPage();
            var alertsPage = new AlertsPage();

            FileLogger.Test("It is starting to execute 1-st test-case");

            FileLogger.Test("Checking of opening home page");
            Assert.That(homePage.IsOpen(), Is.True,
                "Home page could not be opened");

            FileLogger.Test("Opening alerts page");
            homePage.AfwButtonClick();
            sidePanel.AlertsButtonClick();            
            Assert.That(alertsPage.IsOpen(), Is.True,
                "Page keeping alerts could not be opened");

            FileLogger.Test("Pressing 'Click button to see alert'");
            alertsPage.ClickTestCommonAlertButton();
            var commonAlertText = alertsPage.ReadAlert();
            var expectedCommonAlertText = "You clicked a button";
            Assert.That(commonAlertText, Is.EqualTo(expectedCommonAlertText),
                "Common alert is opened, but text does not match with expected one");

            FileLogger.Test("Closing alert");
            alertsPage.KillAlertByAccept();
            Assert.That(alertsPage.IsAlertActive(), Is.False,
                "Alert could not be closed");

            FileLogger.Test("Pressing 'On button click, confirm box will appear'");
            alertsPage.ClickTestConfirmAlertButton();
            var confirmAlertText = alertsPage.ReadAlert();
            var expectedConfirmAlertText = "Do you confirm action?";
            Assert.That(confirmAlertText, Is.EqualTo(expectedConfirmAlertText),
                "Confirm alert is not opened or the text does not match with expected one");

            FileLogger.Test("Closing alert and checking of confirm text matching");
            alertsPage.KillAlertByAccept();
            var confirmText = alertsPage.GetConfirmResultText();
            var expectedConfirmText = "You selected Ok";
            Assert.That(confirmText, Is.EqualTo(expectedConfirmText),
                "Confirm alert could not be closed or the messages are not match");

            FileLogger.Test("Pressing 'On button click, prompt box will appear'");
            alertsPage.ClickTestPromptAlertButton();
            var promptAlertText = alertsPage.ReadAlert();
            var expectedPromptAlertText = "Please enter your name";
            Assert.That(promptAlertText, Is.EqualTo(expectedPromptAlertText),
                "Prompt alert is not opened or the text does not match with expected one");

            FileLogger.Test("Entering generated text and its checking");
            var randLine = Generator.Line(TestDataReader.TestData.TestLineLength);
            alertsPage.FillAlertByText(randLine);
            bool isPromptResultCorrect = alertsPage.GetPromptResult().Contains(randLine);
            Assert.That(
                isPromptResultCorrect, Is.True,
                "Text does not match with expected one");

            FileLogger.Test("1-st test case is finished");
        }
    }
}
