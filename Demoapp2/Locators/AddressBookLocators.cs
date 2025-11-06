using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demoapp2.Locators
{
    public class AddressBookLocators
    {
        private IPage _Lpage;

        protected string addressBook_xpath_locator;
        protected string newAddress_xpath_locator;
        protected string firstName_xpath_locator;
        protected string lastName_xpath_locator;
        protected string company_xpath_locator;
        protected string address_xpath_locator;
        protected string city_xpath_locator;
        protected string postCode_xpath_locator;
        protected string country_xpath_locator;
        protected string region_xpath_locator;
        protected string submit_xpath_locator;

        public AddressBookLocators(IPage Lpage)
        {
            this._Lpage = Lpage;
            addressBook_xpath_locator = "//aside[@id='column-right']/div/a[contains(text(),'Address Book')]";
            newAddress_xpath_locator = "//a[contains(text(),'New Address')]";
            firstName_xpath_locator = "#input-firstname";
            lastName_xpath_locator = "#input-lastname";
            company_xpath_locator = "#input-company";
            address_xpath_locator = "#input-address-1";
            city_xpath_locator = "#input-city";
            postCode_xpath_locator = "#input-postcode";
            country_xpath_locator = "//select[@id='input-country']";
            region_xpath_locator = "//select[@id='input-zone']";
            submit_xpath_locator = "//input[@type='submit']";
        }
    }
}
