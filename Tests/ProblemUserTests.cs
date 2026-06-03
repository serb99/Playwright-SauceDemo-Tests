using UIAutomation.SauceDemo.Fixtures;
using UIAutomation.SauceDemo.Models;
using UIAutomation.SauceDemo.Pages;

namespace UIAutomation.SauceDemo.Tests
{
    public class ProblemUserTests(BrowserFixture browserFixture) : BaseTest(browserFixture)
    {
        [Fact]
        public async Task UserCantAddAnotherProductInTheCart()
        {
            var inventory = new InventoryPage(Page);

            await LoginAsync("problem_user");
            await inventory.AddToCartItemByLabel("Sauce Labs Backpack");
            await inventory.AddToCartItemByLabel("Sauce Labs Bike Light");
            await inventory.AddToCartItemByLabel("Sauce Labs Onesie");

            var cartCount = cartHelper.GetCartItemCountAsync();

            // Issue: The user can't add another product in the cart.
            await inventory.AddToCartItemByLabel("Sauce Labs Bolt T-Shirt");

            // The cart count should be 4
            Assert.True(await cartHelper.CartCountIsAsync(3));

            TestPassed = true;
        }

        [Fact]
        public async Task UserCantRemoveProductsFromTheCart()
        {
            var inventory = new InventoryPage(Page);

            await LoginAsync("problem_user");
            await inventory.AddToCartItemByLabel("Sauce Labs Backpack");

            var cartCount = cartHelper.GetCartItemCountAsync();

            // Issue: The user can't remove the item from the cart
            await inventory.RemoveFromCartItemByLabel("Sauce Labs Backpack");
            
            // The cart count should be 0
            Assert.True(await cartHelper.CartCountIsAsync(1));

            TestPassed = true;
        }

        [Fact]
        public async Task UserIsRedirectedToAWrongDetailsPage_When_AccesingAProduct()
        {
            var inventory = new InventoryPage(Page);
            var detailPage = new ItemDetailsPage(Page);

            await LoginAsync("problem_user");

            await inventory.ClickOnItemHyperlink("Sauce Labs Onesie");
            var actualName = await detailPage.GetItemTitleAsync();

            // Issue: The name on the detail page of the accessed item is different than the name Sauce Labs Onesie
            Assert.Equal("Test.allTheThings() T-Shirt (Red)", actualName);

            TestPassed = true;
        }

        [Fact]
        public async Task UserCantFillInTheLastName()
        {
            CheckOutPageModel checkOutModel = new();
            var inventory = new InventoryPage(Page);
            var cart = new CartPage(Page);
            var checkout = new CheckOutPage(Page);

            await LoginAsync("problem_user");

            await inventory.AddToCartItemByLabel("Sauce Labs Backpack");
            Assert.True(await navigationHelper.ClickCartIcon_AndCheckIfCartPageIsOpen());
            await cart.CheckoutButton.ClickAsync();
            Assert.True(await checkout.IsPageSubtitleVisible("Checkout: Your Information"));

            await checkout.FillInRequiredFields(checkOutModel);
            
            // Issue: When typing in Last Name, each letter gets copied into First Name, one by one, while deleting the previous one
            Assert.False(await checkout.IsFieldFilledInAsync("Last Name"));

            TestPassed = true;
        }
    }
}