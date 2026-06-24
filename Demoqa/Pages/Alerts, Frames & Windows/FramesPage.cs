using SeleniumTests.Core.Elements;
using SeleniumTests.Core.Helpers;

namespace SeleniumTests.Demoqa.Pages
{
    public class FramesPage : BasePage
    {
        private readonly Label _all = new Label("//body", "Body of frame");

        private const string _upperFramePath = "//iframe[@id='frame1']";
        private const string _lowerFramPath = "//iframe[@id='frame2']";

        private const string _uniqueLocator = "//*[@id='frame2Wrapper']";

        public FramesPage(string locator = _uniqueLocator) : base(locator) { }

        public string GetTextFromUpperFrame()
        {
            FramesUtils.SwitchTo(_upperFramePath, "Upper frame");
            var text = _all.GetText();
            FramesUtils.SwitchToParent();

            return text;
        }
        public string GetTextFromLowerFrame()
        {
            FramesUtils.SwitchTo(_lowerFramPath, "Lower frame");
            var text = _all.GetText();
            FramesUtils.SwitchToParent();

            return text;
        }
    }
}
