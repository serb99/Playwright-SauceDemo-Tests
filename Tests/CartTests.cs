using UIAutomation.SauceDemo.Fixtures;
using UIAutomation.SauceDemo.Pages;

namespace UIAutomation.SauceDemo.Tests;
public class CartTests : BaseTest
{
    private readonly CartPage cartPage;

    public CartTests(BrowserFixture browserFixture) : base(browserFixture)
    {
        cartPage = new CartPage(Page);
    }

    [Fact]
    public async Task CanRemoveItemFromCart()
    {
        await LoginAsync();

        await cartPage.AddItems_AndGoToCart();
        
        Assert.True(await cartPage.IsCartCorrectlyUpdatedAfterRemovingItem("Sauce Labs Onesie"));

        TestPassed = true;
    }

    [Fact]
    public async Task CanAccessProductDetails()
    {
        await LoginAsync();

        await cartPage.AddItems_AndGoToCart();
        await cartPage.ClickOnItemHyperlink("Sauce Labs Bike Light");

        Assert.True(await cartPage.CheckItemDetailsPageAreDisplayed());

        TestPassed = true;
    }

    [Fact]
    public async Task CanContinueShopping()
    {
        await LoginAsync();

        await cartPage.AddItems_AndGoToCart();
        await cartPage.ContinueShoppingButton.ClickAsync();

        Assert.True(await cartPage.IsPageSubtitleVisible("Products"));

        TestPassed = true;
    }

    [Fact]
    public async Task CanCheckout()
    {
        await LoginAsync();

        await cartPage.AddItems_AndGoToCart();
        await cartPage.CheckoutButton.ClickAsync();    
        
        Assert.True(await cartPage.IsPageSubtitleVisible("Checkout: Your Information"));

        TestPassed = true;
    }
}