using OpenQA.Selenium;
using SeleniumTests.Core.Elements;
using SeleniumTests.Core.Helpers;
using SeleniumTests.Demoqa.Models;

namespace SeleniumTests.Demoqa.Extensions
{
    public class UsersTable : Table
    {
        public UsersTable(string locator, string name) : base(locator, name) { }

        public override List<User> GetRows()
        {
            var result = new List<User>();            

            var rowsLocator = By.XPath($"{XPathToString(_locator)}//tbody//tr");
            var rowsCount = WaitHelper.AreVisible(rowsLocator).Count();
            for (int a = 1; a <= rowsCount; a++)
            {
                var user = new User();
                var beginLocator = $"{XPathToString(rowsLocator)}[{a}]";

                user.FirstName = WaitHelper.IsExist(By.XPath($"{beginLocator}//td[1]")).Text;
                user.LastName = WaitHelper.IsExist(By.XPath($"{beginLocator}//td[2]")).Text;
                user.Age = int.Parse(WaitHelper.IsExist(By.XPath($"{beginLocator}//td[3]")).Text);
                user.Email = WaitHelper.IsExist(By.XPath($"{beginLocator}//td[4]")).Text;
                user.Salary = int.Parse(WaitHelper.IsExist(By.XPath($"{beginLocator}//td[5]")).Text);
                user.Department = WaitHelper.IsExist(By.XPath($"{beginLocator}//td[6]")).Text;

                result.Add(user);
            }

            return result;
        }
    }
}
