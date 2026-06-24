using SeleniumTests.Core.Elements;
using SeleniumTests.Core.Infrastructure.Logger;

namespace SeleniumTests.Demoqa.Pages
{
    public abstract class BasePage
    {
        protected Label _unique;

        public BasePage(string locator)
        {
            _unique = new Label(locator, "Unique element");
        }

        public bool IsOpen() => _unique.IsUnique();
    }
}
