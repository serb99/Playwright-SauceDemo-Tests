using UIAutomation.SauceDemo.Fixtures;
using UIAutomation.SauceDemo.Pages;
using UIAutomation.SauceDemo.Models;
using static Microsoft.Playwright.Assertions;

namespace UIAutomation.SauceDemo.Tests
{
    public class InventoryTests : BaseTest
    {
        private readonly InventoryPage inventoryPage;

        public InventoryTests(BrowserFixture browserFixture) : base(browserFixture)
        {
            inventoryPage = new InventoryPage(Page);
        }

        [Fact]
        public async Task InventoryPage_IsDisplayedAfterLogin()
        {
            // log in with standard user credentials
            await LoginAsync();
            
            await inventoryPage.IsInventoryTitleVisibleAsync();

            TestPassed = true;
        }

        [Fact]
        public async Task CanAccessProductDetailsPage()
        {
            await LoginAsync();

            Assert.True(await inventoryPage.AreInventoryDetailsDisplayed_AfterClickingOnItemHyperlink("Sauce Labs Backpack"));

            TestPassed = true;
        }

        [Fact]
        public async Task CanAccessTheCartPage()
        {
            await LoginAsync();

            Assert.True(await navigationHelper.ClickCartIcon_AndCheckIfCartPageIsOpen());

            TestPassed = true;
        }

        [Fact]
        public async Task CanOpenAndCloseMenu()
        {
            await LoginAsync();

            Assert.True(await navigationHelper.ClickMenu_AndCheckIfMenuOpen());
            Assert.True(await navigationHelper.CloseMenu_AndCheckMenuClosed());

            TestPassed = true;
        }

        [Fact]
        public async Task CanLogoutFromMenu()
        {
            await LoginAsync();
            
            await navigationHelper.SelectPageFromMenu(NavigationPageModel.Logout);
            await LoginPage.IsLoginButtonVisibleAsync();

            TestPassed = true;
        }

        [Fact]
        public async Task CanAccessAboutPageFromMenu()
        {
            await LoginAsync();

            await navigationHelper.SelectPageFromMenu(NavigationPageModel.About);
            await Expect(Page).ToHaveURLAsync("https://saucelabs.com/");

            TestPassed = true;
        }

        [Fact]
        public async Task CanResetAppStateFromMenu()
        {
            await LoginAsync();

            await inventoryPage.AddToCartItemByLabel("Sauce Labs Backpack");
            await navigationHelper.SelectPageFromMenu(NavigationPageModel.ResetAppState);
            
            Assert.True(await cartHelper.CartCountIsAsync(0));

            TestPassed = true;
        }

        [Fact]
        public async Task CanAddItemsToCart()
        {
            await LoginAsync();

            await inventoryPage.AddToCartItemByLabel("Sauce Labs Backpack");
            await inventoryPage.AddToCartItemByLabel("Sauce Labs Bike Light");
            await inventoryPage.AddToCartItemByLabel("Sauce Labs Onesie");

            Assert.True(await inventoryPage.IsCartCountMatchingActualAddedItemsAsync());

            TestPassed = true;
        }

        [Fact]
        public async Task CanRemoveItemsFromCart()
        {
            await LoginAsync();

            await inventoryPage.AddToCartItemByLabel("Sauce Labs Backpack");
            await inventoryPage.AddToCartItemByLabel("Sauce Labs Bike Light");

            await inventoryPage.RemoveFromCartItemByLabel("Sauce Labs Backpack");

            Assert.True(await inventoryPage.IsCartCountMatchingActualAddedItemsAsync());

            TestPassed = true;
        }

        [Fact]
        public async Task CanFilterProductsByNameAscending()
        {
            await LoginAsync();

            await inventoryPage.SelectFilterOptionAsync(SortingOptionsModel.NameAsc);

            Assert.True(SortingHelper.IsAscending(await inventoryPage.GetItemNamesAsync()));

            TestPassed = true;
        }

        [Fact]
        public async Task CanFilterProductsByNameDescending()
        {
            await LoginAsync();

            await inventoryPage.SelectFilterOptionAsync(SortingOptionsModel.NameDesc);

            Assert.True(SortingHelper.IsDecending(await inventoryPage.GetItemNamesAsync()));

            TestPassed = true;
        }

        [Fact]
        public async Task CanFilterProductsByPriceAscending()
        {
            await LoginAsync();

            await inventoryPage.SelectFilterOptionAsync(SortingOptionsModel.PriceAsc);

            Assert.True(SortingHelper.IsAscending(await inventoryPage.GetItemPricesAsync()));

            TestPassed = true;
        }

        [Fact]
        public async Task CanFilterProductsByPriceDescending()
        {
            await LoginAsync();

            await inventoryPage.SelectFilterOptionAsync(SortingOptionsModel.PriceDesc);

            Assert.True(SortingHelper.IsDecending(await inventoryPage.GetItemPricesAsync()));

            TestPassed = true;
        }
    }
}