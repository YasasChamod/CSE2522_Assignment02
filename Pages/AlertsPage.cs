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

        private By alertBtn = By.Id("alertButton");
        private By confirmBtn = By.Id("confirmButton");
        private By promptBtn = By.Id("promptButton");

        public AlertsPage(IWebDriver driver)
        {
            this.driver = driver;
            // FIX: Increased to 20 seconds to prevent "Popup didn't appear" errors
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        public void GoTo()
        {
            driver.Navigate().GoToUrl("http://uitestingplayground.com/alerts");
        }

        public void ClickAlertButton()
        {
            driver.FindElement(alertBtn).Click();
        }

        public void ClickConfirmButton()
        {
            driver.FindElement(confirmBtn).Click();
        }

        public void ClickPromptButton()
        {
            driver.FindElement(promptBtn).Click();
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

        public string ReadAlertText()
        {
            return driver.SwitchTo().Alert().Text;
        }

        public void AcceptAlertPopup()
        {
            driver.SwitchTo().Alert().Accept();
        }

        public void DismissAlertPopup()
        {
            driver.SwitchTo().Alert().Dismiss();
        }

        public void SendKeysToAlert(string text)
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
                    try
                    {
                        d.SwitchTo().Alert();
                        return false;
                    }
                    catch (NoAlertPresentException)
                    {
                        return true;
                    }
                });
            }
            catch (WebDriverTimeoutException) { }
        }
    }
}