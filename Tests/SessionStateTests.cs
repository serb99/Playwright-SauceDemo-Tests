using UIAutomation.SauceDemo.Fixtures;
using UIAutomation.SauceDemo.Helpers;
using UIAutomation.SauceDemo.Pages;
using UIAutomation.SauceDemo.Models;

namespace UIAutomation.SauceDemo.Tests
{
    public class SessionStateTests : BaseTest
    {
        private InventoryPage inventory;
        private CartHelper cart;
        private NavigationHelper nav;

        public SessionStateTests(BrowserFixture browserFixture) : base(browserFixture)
        {
            inventory = new (Page);
            cart = new (Page);
            nav = new (Page);
        }

        [Fact]
        public async Task CartPersistsAfterLogout()
        {
            // login with standard user
            await LoginAsync();
            await inventory.AddToCartItemByLabel("Sauce Labs Backpack");

            Assert.True(await cart.CartCountIsAsync(1));

            await nav.SelectPageFromMenu(NavigationPageModel.Logout);
            Assert.True(await LoginPage.IsLoginButtonVisibleAsync());

            // login again with standard user and assert the cart contains 1 element
            await LoginAsync();
            Assert.True(await cart.CartCountIsAsync(1));

            TestPassed = true;
        }

        [Fact]
        public async Task CartDoesntLeakBetweenUsers()
        {
            await LoginAsync();

            await inventory.AddToCartItemByLabel("Sauce Labs Onesie");
            await inventory.AddToCartItemByLabel("Sauce Labs Bolt T-Shirt");

            Assert.True(await cart.CartCountIsAsync(2));

            await nav.SelectPageFromMenu(NavigationPageModel.Logout);
            Assert.True(await LoginPage.IsLoginButtonVisibleAsync());
            
            await LoginAsync("problem_user");
            // The cart should be empty, but SauceDemo leaks the cart.
            Assert.True(await cart.CartCountIsAsync(0));

            TestPassed = true;
        }
    }
}
