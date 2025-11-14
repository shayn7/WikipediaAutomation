using OpenQA.Selenium;
using System.Collections.Generic;
using WikipediaAutomation.Steps;

namespace WikipediaAutomation.Pages
{
    public class WikipediaArticlePage : BaseSteps
    {
        private readonly By microsoftNavbox = By.CssSelector("div.navbox[aria-labelledby^='Microsoft_development_tools']");

        public WikipediaArticlePage(IWebDriver driver) : base(driver)
        {
        }

        public string GetDebuggingSectionText()
        {
            string js = @"
const heading = document.querySelector('#Debugging_features');
let current = heading.parentElement.nextElementSibling;
let text = '===Debugging features===\n';
while (current && !current.classList.contains('mw-heading')) {
    current.querySelectorAll('.reference').forEach(ref => ref.remove());
    if (current.tagName === 'P') {
        text += current.innerText + '\n';
    }
    if (current.tagName === 'UL') {
        text += [...current.querySelectorAll('li')].map(li => '* ' + li.innerText).join('\n') + '\n';
    }
    current = current.nextElementSibling;
}
return text.trim();
";
            return ExecuteJavaScript(js);
        }

        public IList<IWebElement> GetMicrosoftToolsItems()
        {
            var navbox = driver.FindElement(microsoftNavbox);

            var toggle = navbox.FindElement(By.CssSelector("button.mw-collapsible-toggle"));
            if (toggle.GetAttribute("aria-expanded") == "false")
            {
                ClickElement(toggle);
            }

            return navbox.FindElements(By.CssSelector("li"));
        }
    }
}
