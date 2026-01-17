using CSE2522_Assignment02.Pages;
using NUnit.Framework;

namespace CSE2522_Assignment02.Tests
{
    [TestFixture]
    public class AlertsTests : BaseTest
    {
        [Test]
        public void TC004_2_Alerts_Verification_Of_Alert_Text()
        {
            var page = new AlertsPage(driver);
            page.GoTo();
            page.ClickAlertButton();
            
            string alertText = page.GetAlertText();
            Assert.That(alertText, Does.Contain("Today is a working day"));
            
            page.AcceptAlert();
        }

        [Test]
        public void TC004_3_Alerts_Verification_Confirm()
        {
            var page = new AlertsPage(driver);
            page.GoTo();
            page.ClickConfirmButton();

            // Verify the confirm box text
            string alertText = page.GetAlertText();
            
            // FIX: Changed "Agree" to "agree" (Lowercase 'a')
            Assert.That(alertText, Does.Contain("Do you agree"));

            page.AcceptAlert();
        }

        [Test]
        public void TC004_4_Alerts_Verification_Prompt()
        {
            var page = new AlertsPage(driver);
            page.GoTo();
            page.ClickPromptButton();

            page.SendKeysToAlert("Yasas");
            page.AcceptAlert();
        }
    }
}