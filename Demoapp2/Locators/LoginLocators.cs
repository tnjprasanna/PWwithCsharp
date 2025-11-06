using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demoapp2.Locators
{
    public class LoginLocators
    {
        private IPage _page;
        protected ILocator firstName_xpath_locator;
        protected ILocator password_xpth_locator;
        protected ILocator submit_xpath_locator;
        protected ILocator linkAdd_xpath_locator;
        public LoginLocators(IPage page)
        {
            this._page = page;
            firstName_xpath_locator = _page.Locator("#input-email");
            password_xpth_locator = _page.Locator("#input-password");
            submit_xpath_locator = _page.Locator("input[type='submit']");
            linkAdd_xpath_locator = _page.Locator("//aside[@id='column-right']/div/a[contains(text(),'Address Book')]");
        }
    }
}
