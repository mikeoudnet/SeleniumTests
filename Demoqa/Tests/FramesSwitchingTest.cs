using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Demoqa.Pages;

namespace SeleniumTests.Demoqa.Tests
{
    public class FramesSwitchingTest : BaseTest
    {
        [Test]
        [Order(2)]
        public void Test()
        {
            var homePage = new HomePage();
            var sidePanel = new SidePanelPage();
            var nestedFramesPage = new NestedFramesPage();
            var framesPage = new FramesPage();

            FileLogger.Test("It is starting to execute 2-nd test-case");

            FileLogger.Test("Checking of opening home page");
            Assert.That(homePage.IsOpen(), Is.True,
                "Home page could not be opened");

            FileLogger.Test("Nested frames page opening and checking of its frames");
            homePage.AfwButtonClick();
            sidePanel.NestedFramesButtonClick();
            var expectedChildFrameText = "Child Iframe";
            var expectedParentFrameText = "Parent frame";
            Assert.Multiple(() =>
            {
                Assert.That(nestedFramesPage.GetChildFrameText().Contains(expectedChildFrameText), Is.True,
                    $"Child frame text is not match with {expectedChildFrameText}");
                Assert.That(nestedFramesPage.GetParentFrameText().Contains(expectedParentFrameText), Is.True,
                    $"Parent frame text is not match with '{expectedParentFrameText}'");
            });

            FileLogger.Test("Frames page opening and checking of its frames");
            sidePanel.FramesButtonClick();
            var upperFrameText = framesPage.GetTextFromUpperFrame();
            var lowerFrameText = framesPage.GetTextFromLowerFrame();
            Assert.That(upperFrameText, Is.EqualTo(lowerFrameText),
                "Frames page could not be opened or the frames have no same text");

            FileLogger.Test("2-nd test case is finished");
        }
    }
}
