using Microsoft.Playwright;
using POMApproach.Config;

namespace POMApproach.Driver
{
    public class PlaywrightDriverInitializer
    {
        public const float DEFAULT_TIMEOUT = 30f;

        public async Task<IBrowser> GetChromeDriverAsync(TestSettings testSettings)
        {
            var options = GetParameters(
                testSettings.Args,
                //testSettings.Timeout,
                testSettings.Headless,
                testSettings.slowMo);

            options.Channel = "chrome";
            return await GetBrowserAsync(DriverType.Chromium, options);
        }
        public async Task<IBrowser> GetFirefoxDriverAsync(TestSettings testSettings)
        {
            var options = GetParameters(
                testSettings.Args,
                //testSettings.Timeout,
                testSettings.Headless,
                testSettings.slowMo);

            options.Channel = "firefox";
            return await GetBrowserAsync(DriverType.Firefox, options);
        }

        public async Task<IBrowser> GetWebKitDriverAsync(TestSettings testSettings)
        {
            var options = GetParameters(
                testSettings.Args,
                //testSettings.Timeout,
                testSettings.Headless,
                testSettings.slowMo);

            options.Channel = "webkit";
            return await GetBrowserAsync(DriverType.Webkit, options);
        }

        public async Task<IBrowser> GetChromiumDriverAsync(TestSettings testSettings)
        {
            var options = GetParameters(
                testSettings.Args,
                //testSettings.Timeout,
                testSettings.Headless,
                testSettings.slowMo);

            options.Channel = "chromium";
            return await GetBrowserAsync(DriverType.Chromium, options);
        }

        public async Task<IBrowser> GetEdgeDriverAsync(TestSettings testSettings)
        {
            var options = GetParameters(
                testSettings.Args,
                //testSettings.Timeout,
                testSettings.Headless,
                testSettings.slowMo);

            options.Channel = "msedge"; // Use Edge instead of Chromium
            return await GetBrowserAsync(DriverType.Chromium, options);
        }

        private async Task<IBrowser> GetBrowserAsync(DriverType driverType, BrowserTypeLaunchOptions browserTypeLaunchOption)
        {
            var playwright = await Playwright.CreateAsync();
            return await playwright[driverType.ToString().ToLower()].LaunchAsync(browserTypeLaunchOption);
        }

        private BrowserTypeLaunchOptions GetParameters(string[]? args, bool? headless = true,
            float? timeout = DEFAULT_TIMEOUT, float? SlowMo = null)
        {
            return new BrowserTypeLaunchOptions
            {
                Args = args,
                Timeout = TwoMilliseconds(timeout),
                Headless = headless,
                SlowMo = SlowMo
            };
        }

        private static float? TwoMilliseconds(float? seconds)
        {
            return seconds * 1000;
        }
    }
}