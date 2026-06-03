using UIAutomation.SauceDemo.Fixtures;
using UIAutomation.SauceDemo.Helpers;
using UIAutomation.SauceDemo.Pages;

namespace UIAutomation.SauceDemo.Tests
{
    public class VisualUserTests(BrowserFixture browserFixture) : BaseTest(browserFixture)
    {
        [Fact]
        public async Task TheCartButtonIsMisplaced()
        {
            NavigationHelper nav = new(Page);
            //Variables that describe the initial position of the cart button
            const double xcart = 1452.800048828125, ycart = 10;
            
            await LoginAsync("visual_user");
            Assert.True(await LoginPage.IsPageSubtitleVisible("Products"));

            var cart = await nav.CartLink.BoundingBoxAsync();

            Assert.NotEqual(xcart, cart!.X);
            Assert.NotEqual(ycart, cart!.Y);

            TestPassed = true;
        }

        [Fact]
        public async Task TheCheckoutButtonIsMisplaced()
        {
            //Variables that describe the initial position of the checkout button
            const double xcheckout = 1176.4000244140625, ycheckout = 411;
            InventoryPage inventoryPage = new (Page);
            NavigationHelper nav = new (Page);
            CartPage cart = new (Page);

            await LoginAsync("visual_user");
            Assert.True(await LoginPage.IsPageSubtitleVisible("Products"));
            await inventoryPage.AddToCartItemByLabel("Sauce Labs Backpack");
            Assert.True(await nav.ClickCartIcon_AndCheckIfCartPageIsOpen());

            var checkout = await cart.CheckoutButton.BoundingBoxAsync();

            Assert.NotEqual(xcheckout, checkout!.X);
            Assert.NotEqual(ycheckout, checkout!.Y);

            TestPassed = true;
        }
    }
}
