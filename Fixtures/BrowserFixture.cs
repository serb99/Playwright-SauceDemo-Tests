using UIAutomation.SauceDemo.Config;
using Microsoft.Playwright;

namespace UIAutomation.SauceDemo.Fixtures
{
    public class BrowserFixture : IAsyncLifetime
    {
       public IPlaywright? Playwright { get; private set; } 
       public IBrowser? Browser{ get; private set; }

       public async Task InitializeAsync()
        {
            // Start Playwright 
            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();

            // Determin the browser type based on configuration
            var browserType = ConfigReader.Browser.ToLower();

            IBrowserType selectedBrowser = browserType switch
            {
                "chromium" => Playwright.Chromium,
                "firefox" => Playwright.Firefox,
                "webkit" => Playwright.Webkit,
                _ => throw new ArgumentException($"Unsupported browser: {ConfigReader.Browser}")
            };

            // Launch the browser with config options
            Browser = await selectedBrowser.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = ConfigReader.Headless,
                SlowMo = 0
            });
        }

        public async Task DisposeAsync()
        {
            if (Browser != null)
                await Browser.CloseAsync();
                
            Playwright?.Dispose();
        }
    }
}