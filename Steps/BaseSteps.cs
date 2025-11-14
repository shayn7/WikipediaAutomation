using OpenQA.Selenium;
using System;
using OpenQA.Selenium.Support.UI;


namespace WikipediaAutomation.Steps
{
    public class BaseSteps
    {
        protected readonly IWebDriver driver;
        protected readonly IJavaScriptExecutor jsExecutor;

        public BaseSteps(IWebDriver driver)
        {
            this.driver = driver;
            this.jsExecutor = (IJavaScriptExecutor)driver;
        }

        public void NavigateTo(string url)
        {
            try
            {
                Console.WriteLine($"Navigating to {url}...");
                driver.Navigate().GoToUrl(url);
                Console.WriteLine("Page loaded successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to navigate to {url}: {ex.Message}");
                throw;
            }
        }

        protected string ExecuteJavaScript(string script)
        {
            return (string)jsExecutor.ExecuteScript(script);
        }

        protected void ClickElement(IWebElement element)
        {
            element.Click();
        }

        public bool WaitFor(Func<bool> condition, int timeoutSeconds = 5)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            try
            {
                return wait.Until(_ => condition());
            }
            catch
            {
                return false;
            }
        }

        public string GetBodyBackground()
        {
            return driver.FindElement(By.TagName("body"))
                         .GetCssValue("background-color");
        }


        protected string GetText(By locator)
        {
            return driver.FindElement(locator).Text;
        }

    }
}
