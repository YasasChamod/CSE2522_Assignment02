using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace CSE2522_Assignment02.Pages
{
    public class AlertsPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        private By alertButton = By.Id("alertButton");
        private By confirmButton = By.Id("confirmButton");
        private By promptButton = By.Id("promptButton");

        public AlertsPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        public void GoToPage()
        {
            driver.Navigate().GoToUrl("http://uitestingplayground.com/alerts");
        }

        public void ClickAlertButton() => driver.FindElement(alertButton).Click();
        public void ClickConfirmButton() => driver.FindElement(confirmButton).Click();
        public void ClickPromptButton() => driver.FindElement(promptButton).Click();

        public bool AreAllButtonsDisplayed()
        {
            return driver.FindElement(alertButton).Displayed &&
                   driver.FindElement(confirmButton).Displayed &&
                   driver.FindElement(promptButton).Displayed;
        }


        public bool IsAlertPopupDisplayed()
        {
            try
            {
                wait.Until(ExpectedConditions.AlertIsPresent());
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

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

        public void TypeInAlert(string text)
        {
            driver.SwitchTo().Alert().SendKeys(text);
        }

        public void WaitUntilNextPopup()
        {
            wait.Until(ExpectedConditions.AlertIsPresent());
        }

        public void WaitForAlertToClose()
        {
            try
            {
                wait.Until(d =>
                {
                    try { d.SwitchTo().Alert(); return false; }
                    catch (NoAlertPresentException) { return true; }
                });
            }
            catch (WebDriverTimeoutException) { }
        }
    }
}