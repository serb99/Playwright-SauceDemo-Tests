using UIAutomation.SauceDemo.Fixtures;
using UIAutomation.SauceDemo.Pages;

namespace UIAutomation.SauceDemo.Tests
{
    public class ErrorUserTests(BrowserFixture browserFixture) : BaseTest(browserFixture)
    {
        [Fact]
        public async Task FilteringShowsErrorPopup()
        {
            InventoryPage inventoryPage = new (Page);
            string? dialogMessage = null;

            await LoginAsync("error_user");

            Assert.True(await LoginPage.IsPageSubtitleVisible("Products"));

            Page.Dialog += (_, dialog) =>
            {
                dialogMessage = dialog.Message;
                dialog.AcceptAsync();
            };

            // It triggers the JS alert pop up
            await inventoryPage.SelectFilterOptionAsync(Models.SortingOptionsModel.NameAsc);

            // Assert the JS alert appeard
            Assert.NotNull(dialogMessage);
            Assert.Contains("Sorting is broken!", dialogMessage);

            TestPassed = true;
        }
    }
}
