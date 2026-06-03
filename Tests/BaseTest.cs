using UIAutomation.SauceDemo.Fixtures;
using Microsoft.Playwright;
using UIAutomation.SauceDemo.Pages;
using UIAutomation.SauceDemo.Helpers;
using System.Diagnostics;

namespace UIAutomation.SauceDemo.Tests
{
    public abstract class BaseTest : IClassFixture<BrowserFixture>, IAsyncLifetime, IDisposable
    {
        protected readonly BrowserFixture _browserFixture;
        protected PageFixture _pageFixture;
        protected NavigationHelper navigationHelper = null!;
        protected CartHelper cartHelper = null!;
        protected IPage Page => _pageFixture.Page;
        protected bool TestPassed {get; set;} = false;

        //Page objects
        protected LoginPage LoginPage = null!;

        protected BaseTest(BrowserFixture browserFixture)
        {
            _browserFixture = browserFixture;
                        
            // Create a fresh page for each test
            _pageFixture = new PageFixture(_browserFixture);
        }

        public async Task InitializeAsync()
        {
            // Initialize page objects
            LoginPage = new LoginPage(Page);

            // Initialize helpers
            navigationHelper = new NavigationHelper(Page);
            cartHelper = new CartHelper(Page);

            // Navigate to the base URL before each test
            await Page.GotoAsync("https://www.saucedemo.com/");
        }

        public async Task LoginAsync(string? user = null, string? pass = null)
        {
            user ??= "standard_user";
            pass ??= "secret_sauce";

            await LoginPage!.LoginAsync(user, pass);
        }

        protected async Task CaptureArtifactsAsync(string artifactName)
        {
            // Make sure the folder for artifacts exists
            Directory.CreateDirectory("TestArtifacts");

            // Build a timestamp to make filenames unique
            var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");

            // Remove spaces
            var safeName = artifactName.Replace(" ", "_");

            // Build full file paths
            var screenshotPath = Path.Combine("TestArtifacts", $"{safeName}_{timestamp}.png");
            var htmlPath = Path.Combine("TestArtifacts", $"{safeName}_{timestamp}.html");

            try
            {
                // Capture screenshot
                await Page.ScreenshotAsync(new()
                {
                    Path = screenshotPath,
                    FullPage = true
                });

                // Capture html
                var content = await Page.ContentAsync();

                //Save HTML
                await File.WriteAllTextAsync(htmlPath, content);

                // Log artifact paths
                Console.WriteLine($"Saved artifacts: {screenshotPath}, {htmlPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to capture artifacts: {ex}");
            }
        }

        public Task DisposeAsync() => Task.CompletedTask;

        public void Dispose()
        {
            if (!TestPassed)
            {
                try
                {
                    // Extract the test name using the call stack and pass it to the CaptureArtifactsAsync method
                    var testName = new StackTrace().GetFrame(1)?.GetMethod()?.Name ?? "UnknownTest";
                    CaptureArtifactsAsync(GetType().Name).Wait();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to capture artifacts at Dispose: {ex}");
                }
            }
            // Clean up the page after each test
            _pageFixture?.Dispose();
        }
    }
}