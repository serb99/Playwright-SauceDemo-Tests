using Microsoft.Playwright;

namespace UIAutomation.SauceDemo.Pages
{
    public abstract class BasePage
    {
        protected readonly IPage _page;

        public BasePage(IPage page)
        {
            _page = page;
        }

        public async Task<bool> IsPageSubtitleVisible(string subtitle)
        {
            var pageSubtitle = _page.Locator($"//span[@class='title'][text() = '{subtitle}']");
            return await pageSubtitle.IsVisibleAsync();
        }

        public async Task<bool> IsFieldFilledInAsync(string placeholder)
        {
            var input = _page.Locator($"//input[@placeholder='{placeholder}']");
            var value = await input.InputValueAsync();

            return !string.IsNullOrWhiteSpace(value);
        }
    }
}