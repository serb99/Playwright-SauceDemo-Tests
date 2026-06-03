using UIAutomation.SauceDemo.Fixtures;
using UIAutomation.SauceDemo.Models;
using UIAutomation.SauceDemo.Tests;

public class CheckOutCompleteTests : BaseTest
{
    private readonly CheckOutCompletePage checkOutCompletePage;

    public CheckOutCompleteTests(BrowserFixture browserFixture) : base(browserFixture)
    {
        checkOutCompletePage = new CheckOutCompletePage(Page);
    }

    [Fact]
    public async Task CanFinishTheOrder_AndGoBackToHomePage()
    {
        CheckOutPageModel checkOutPageModel = new();

        await LoginAsync();

        await checkOutCompletePage.inventoryPage.AddToCartItemByLabel("Sauce Labs Onesie");
        await checkOutCompletePage.inventoryPage.AddToCartItemByLabel("Sauce Labs Backpack");
        await checkOutCompletePage.inventoryPage.AddToCartItemByLabel("Sauce Labs Bike Light");

        Assert.True(await navigationHelper.ClickCartIcon_AndCheckIfCartPageIsOpen());
        await checkOutCompletePage.cartPage.CheckoutButton.ClickAsync();
        Assert.True(await checkOutCompletePage.IsPageSubtitleVisible("Checkout: Your Information"));
        await checkOutCompletePage.checkOutPage.FillInRequiredFields(checkOutPageModel);
        await checkOutCompletePage.checkOutPage.ContinueButton.ClickAsync();

        await checkOutCompletePage.checkOutOverviewPage.FinishButton.ClickAsync();
        Assert.True(await checkOutCompletePage.IsPageSubtitleVisible("Checkout: Complete!"));

        await checkOutCompletePage.BackHome.ClickAsync();
        Assert.True(await checkOutCompletePage.IsPageSubtitleVisible("Products"));

        TestPassed = true;
    }
}