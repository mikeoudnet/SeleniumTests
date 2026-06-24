using SeleniumTests.Core.Elements;
using SeleniumTests.Demoqa.Data;
using SeleniumTests.Demoqa.Extensions;
using SeleniumTests.Demoqa.Models;

namespace SeleniumTests.Demoqa.Pages.Elements
{
    public class TablesPage : BasePage
    {
        private readonly UsersTable _usersTable = new UsersTable("//table", "Users table");
        private readonly Button _addUserButton = new Button("//button[@id='addNewRecordButton']", "Add user button");        

        private const string _uniqueLocator = "//*[@class='container-fluid']//*[text()='Web Tables']";

        public TablesPage(string locator = _uniqueLocator) : base(locator) { }

        public void AddButtonClick() => _addUserButton.NavigateClick();

        public bool IsUserExist(User user) => _usersTable.GetRows().Any(el => el == user);

        public int GetTableSize() => _usersTable.GetRows().Count();

        public void RemoveTestUser(User user)
        {
            var index = _usersTable.GetRows().FindIndex(el => el == user);
            var _removeButton = new Button($"//*[@id='delete-record-{index + 1}']", $"Delete user button");
            _removeButton.Click();
        }
    }
}
