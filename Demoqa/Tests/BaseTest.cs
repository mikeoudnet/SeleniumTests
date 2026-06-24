using SeleniumTests.Core.Infrastructure.Data;
using SeleniumTests.Core.Infrastructure.Logger;
using SeleniumTests.Core.Managers;

namespace SeleniumTests.Demoqa.Tests
{
    public abstract class BaseTest
    {
        [SetUp]
        public virtual void SetUp()
        {
            DriverManager.GetDriver().Navigate().GoToUrl(ConfigDataReader.ConfigData.Urls.Home);
        }

        [TearDown]
        public virtual void TearDown()
        {            
            DriverManager.QuitDriver();
            FileLogger.Divide();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            FileLogger.Test("All tests are finished");
        }
    }
}
