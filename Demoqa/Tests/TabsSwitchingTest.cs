using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Demoqa.Pages;
using SeleniumTests.Demoqa.Pages.Elements;

namespace SeleniumTests.Demoqa.Tests
{
    public class TabsSwitchingTest : BaseTest
    {
        [Test]
        [Order(4)]
        public void Test()
        {
            var homePage = new HomePage();
            var sidePanel = new SidePanelPage();
            var windowsPage = new WindowsPage();
            var linksPage = new LinksPage();
            var samplePage = new SamplePage();

            FileLogger.Test($"It is starting to execute 4-rd test-case");

            FileLogger.Test("Opening home page");
            Assert.That(homePage.IsOpen(), Is.True,
                "Home page could not be opened");

            FileLogger.Test("Browser windows page opening");
            homePage.AfwButtonClick();
            sidePanel.BrowserWindowsButtonClick();
            Assert.That(windowsPage.IsOpen(), Is.True,
                "Browser windows page could not be opened");

            FileLogger.Test("Pressing 'New tab' button");
            windowsPage.NewTabButtonClick();
            windowsPage.SwitchToNewTab();
            Assert.That(samplePage.IsOpen(), Is.True,
                "Sample page could not be opened");

            FileLogger.Test("Closing cureent tab");
            samplePage.CloseTab();
            samplePage.SwitchToPreviousTab();
            Assert.That(
                windowsPage.IsOpen(), Is.True,
                "Browser windows page could not be opened");

            FileLogger.Test("Opening links page");
            sidePanel.LinksButtonClick();
            Assert.That(linksPage.IsOpen(), Is.True,
                "Links page could not be opened");

            FileLogger.Test("Pressing 'Home' link");
            linksPage.HomeButtonClick();
            linksPage.SwitchToNextTab();
            Assert.That(homePage.IsOpen(), Is.True,
                "Home page could not be opened");

            FileLogger.Test("Switching to previous tab");
            homePage.SwitchToPreviousTab();
            Assert.That(linksPage.IsOpen(), Is.True,
                "Links page could not be opened");

            FileLogger.Test("4-rd test case is finished");
        }
    }
}
