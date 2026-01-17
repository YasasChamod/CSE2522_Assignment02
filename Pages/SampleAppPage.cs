using OpenQA.Selenium;

namespace CSE2522_Assignment02.Pages
{
    public class SampleAppPage
    {
        private IWebDriver driver;

        // Locators
        private By userNameField = By.Name("UserName");
        private By passwordField = By.Name("Password");
        private By loginButton = By.Id("login");
        private By loginStatus = By.Id("loginstatus");

        public SampleAppPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void GoTo()
        {
            driver.Navigate().GoToUrl("http://uitestingplayground.com/sampleapp");
        }

        public void Login(string user, string pass)
        {
            driver.FindElement(userNameField).SendKeys(user);
            driver.FindElement(passwordField).SendKeys(pass);
            driver.FindElement(loginButton).Click();
        }

        public string GetLoginStatus()
        {
            return driver.FindElement(loginStatus).Text;
        }

        public bool IsLoginFormDisplayed()
        {
            return driver.FindElement(userNameField).Displayed && driver.FindElement(loginButton).Displayed;
        }
    }
}