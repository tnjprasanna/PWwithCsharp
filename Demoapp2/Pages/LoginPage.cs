using Demoapp2.Locators;
using Microsoft.Playwright;


namespace Demoapp2.Pages
{
    public class LoginPage : LoginLocators
    {
        private IPage _page;
        public LoginPage(IPage page) : base(page) => _page = page;
        private ILocator txtUserName => firstName_xpath_locator;//_page.Locator("#input-email");
        private ILocator txtPassword => password_xpth_locator;
        private ILocator btnLogin => submit_xpath_locator;
        private ILocator linkAddressBook => linkAdd_xpath_locator;

        public async Task login(String userName, String password)
        {
            await txtUserName.FillAsync(userName);
            await _page.WaitForTimeoutAsync(3000);
            await txtPassword.FillAsync(password);
            await _page.WaitForTimeoutAsync(3000);
            //await btnLogin.ClickAsync();
        }

        public async Task clickLoginButton() => await btnLogin.ClickAsync();

        public async Task postLoginButtonClick() =>
            Assert.Equals("My Account", await _page.Locator("//h2[text()='My Account']").InnerTextAsync());


    }
}
