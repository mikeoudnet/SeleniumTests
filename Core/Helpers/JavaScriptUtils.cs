using OpenQA.Selenium;
using SeleniumTests.Core.Managers;

namespace SeleniumTests.Core.Helpers
{
    public static class JavaScriptUtils
    {
        public static void Click(By locator)
        {
            var element = WaitHelper.IsExist(locator);

            ((IJavaScriptExecutor)DriverManager.GetDriver())
                .ExecuteScript("arguments[0].click();", element);
        }

        public static void ScrollTo(By locator)
        {
            var element = WaitHelper.IsExist(locator);

            ((IJavaScriptExecutor)DriverManager.GetDriver())
                .ExecuteScript("arguments[0].scrollIntoView(true);", element);
        }

        public static bool GetPageLoadState()
        {
            var state = ((IJavaScriptExecutor)DriverManager.GetDriver())
                .ExecuteScript("return document.readyState;").ToString();
            var expectedState = "complete";

            bool query;
            try
            {
                query = ((IJavaScriptExecutor)DriverManager.GetDriver())
                    .ExecuteScript("return jQuery?.active ?? 0;").ToString() == "0";
            }
            catch
            {
                query = true;
            }

            return state == expectedState && query;
        }
    }
}
