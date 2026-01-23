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
            alertsPage.GoTo();
        }

        [Test]
        public void TC004_2_Alerts_Verification_Of_Alert_Text()
        {
            alertsPage.ClickAlertButton();

            string rawText = alertsPage.ReadAlertText();
            string normalizedText = rawText.Replace("\r\n", " ").Replace("\n", " ");

            Assert.That(normalizedText, Does.Contain("Today is a working day or less likely a holiday"));
            alertsPage.AcceptAlertPopup();
        }

        [TestCase(true, "Yes", TestName = "TC004_3_Alert_Accept_Verification")]
        [TestCase(false, "No", TestName = "TC004_3_Alert_Decline_Verification")]
        public void TC004_3_Alerts_Verification_Depending_On_First_Alert(bool acceptFirstAlert, string expectedSecondAlertText)
        {
            alertsPage.ClickConfirmButton();

            Assert.That(alertsPage.IsAlertPopupDisplayed(), Is.True, "Confirm popup didn't appear");
            
            string rawText = alertsPage.ReadAlertText();
            Assert.That(rawText, Does.Contain("Today is Friday.Do you agree?"), "First alert text mismatch");

            if (acceptFirstAlert)
            {
                alertsPage.AcceptAlertPopup();
            }
            else
            {
                alertsPage.DismissAlertPopup();
            }

            alertsPage.WaitUntilNextPopup();

            Assert.That(alertsPage.IsAlertPopupDisplayed(), Is.True, "Second alert did not appear");
            Assert.That(alertsPage.ReadAlertText(), Is.EqualTo(expectedSecondAlertText), "Second alert result mismatch");

            alertsPage.AcceptAlertPopup();
            alertsPage.WaitForAlertToClose();
        }

        // FIX: Updated expectedResult strings to match the actual website output
        [TestCase(true, "Yasas", "User value: Yasas", TestName = "TC004_4_Prompt_Input_Verification")]
        [TestCase(false, "Random", "User value: no answer", TestName = "TC004_4_Prompt_Decline_Verification")]
        public void TC004_4_Alerts_Verification_Of_Alert_Prompt(bool acceptAlert, string input, string expectedResult)
        {
            alertsPage.ClickPromptButton();

            Assert.That(alertsPage.IsAlertPopupDisplayed(), Is.True);

            alertsPage.SendKeysToAlert(input);

            if (acceptAlert)
            {
                alertsPage.AcceptAlertPopup();
            }
            else
            {
                alertsPage.DismissAlertPopup();
            }

            alertsPage.WaitUntilNextPopup();

            Assert.That(alertsPage.ReadAlertText(), Is.EqualTo(expectedResult));

            alertsPage.AcceptAlertPopup();
        }
    }
}