using UIAutomation.SauceDemo.Pages;
using UIAutomation.SauceDemo.Fixtures;

namespace UIAutomation.SauceDemo.Tests;
public class ItemDetailsTests : BaseTest
{
    private readonly ItemDetailsPage itemDetailsPage;

    public ItemDetailsTests(BrowserFixture browserFixture) : base(browserFixture)
    {
        itemDetailsPage = new ItemDetailsPage(Page);
    }

    [Fact]
    public async Task UserIsRedirectedToTheDetailsPageOfTheSelectedItem()
    {
        await LoginAsync();

        await itemDetailsPage.inventoryPage.ClickOnItemHyperlink("Sauce Labs Backpack");

        Assert.Equal("$29.99", await itemDetailsPage.GetItemDetailsPriceTextAsync());

        TestPassed = true;
    }

    [Fact]
    public async Task TheCartIsUpdatedCorrectlyAfterAddingItem()
    {
        await LoginAsync();

        await itemDetailsPage.inventoryPage.AddToCartItemByLabel("Sauce Labs Backpack");
        await itemDetailsPage.inventoryPage.AddToCartItemByLabel("Sauce Labs Bike Light");
        await itemDetailsPage.inventoryPage.AddToCartItemByLabel("Sauce Labs Fleece Jacket");
      
        Assert.True(await itemDetailsPage.inventoryPage.AreInventoryDetailsDisplayed_AfterClickingOnItemHyperlink("Sauce Labs Bolt T-Shirt"));
        
        Assert.True(await itemDetailsPage.IsCartUpdatedCorrectlyAfterAddingOrRemovingItem());

        TestPassed = true;
    }

    [Fact]
    public async Task TheCartIsUpdatedCorrectlyAfterRemovingItem()
    {
        await LoginAsync();

        await itemDetailsPage.inventoryPage.AddToCartItemByLabel("Sauce Labs Backpack");
        await itemDetailsPage.inventoryPage.AddToCartItemByLabel("Sauce Labs Bike Light");
        await itemDetailsPage.inventoryPage.AddToCartItemByLabel("Sauce Labs Fleece Jacket");

        Assert.True(await itemDetailsPage.inventoryPage.AreInventoryDetailsDisplayed_AfterClickingOnItemHyperlink("Sauce Labs Bike Light"));
        
        Assert.True(await itemDetailsPage.IsCartUpdatedCorrectlyAfterAddingOrRemovingItem());

        TestPassed = true;
    }
}