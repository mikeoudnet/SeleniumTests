using OpenQA.Selenium;
using SeleniumTests.Core.Helpers;
using SeleniumTests.Core.Infrastructure.Logger;

namespace SeleniumTests.Core.Elements
{
    public abstract class Element
    {        
        protected readonly By _locator;
        protected readonly string _name;

        protected string XPathToString(By locator) 
        {
            var locatorStr = locator.ToString();
            var index = locatorStr.IndexOf(": ") + 2;
            return locatorStr[index..];
        }

        public Element(string locator, string name)
        {            
            _locator = By.XPath(locator);
            _name = name;
        }
        
        public bool IsExist()
        {
            FileLogger.Info($"Checking of '{_name}' existing");

            if (WaitHelper.IsExist(_locator) != null)
            {
                FileLogger.Info("Element is found");

                return true;
            }
            else
            {
                FileLogger.Warn("Element was not found");

                return false;
            }
        }

        public bool IsUnique()
        {
            FileLogger.Info($"Looking for single '{_name}' in page");

            return WaitHelper.AreVisible(_locator).Count() == 1;
        }

        public string GetText()
        {
            FileLogger.Info($"Trying to get text from '{_name}'");

            var text = WaitHelper.IsExist(_locator).GetAttribute("textContent");
            FileLogger.Info($"It was read '{text}'");

            return text;
        }

        public void Click()
        {
            try
            {
                FileLogger.Info($"Trying to click an element '{_name}'");

                WaitHelper.IsClickable(_locator).Click();
            }
            catch (ElementClickInterceptedException)
            {
                FileLogger.Warn("Button is not clickable by unknown reason");

                JsClick();
            }
        }

        public void JsClick()
        {
            FileLogger.Info($"Trying to click an JS-element '{_name}'");

            JavaScriptUtils.ScrollTo(_locator);
            JavaScriptUtils.Click(_locator);
        }
    }
}
