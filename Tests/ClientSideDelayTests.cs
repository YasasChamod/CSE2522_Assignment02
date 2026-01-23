using CSE2522_Assignment02.Pages;
using NUnit.Framework;

namespace CSE2522_Assignment02.Tests
{
    [TestFixture]
    public class ClientSideDelayTests : BaseTest
    {
        [Test]
        public void TC003_1_ClientSideDelay_Verification()
        {
            var page = new ClientSideDelayPage(driver);
            page.GoTo();

            Assert.That(page.IsButtonDisplayed(), Is.True, "Trigger button is not displayed.");

            page.TriggerClientSideLogic();
            Assert.That(page.IsSpinnerDisplayed(), Is.True, "Loading indicator did not appear.");

            page.WaitForProcessToFinish();

            Assert.That(page.IsSuccessBannerDisplayed(), Is.True, "Success banner did not appear.");
            Assert.That(page.GetSuccessMessage(), Is.EqualTo("Data calculated on the client side."));
        }
    }
}