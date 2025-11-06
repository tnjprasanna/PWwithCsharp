using Allure.NUnit;
using Allure.NUnit.Attributes;
using Demoapp2.Pages;


namespace Demoapp2.stepDefenitions
{
    [Binding]
    [AllureNUnit]
    [AllureFeature("Authentication")]
    [AllureSuite("Playwright Tests for Address Book")]
    public class AddressBookStepDefinitions
    {
        private AddressBookPage _addressBookPage;

        [Given("Click the addressBook link")]
        public void GivenClickTheAddressBookLink()
        {
            _addressBookPage = new AddressBookPage(PlaywrightHooks.Page);
            _addressBookPage.clickAddressBookNewAddress();
        }

        [Given("Enter the details {string}, {string}, {string}, {string}, {string}, {string}, {string}, {string}")]
        public async Task GivenClickTheAddressBookLink(string firstName, string lastName, string company, string address1,
             string city, string postCode, string country, string region)
        {
            _addressBookPage = new AddressBookPage(PlaywrightHooks.Page);
            await _addressBookPage.fillAddress(firstName, lastName, company, address1, city, postCode, country, region);
        }

        [When("Click Continue")]
        public async Task WhenClickContinue()
        {
            await _addressBookPage.clickContinueAddress();
        }

        [Then("validate the alert message")]
        public async Task ThenValidateTheAlertMessage()
        {
            //await _addressBookPage.continueAddressClick();
        }


    }
}
