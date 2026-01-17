using CSE2522_Assignment02.Pages;
using NUnit.Framework;

namespace CSE2522_Assignment02.Tests
{
    [TestFixture]
    public class TextInputTests : BaseTest
    {
        [Test(Description = "TC001_1 Verification of the page")]
        public void TC001_1_VerifyPageDisplay()
        {
            var page = new TextInputPage(driver);
            page.GoTo();
            
            // FIX: Use 'Assert.That' instead of 'Assert.IsTrue'
            Assert.That(page.IsInputBoxVisible(), Is.True, "Text Input box should be visible");
        }

        [Test(Description = "TC001_2 Verification of button text change")]
        public void TC001_2_VerifyButtonChange()
        {
            var page = new TextInputPage(driver);
            page.GoTo();

            page.EnterText("MyNewButton");
            page.ClickButton();

            string actualText = page.GetButtonText();

            // FIX: Use 'Assert.That' with 'Is.EqualTo'
            Assert.That(actualText, Is.EqualTo("MyNewButton"), "Button text did not change to user input.");
        }
    }
}