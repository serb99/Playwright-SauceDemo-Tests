using UIAutomation.SauceDemo.Fixtures;
using UIAutomation.SauceDemo.Models;
using UIAutomation.SauceDemo.Tests;

public class CheckOutOverviewTests : BaseTest
{
    private readonly CheckOutOverviewPage checkOutOverviewPage;
    CheckOutPageModel pageModel = new();

    public CheckOutOverviewTests(BrowserFixture browserFixture) : base(browserFixture)
    {
        checkOutOverviewPage = new CheckOutOverviewPage(Page);
    }

    [Fact]
    public async Task CanFinishTheOrder()
    {
        await LoginAsync();

        await checkOutOverviewPage.AddItemsInTheCart_AndFinishTheCheckout(pageModel);

        Assert.True(await checkOutOverviewPage.IsTheTotalCorrectlyCalculated());
        await checkOutOverviewPage.FinishButton.ClickAsync();
        Assert.True(await checkOutOverviewPage.IsPageSubtitleVisible("Checkout: Complete!"));

        Assert.True(await cartHelper.CartCountIsAsync(0));

        TestPassed = true;
    }

    [Fact]
    public async Task CanAccessTheProductDetails()
    {
        await LoginAsync();

        await checkOutOverviewPage.AddItemsInTheCart_AndFinishTheCheckout(pageModel);

        await checkOutOverviewPage.AccessProductDetails("Sauce Labs Backpack");
        Assert.True(await checkOutOverviewPage.cartPage.CheckItemDetailsPageAreDisplayed());

        TestPassed = true;
    }

    [Fact]
    public async Task CanCancelTheOrder()
    {
        await LoginAsync();

        await checkOutOverviewPage.AddItemsInTheCart_AndFinishTheCheckout(pageModel);

        await checkOutOverviewPage.CancelButton.ClickAsync();
        Assert.True(await checkOutOverviewPage.IsPageSubtitleVisible("Products"));

        TestPassed = true;
    }
}