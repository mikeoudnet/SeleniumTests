using SeleniumTests.Core.Helpers;
using SeleniumTests.Core.Infrastructure.Logger;

namespace SeleniumTests.Core.Elements
{
    public class Input : Element
    {
        public Input(string locator, string name) : base(locator, name) { }

        public void TypeText(string text)
        {
            if (text == null)
                FileLogger.Fatal("Text for inputting is not recognized");

            FileLogger.Info($"Trying to type '{text}' to Input-element '{_name}'");

            var element = WaitHelper.IsVisible(_locator);
            element.SendKeys(text);
        }
        public void ClearAndTypeText(string text)
        {
            var element = WaitHelper.IsVisible(_locator);
            element.Clear();
            this.TypeText(text);
        }
    }
}
