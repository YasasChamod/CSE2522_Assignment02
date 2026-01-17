using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace CSE2522_Assignment02.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            // Opens Chrome
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            // Waits up to 5 seconds for elements to appear
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [TearDown]
        public void TearDown()
        {
            // Closes Chrome after test finishes
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}