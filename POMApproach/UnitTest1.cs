using Microsoft.Playwright;
using POMApproach.Config;
using POMApproach.Driver;

namespace POMApproach
{
    public class UnitTest1 : IClassFixture<PlaywrightDriverInitializer>
    {

        private readonly PlaywrightDriver _playwrightDriver;
        private readonly PlaywrightDriverInitializer _initializer;
        private readonly TestSettings _testSettings;

        private readonly PlaywrightDriverInitializer _playwrightDriverInitializer;

        public UnitTest1(PlaywrightDriverInitializer playwrightDriverInitializer)
        {
            _testSettings = ConfigReader.ReadConfig();
            _playwrightDriverInitializer = playwrightDriverInitializer;
            // FIX: Cast initializer to IPlaywrightDriverInitializer to match constructor signature
            _playwrightDriver = new PlaywrightDriver(_testSettings, _playwrightDriverInitializer);
        }

        [Fact]
        public async Task Test1()
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
            });

            var context = await browser.NewContextAsync();

            var page = await context.NewPageAsync();
            await page.GotoAsync("https://naveenautomationlabs.com/opencart/index.php?route=account/login");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "E-Mail Address" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "E-Mail Address" }).FillAsync("pvsanjayraj@gmail.com");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("Test@123");
            await page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "E-Mail Address" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "E-Mail Address" }).PressAsync("ControlOrMeta+a");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "E-Mail Address" }).FillAsync("pvsanjayraj@gmail.com");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "E-Mail Address" }).PressAsync("Tab");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).DblClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("Test@123");
            await page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Register" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* First Name" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* First Name" }).FillAsync("Pv");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* First Name" }).PressAsync("Tab");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Last Name" }).FillAsync("VP");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Last Name" }).PressAsync("Tab");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* E-Mail" }).FillAsync("tnjprasannav@gmail.com");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* E-Mail" }).PressAsync("Tab");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Telephone" }).FillAsync("0442342342432");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Password", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Password", Exact = true }).FillAsync("Test@123");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Password", Exact = true }).PressAsync("Tab");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Password Confirm" }).FillAsync("Test@123");
            await page.GetByRole(AriaRole.Checkbox).CheckAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Continue" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Continue" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = " My Account" }).ClickAsync();
            await page.Locator("#top-links").GetByRole(AriaRole.Link, new() { Name = "Logout" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Continue" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = " My Account" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "E-Mail Address" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "E-Mail Address" }).FillAsync("tnjprasannav@gmail.com");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Password" }).FillAsync("Test@123");
            await page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "Address Book", Exact = true }).ClickAsync();
            await page.GetByRole(AriaRole.Link, new() { Name = "New Address" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* First Name" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* First Name" }).FillAsync("Suresh");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* First Name" }).PressAsync("Tab");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Last Name" }).FillAsync("Kumar");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Last Name" }).PressAsync("Tab");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "Company" }).FillAsync("HCL Tech");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Address" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Address" }).FillAsync("add1");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* City" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* City" }).FillAsync("Chennai");
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Post Code" }).ClickAsync();
            await page.GetByRole(AriaRole.Textbox, new() { Name = "* Post Code" }).FillAsync("603103");
            await page.GetByLabel("Country").SelectOptionAsync(new[] { "99" });
            await page.GetByLabel("Region / State").SelectOptionAsync(new[] { "1503" });
            await page.GetByRole(AriaRole.Button, new() { Name = "Continue" }).ClickAsync();
            await page.GetByRole(AriaRole.Cell, new() { Name = "Suresh Kumar HCL Tech add1" }).ClickAsync();
        }
    }

        
}