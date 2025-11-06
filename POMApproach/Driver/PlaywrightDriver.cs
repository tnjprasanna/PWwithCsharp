using Microsoft.Playwright;
using POMApproach.Config;

namespace POMApproach.Driver
{
    // Make IPlaywrightDriverInitializer public to fix CS0051
   

    public class PlaywrightDriver
    {
        private readonly Lazy<Task<IBrowser>> _browser;
        private readonly Lazy<Task<IBrowserContext>> _browserContext;
        private readonly Lazy<Task<IPage>> _page;
        private readonly TestSettings _testSettings;
        private readonly IPlaywrightDriverInitializer _playwrightDriverInitializer;
        private PlaywrightDriverInitializer? playwrightDriverInitializer; // Make nullable to fix CS8618

        public PlaywrightDriver(TestSettings testSettings, IPlaywrightDriverInitializer playwrightDriverInitializer)
        {
            _testSettings = testSettings;
            _playwrightDriverInitializer = playwrightDriverInitializer;
            _browser = new Lazy<Task<IBrowser>>(InitializePlaywright);
            _browserContext = new Lazy<Task<IBrowserContext>>(CreateBrowserContext);
            _page = new Lazy<Task<IPage>>(CreatePageAsync);
        }

        public PlaywrightDriver(TestSettings testSettings, PlaywrightDriverInitializer playwrightDriverInitializer)
        {
            _testSettings = testSettings;
            this.playwrightDriverInitializer = playwrightDriverInitializer;
        }

        public Task<IPage> Psge => _page.Value;
        public Task<IBrowser> Browser => _browser.Value;
        public Task<IBrowserContext> BrowserContext => _browserContext.Value;

        private async Task<IBrowser> InitializePlaywright()
        {
            return _testSettings.driverType switch
            {
                DriverType.Chromium => await _playwrightDriverInitializer.GetChromiumDriverAsync(_testSettings),
                DriverType.chrome => await _playwrightDriverInitializer.GetChromeDriverAsync(_testSettings),
                DriverType.edge => await _playwrightDriverInitializer.GetEdgeDriverAsync(_testSettings),
                DriverType.Firefox => await _playwrightDriverInitializer.GetFirefoxDriverAsync(_testSettings),
                _ => await _playwrightDriverInitializer.GetChromiumDriverAsync(_testSettings)
            };
        }

        private async Task<IBrowserContext> CreateBrowserContext()
        {
            return await (await _browser.Value).NewContextAsync();
        }

        private async Task<IPage> CreatePageAsync()
        {
            return await (await _browserContext.Value).NewPageAsync();
        }
    }
}