using UIAutomation.SauceDemo.Fixtures;

namespace UIAutomation.SauceDemo.Tests
{
    public class LoginTests(BrowserFixture browserFixture) : BaseTest(browserFixture)
    {
        
        [Fact]
        public async Task UserCanLoginWithValidCredentials()
        {
            await LoginAsync();

            // Verify that the user is redirected to the inventory page
            Assert.Equal("https://www.saucedemo.com/inventory.html", Page.Url);

            TestPassed = true;
        }

        [Theory]
        [InlineData("", "secret_sauce", "Username is required")]
        [InlineData("standard_user", "", "Password is required")]
        [InlineData("invalid_user", "invalid_password", "Username and password do not match any user in this service")]
        [InlineData("InvalidUser", "secret_sauce", "Username and password do not match any user in this service")]
        [InlineData("standard_user", "InvalidPassword", "Username and password do not match any user in this service")]
        
        public async Task ErrorMessagesAreDisplayed_WhenUserEntersInvalidCredentials(string username, string password, string message)
        {
            await LoginAsync(username, password);

            Assert.Contains(message, await LoginPage!.GetErrorMessageAsync());

            TestPassed = true;
        }

        [Fact]
        public async Task LockedOutUserCannotLogin()
        {
            await LoginAsync("locked_out_user", "secret_sauce");

            Assert.Contains("Sorry, this user has been locked out.", await LoginPage!.GetErrorMessageAsync());

            TestPassed = true;
        }

        [Fact]
        public async Task UserCanCloseErrorMessage()
        {
            await LoginAsync("invalid_user", "invalid_password");
            await LoginPage!.CloseErrorMessageAsync();

            Assert.True(await LoginPage!.IsErrorMessageVisibleAsync());

            TestPassed = true;
        }
    }
}