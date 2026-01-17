using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace CSE2522_Assignment02.Pages
{
    public class ClientSideDelayPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        private By triggerButton = By.Id("ajaxButton");
        private By successLabel = By.ClassName("bg-success");

        public ClientSideDelayPage(IWebDriver driver)
        {
            this.driver = driver;
            // Wait up to 20 seconds because this test is specifically about delay
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        public void GoTo()
        {
            driver.Navigate().GoToUrl("http://uitestingplayground.com/clientdelay");
        }

        public void TriggerClientSideLogic()
        {
            driver.FindElement(triggerButton).Click();
        }

        public void WaitForProcessToFinish()
        {
            // This pauses the code until the text actually appears on screen
            wait.Until(ExpectedConditions.ElementIsVisible(successLabel));
        }

        public string GetSuccessMessage()
        {
            return driver.FindElement(successLabel).Text;
        }

        public bool IsButtonDisplayed()
        {
            return driver.FindElement(triggerButton).Displayed;
        }
    }
}