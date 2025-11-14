using NUnit.Framework;
using OpenQA.Selenium;
using WikipediaAutomation.Drivers;
using WikipediaAutomation.Pages;
using System.Linq;

namespace WikipediaAutomation.Tests
{
    [TestFixture]
    public class Task2Tests
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.GetDriver();
        }

        [Test]
        public void ValidateAllTechNamesAreLinks()
        {
            var article = new WikipediaArticlePage(driver);
            article.NavigateTo("https://en.wikipedia.org/wiki/Playwright_(software)");

            var items = article.GetMicrosoftToolsItems();

            foreach (var li in items)
            {
                var link = li.FindElements(By.TagName("a")).FirstOrDefault();
                Assert.IsNotNull(link, $"Technology '{li.Text}' is missing a link!");
                Assert.IsFalse(string.IsNullOrEmpty(link.GetAttribute("href")), $"Technology '{li.Text}' link has empty href!");
            }
        }

        [TearDown]
        public void Teardown()
        {
            driver.Quit();
        }
    }
}
