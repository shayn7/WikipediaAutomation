using NUnit.Framework;
using WikipediaAutomation.Drivers;
using WikipediaAutomation.Steps;

namespace WikipediaAutomation.Tests
{
    [TestFixture]
    public class Task3Tests : BaseSteps
    {
        public Task3Tests() : base(DriverFactory.GetDriver()) { }

        [Test]
        public void ValidateDarkModeColorChange()
        {
            NavigateTo("https://en.wikipedia.org/wiki/Playwright_(software)");

            string before = GetBodyBackground();

            jsExecutor.ExecuteScript(
                "document.querySelector('#skin-client-pref-skin-theme-value-night').click();"
            );

            bool changed = WaitFor(() => GetBodyBackground() != before, 5);

            Assert.IsTrue(changed, 
                $"Background did NOT change. Before: {before}, After: {GetBodyBackground()}");
        }

        [TearDown]
        public void Teardown()
        {
            driver.Quit();
        }
    }
}
