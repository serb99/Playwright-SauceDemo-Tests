using Microsoft.Playwright;

namespace UIAutomation.SauceDemo.Pages
{
    public class LoginPage(IPage page) : BasePage(page)
    {
        public ILocator UsernameInput => _page.Locator("//input[@id='user-name']");
        public ILocator PasswordInput => _page.Locator("//input[@id='password']");
        public ILocator LoginButton => _page.Locator("//input[@id='login-button']");
        private ILocator ErrorMessage => _page.Locator("//div[contains(@class, 'error-message-container')]");

        public async Task LoginAsync(string username, string password)
        {
            await UsernameInput.FillAsync(username);
            await PasswordInput.FillAsync(password);
            await LoginButton.ClickAsync();
        }

        public async Task<bool> IsErrorMessageVisibleAsync()
        {
            return await ErrorMessage.IsVisibleAsync();
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return await ErrorMessage.InnerTextAsync();
        }
        
        public async Task CloseErrorMessageAsync()
        {
            if (await ErrorMessage.IsVisibleAsync())
            {
                var closeButton = ErrorMessage.Locator("//button[@class='error-button']");
                await closeButton.ClickAsync();
            }
        }
    
        public async Task<bool> IsLoginButtonVisibleAsync()
        {
            return await LoginButton.IsVisibleAsync();
        }
    }
}