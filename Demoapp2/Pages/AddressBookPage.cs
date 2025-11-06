using Demoapp2.Locators;
using Microsoft.Playwright;
using Demoapp2.Utilis;


namespace Demoapp2.Pages
{
    public class AddressBookPage : AddressBookLocators
    {
        private static IPage _page;
        public AddressBookPage(IPage page) : base(page) => _page = page;

        public async Task clickAddressBookNewAddress()
        {
            await PlaywrightUtils.clickAsync(addressBook_xpath_locator, _page);
            await PlaywrightUtils.clickAsync(newAddress_xpath_locator, _page);
        }

        public async Task fillAddress(string firstName, string lastName, string company, string address1, string city,
            string postCode, string country, string region)
        {
            await PlaywrightUtils.TypeAsync(firstName_xpath_locator, firstName, _page);
            await PlaywrightUtils.TypeAsync(lastName_xpath_locator, lastName, _page);
            await PlaywrightUtils.TypeAsync(company_xpath_locator, company, _page);
            await PlaywrightUtils.TypeAsync(address_xpath_locator, address1, _page);
            await PlaywrightUtils.TypeAsync(city_xpath_locator, city, _page);
            await PlaywrightUtils.TypeAsync(postCode_xpath_locator, postCode, _page);
            await PlaywrightUtils.selectDropDown(country_xpath_locator, country, _page);
            await PlaywrightUtils.selectDropDown(region_xpath_locator, region, _page);

        }
        public async Task clickContinueAddress() => await PlaywrightUtils.clickAsync(submit_xpath_locator, _page);

        /*
        public async Task continueAddressClick() => 
            Assert.Equals(" Your address has been successfully added",
                await _page.Locator("//div[contains(text(),'added')]").InnerTextAsync());
        */

    }
}
