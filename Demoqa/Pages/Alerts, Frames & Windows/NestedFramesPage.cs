using SeleniumTests.Core.Elements;
using SeleniumTests.Core.Helpers;

namespace SeleniumTests.Demoqa.Pages
{
    public class NestedFramesPage : BasePage
    {
        private readonly Label _all = new Label("//body", "Body of frame");

        private const string _framePath = "//iframe[@id='frame1']";
        private const string _nestedFramePath = "//iframe[@srcdoc='<p>Child Iframe</p>']";

        private const string _uniqueLocator = "//*[@id='framesWrapper']";

        public NestedFramesPage(string locator = _uniqueLocator) : base(locator) { }

        public string GetChildFrameText()
        {
            FramesUtils.SwitchTo(_framePath, "Common frame");
            FramesUtils.SwitchTo(_nestedFramePath, "Nested frame");
            var text = _all.GetText();
            FramesUtils.SwitchToParent();
            FramesUtils.SwitchToParent();

            return text;
        }
        public string GetParentFrameText()
        {
            FramesUtils.SwitchTo(_framePath, "Common frame");
            var text = _all.GetText();
            FramesUtils.SwitchToParent();

            return text;
        }
    }
}
