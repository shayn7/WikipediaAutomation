using NUnit.Framework;
using OpenQA.Selenium;
using WikipediaAutomation.Drivers;
using WikipediaAutomation.Pages;
using WikipediaAutomation.Utils;
using WikipediaAutomation.Clients;
using System.Threading.Tasks;

namespace WikipediaAutomation.Tests
{
    [TestFixture]
    public class Task1Tests
    {
        private IWebDriver driver;
        private WikipediaApiClient apiClient;

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.GetDriver();
            apiClient = new WikipediaApiClient();
        }

        [Test]
        public async Task CompareUIAndAPISectionWordCount()
        {
            var article = new WikipediaArticlePage(driver);
            article.NavigateTo("https://en.wikipedia.org/wiki/Playwright_(software)");
            string uiText = article.GetDebuggingSectionText();
            string apiText = await apiClient.GetSectionTextAsync("Playwright_(software)", 5);
            string normalizedUi = TextUtils.Normalize(uiText);
            string normalizedApi = TextUtils.Normalize(apiText);
            int uiCount = WordCounter.CountUniqueWords(normalizedUi);
            int apiCount = WordCounter.CountUniqueWords(normalizedApi);
            Assert.AreEqual(uiCount, apiCount, $"Word counts should match. UI={uiCount}, API={apiCount}");
        }

        [TearDown]
        public void Teardown()
        {
            driver.Quit();
        }
    }
}
