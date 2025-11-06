using Allure.Net.Commons;
using Microsoft.Playwright;
using Allure.NUnit.Attributes;
using Allure.NUnit;

namespace Demoapp2
{
    [Binding]
    [TestFixture]
    [AllureFeature("Authentication")]
    [AllureNUnit]
    [AllureSuite("Demo")]

    public class PlaywrightHooks
    {
        public static IPlaywright _playwright;
        public static IBrowser _browser;
        public static IBrowserContext _context;
        public static IPage _page;

        public static IPage Page => _page;

       
        public static AllureLifecycle allure = AllureLifecycle.Instance;

        [BeforeTestRun]
        public static void beforeTest()
        {
            allure.CleanupResultDirectory();

        }

        [AfterStep]
        public void afterTest()
        {
           //var stepcontext = ScenarioStepContext.Current.StepInfo.Text;
           //AllureLifecycle.Instance.UpdateStep(step => { step.name = stepcontext; });
        }

        [BeforeScenario]
        public async Task BeforeTest()
        {
            _playwright = await Playwright.CreateAsync();

            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false  // Set to true for CI
            });

            _context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = 1536, Height = 816 }
            });

            //_context = await _browser.NewContextAsync();
            _page = await _context.NewPageAsync();
            _page.GotoAsync("https://naveenautomationlabs.com/opencart/index.php?route=account/login");
            // await Task.Delay(-1);
            Console.WriteLine("Browser launched and page created.");
        }

        [AfterScenario]
        public async Task AfterTest()
        {
            await _page.CloseAsync();
            await _context.CloseAsync();
            await _browser.CloseAsync();
            _playwright.Dispose();

            Console.WriteLine("Browser closed and resources cleaned up.");
        }
    }
}
