using CSE2522_Assignment02.Pages;
using NUnit.Framework;

namespace CSE2522_Assignment02.Tests
{
    [TestFixture]
    public class TextInputTests : BaseTest
    {
        [Test]
        public void TC001_1_VerifyPageDisplay()
        {
            var page = new TextInputPage(driver);
            page.GoTo();
            
            Assert.That(page.IsInputBoxVisible(), Is.True, "Text Input box should be visible");
            Assert.That(page.IsButtonVisible(), Is.True, "Button should be visible on the page");
        }

        [Test]
        public void TC001_2_VerifyButtonChange()
        {
            var page = new TextInputPage(driver);
            page.GoTo();

            page.EnterText("MyNewButton");
            page.ClickButton();

            string actualText = page.GetButtonText();

            Assert.That(actualText, Is.EqualTo("MyNewButton"), "Button text did not change to user input.");
        }
    }
}