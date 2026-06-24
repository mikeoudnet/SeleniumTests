using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Demoqa.Data;
using SeleniumTests.Demoqa.Pages;
using SeleniumTests.Demoqa.Pages.Elements;

namespace SeleniumTests.Demoqa.Tests
{
    class TablesReadingTest : BaseTest
    {
        private static IEnumerable<int> GetTestsIndexes()
        {
            int count = TestDataReader.TestData.Users.Count();
            for (int i = 0; i < count; i++)
                yield return i;
        }

        [Test]
        [TestCaseSource(nameof(GetTestsIndexes))]
        [Order(3)]
        public void Test(int index)
        {
            var homePage = new HomePage();
            var sidePanel = new SidePanelPage();
            var tablesPage = new TablesPage();
            var addUserPage = new AddUserPage();

            FileLogger.Test($"It is starting to execute 3-rd test-case");

            FileLogger.Test("Opening home page");
            Assert.That(homePage.IsOpen(), Is.True,
                "Home page could not be opened");

            FileLogger.Test("Opening web tables page");
            homePage.ElementsButtonClick();
            sidePanel.WebTablesButtonClick();
            Assert.That(tablesPage.IsOpen(), Is.True,
                "Web tables page could not be opened");

            FileLogger.Test("Pressing 'Add' button");
            tablesPage.AddButtonClick();
            Assert.That(addUserPage.IsOpen(), Is.True,
                "Registration form could not be opened");

            FileLogger.Test("Entering test data in appropriate inputs");
            addUserPage.FillData(TestDataReader.TestData.Users[index]);
            addUserPage.SubmitButtonClick();
            Assert.That(
                tablesPage.IsOpen(), Is.True,
                "Registration form could not be closed");
            Assert.That(
                tablesPage.IsUserExist(TestDataReader.TestData.Users[index]), Is.True,
                "Added user does not be found in the table");

            FileLogger.Test("Pressing 'Delete' button for last added user");
            int priorSize = tablesPage.GetTableSize();
            tablesPage.RemoveTestUser(TestDataReader.TestData.Users[index]);
            int currentSize = tablesPage.GetTableSize();
            Assert.That(
                priorSize, Is.GreaterThan(currentSize),
                "Table size stayed same or became bigger");
            Assert.That(tablesPage.IsUserExist(TestDataReader.TestData.Users[index]), Is.False,
                "User was not removed");

            FileLogger.Test("3-rd test case is finished");
        }
    }
}
