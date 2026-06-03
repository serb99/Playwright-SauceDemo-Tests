using Microsoft.Playwright;

namespace UIAutomation.SauceDemo.Fixtures
{
    public class PageFixture : IDisposable
    {
        public IPage Page { get; private set; }
        public PageFixture(BrowserFixture browserFixture)
        {
            // Create a new page for each test using the shared browser instance
            Page = browserFixture?.Browser?.NewPageAsync().Result ?? throw new InvalidOperationException("Browser or BrowserFixture is null");
        }

        public void Dispose()
        {
            Page.CloseAsync().Wait();
        }
    }
}