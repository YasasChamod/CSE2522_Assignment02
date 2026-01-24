using CSE2522_Assignment02.Pages;
using NUnit.Framework;

namespace CSE2522_Assignment02.Tests
{
    [TestFixture]
    public class AlertsTests : BaseTest
    {
        private AlertsPage alertsPage;

        [SetUp]
        public void Initialize()
        {
            alertsPage = new AlertsPage(driver);
            alertsPage.GoToPage();
        }

        [Test]
        public void TC004_1_PageVerification()
        {
            Assert.That(alertsPage.AreAllButtonsDisplayed(), Is.True, "Not all alert buttons are visible.");
        }

        [Test]
        public void TC004_2_AlertTextVerification()
        {
            alertsPage.ClickAlertButton();

           
            string rawText = alertsPage.GetAlertText();
            string normalizedText = rawText.Replace("\r\n", " ").Replace("\n", " ");

           
            Assert.That(normalizedText, Does.Contain("Today is a working day. Or less likely a holiday."));

            alertsPage.AcceptAlert();
        }

        
        [TestCase(true, "Yes", TestName = "TC004_3_Alert_Accept_Verification")]
        [TestCase(false, "No", TestName = "TC004_3_Alert_Decline_Verification")]
        public void TC004_3_ConfirmWorkflow(bool acceptFirstAlert, string expectedResult)
        {
            alertsPage.ClickConfirmButton();

            
            string rawText = alertsPage.GetAlertText();
            string normalizedText = rawText.Replace("\r\n", " ").Replace("\n", " ");
            Assert.That(normalizedText, Does.Contain("Today is Friday. Do you agree?"));

            
            if (acceptFirstAlert)
                alertsPage.AcceptAlert();
            else
                alertsPage.DismissAlert();

            
            alertsPage.WaitUntilNextPopup();

            
            Assert.That(alertsPage.GetAlertText(), Does.Contain(expectedResult));

            alertsPage.AcceptAlert();
        }

        
        [TestCase(true, "Sanjaya", "User value: Sanjaya", TestName = "TC004_4_Prompt_Input_Verification")]
        [TestCase(false, "Random", "User value: no answer", TestName = "TC004_4_Prompt_Decline_Verification")]
        public void TC004_4_PromptWorkflow(bool acceptAlert, string input, string expectedResult)
        {
            alertsPage.ClickPromptButton();

            alertsPage.TypeInAlert(input);

            if (acceptAlert)
                alertsPage.AcceptAlert();
            else
                alertsPage.DismissAlert();

            alertsPage.WaitUntilNextPopup();

            Assert.That(alertsPage.GetAlertText(), Does.Contain(expectedResult));

            alertsPage.AcceptAlert();
        }
    }
}