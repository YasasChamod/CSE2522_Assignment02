using OpenQA.Selenium;

namespace CSE2522_Assignment02.Pages
{
    public class AlertsPage
    {
        private IWebDriver driver;

        // Assuming standard IDs based on common practice. 
        // If these fail, you may need to Inspect Element on the specific page provided.
        private By alertBtn = By.Id("alertButton");
        private By confirmBtn = By.Id("confirmButton");
        private By promptBtn = By.Id("promptButton");

        public AlertsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void GoTo()
        {
            // CHECK THIS URL IF TEST FAILS
            driver.Navigate().GoToUrl("http://uitestingplayground.com/alerts"); 
        }

        public void ClickAlertButton() => driver.FindElement(alertBtn).Click();
        public void ClickConfirmButton() => driver.FindElement(confirmBtn).Click();
        public void ClickPromptButton() => driver.FindElement(promptBtn).Click();

        public string GetAlertText()
        {
            return driver.SwitchTo().Alert().Text;
        }

        public void AcceptAlert()
        {
            driver.SwitchTo().Alert().Accept();
        }

        public void DismissAlert()
        {
            driver.SwitchTo().Alert().Dismiss();
        }

        public void SendKeysToAlert(string text)
        {
            driver.SwitchTo().Alert().SendKeys(text);
        }
    }
}