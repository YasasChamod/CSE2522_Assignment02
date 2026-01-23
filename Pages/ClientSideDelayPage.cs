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
        private By spinner = By.Id("spinner");

        public ClientSideDelayPage(IWebDriver driver)
        {
            this.driver = driver;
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

        public bool IsButtonDisplayed()
        {
            return driver.FindElement(triggerButton).Displayed;
        }

        public bool IsSpinnerDisplayed()
        {
            try
            {
                return driver.FindElement(spinner).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public void WaitForProcessToFinish()
        {
            wait.Until(ExpectedConditions.ElementIsVisible(successLabel));
        }

        public bool IsSuccessBannerDisplayed()
        {
            return driver.FindElement(successLabel).Displayed;
        }

        public string GetSuccessMessage()
        {
            return driver.FindElement(successLabel).Text;
        }
    }
}