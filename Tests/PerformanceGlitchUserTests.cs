using System.Diagnostics;
using UIAutomation.SauceDemo.Fixtures;
using UIAutomation.SauceDemo.Pages;
using UIAutomation.SauceDemo.Models;

namespace UIAutomation.SauceDemo.Tests
{
    public class PerformanceGlitchUserTests(BrowserFixture browserFixture) : BaseTest(browserFixture)
    {
       [Fact]
       public async Task LogInIsSignificantlySlower()
        {
            var stopwatch = Stopwatch.StartNew();

            await LoginAsync("performance_glitch_user");
            await Page.WaitForURLAsync("**/inventory.html");
            stopwatch.Stop();

            // Assert performance issue, it takes more than 2 s to get to the Inventory page
            Assert.True(stopwatch.ElapsedMilliseconds > 2000);

            TestPassed = true;
        }

        [Fact]
        public async Task SortingFunctionalityIsSignificantSlower()
        {
            InventoryPage inventory = new(Page);

            await LoginAsync("performance_glitch_user");
            Assert.True(await LoginPage.IsPageSubtitleVisible("Products"));

            var stopwatch = Stopwatch.StartNew();

            await inventory.SelectFilterOptionAsync(SortingOptionsModel.NameDesc);
            stopwatch.Stop();

            Assert.True(SortingHelper.IsDecending(await inventory.GetItemNamesAsync()));
            // Performance issue, it takes longer to make the filtering
            Assert.True(stopwatch.ElapsedMilliseconds > 2000);

            TestPassed = true;
        }

        [Fact]
        public async Task GoingBackFromDetailsPageToInventoryTakesLonger()
        {
            ItemDetailsPage itemDetailsPage = new(Page);
            InventoryPage inventoryPage = new(Page);

            await LoginAsync("performance_glitch_user");
            Assert.True(await LoginPage.IsPageSubtitleVisible("Products"));

            Assert.True(await inventoryPage.AreInventoryDetailsDisplayed_AfterClickingOnItemHyperlink("Sauce Labs Bike Light"));

            var stopwatch = Stopwatch.StartNew();

            await itemDetailsPage.BackToProductsButton.ClickAsync();
            await Page.WaitForURLAsync("**/inventory.html");
            stopwatch.Stop();

            await inventoryPage.IsPageSubtitleVisible("Products");

            Assert.True(stopwatch.ElapsedMilliseconds > 2000);

            TestPassed = true;
        }
    }
}
