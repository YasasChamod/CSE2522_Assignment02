using CSE2522_Assignment02.Pages;
using NUnit.Framework;

namespace CSE2522_Assignment02.Tests
{
    [TestFixture]
    public class SampleAppTests : BaseTest
    {
        [Test]
        public void TC002_1_SampleApp_Verification_Of_Page()
        {
            var page = new SampleAppPage(driver);
            page.GoTo();
            Assert.That(page.IsLoginFormDisplayed(), Is.True, "Login form elements are not displayed.");
        }

        [Test]
        public void TC002_2_SampleApp_Verification_Of_Successful_Login()
        {
            var page = new SampleAppPage(driver);
            page.GoTo();
            
            // "pwd" is the correct password for this specific playground app
            page.Login("Yasas", "pwd"); 

            Assert.That(page.GetLoginStatus(), Is.EqualTo("Welcome, Yasas!"));
        }

        [Test]
        public void TC002_3_SampleApp_Verification_Of_Unsuccessful_Login()
        {
            var page = new SampleAppPage(driver);
            page.GoTo();
            
            page.Login("Yasas", "WrongPass");

            Assert.That(page.GetLoginStatus(), Is.EqualTo("Invalid username/password"));
        }
    }
}