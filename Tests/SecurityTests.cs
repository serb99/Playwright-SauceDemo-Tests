using UIAutomation.SauceDemo.Fixtures;
using UIAutomation.SauceDemo.Helpers;
using UIAutomation.SauceDemo.Pages;
using UIAutomation.SauceDemo.Tests;
using UIAutomation.SauceDemo.Models;
namespace UIAutomation.SauceDemo.SecurityTests
{
    public class SecurityTests(BrowserFixture browserFixture) : BaseTest(browserFixture)
    {
        [Fact]
        public async Task ThePasswordInputShouldBeMasked()
        {
            await LoginPage.UsernameInput.FillAsync("standard_user");
            await LoginPage.PasswordInput.FillAsync("secret_sauce");

            var type = await LoginPage.PasswordInput.GetAttributeAsync("type");
            Assert.Equal("password", type);

            TestPassed = true;
        }

        [Fact]
        public async Task NoPasswordShouldBeDisplayedInURL()
        {
            await LoginAsync();

            var url = Page.Url;

            Assert.DoesNotContain("secret_sauce", url);
            Assert.DoesNotContain("password", url);

            TestPassed = true;
        }

        [Fact]
        public async Task UserShouldNotBeAbleToAccessInventoryWithoutLogin()
        {
            await Page.GotoAsync("https://www.saucedemo.com/inventory.html");

            var url = Page.Url;
            await Page.WaitForSelectorAsync("#login-button");
            
            Assert.Equal("https://www.saucedemo.com/", url);

            TestPassed = true;
        }

        [Fact]
        public async Task NoSensitiveDataShouldBeExposedInLocalStorage()
        {
            await LoginAsync();

            var localStorage = await Page.EvaluateAsync<string>("() => JSON.stringify(window.localStorage)");
            var sessionStorage = await Page.EvaluateAsync<string>("() => JSON.stringify(window.sessionStorage)");

            Assert.DoesNotContain("secret_sauce", localStorage);
            Assert.DoesNotContain("secret_sauce", sessionStorage);
            Assert.DoesNotContain("password", localStorage);
            Assert.DoesNotContain("password", sessionStorage);

            TestPassed = true;
        }

        [Fact]
        public async Task BackButtonAfterLogoutShouldNotAccessProtectedPages()
        {
            NavigationHelper navigationHelper = new(Page);
            
            await LoginAsync();

            await navigationHelper.SelectPageFromMenu(NavigationPageModel.Logout);

            await Page.GoBackAsync();
            await Page.WaitForSelectorAsync("#login-button");

            var url = Page.Url;
            Assert.Equal("https://www.saucedemo.com/", url);

            TestPassed = true;
        }

        [Fact]
        public async Task SessionShouldBeClearedAfterLogout()
        {
            NavigationHelper navigationHelper = new(Page);

            await LoginAsync();
            await navigationHelper.SelectPageFromMenu(NavigationPageModel.Logout);

            var localStorage = await Page.EvaluateAsync<string>("() => JSON.stringify(window.localStorage)");
            var sessionStorage = await Page.EvaluateAsync<string>("() => JSON.stringify(window.sessionStorage)");

            Assert.DoesNotContain("session", localStorage);
            Assert.DoesNotContain("session", sessionStorage);

            TestPassed = true;
        }
    }
}