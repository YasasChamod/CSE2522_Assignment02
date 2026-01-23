using OpenQA.Selenium;

namespace CSE2522_Assignment02.Pages
{
    public class TextInputPage
    {
        private IWebDriver driver;

        private By textInputBox = By.Id("newButtonName");
        private By updateButton = By.Id("updatingButton");

        public TextInputPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void GoTo()
        {
            driver.Navigate().GoToUrl("http://uitestingplayground.com/textinput");
        }

        public void EnterText(string text)
        {
            driver.FindElement(textInputBox).SendKeys(text);
        }

        public void ClickButton()
        {
            driver.FindElement(updateButton).Click();
        }

        public string GetButtonText()
        {
            return driver.FindElement(updateButton).Text;
        }

        public bool IsInputBoxVisible()
        {
            return driver.FindElement(textInputBox).Displayed;
        }

        public bool IsButtonVisible()
        {
            return driver.FindElement(updateButton).Displayed;
        }
    }
}