using Microsoft.Playwright;
using UIAutomation.SauceDemo.Helpers;

namespace UIAutomation.SauceDemo.Pages;
public class ItemDetailsPage(IPage page) : BasePage(page)
{
    public ILocator ItemDetailsPrice => _page.Locator("//div[@class='inventory_details_price']");
    public ILocator ItemDetailsButton => _page.Locator("//button[contains(@class, 'btn_inventory')]");
    public ILocator BackToProductsButton => _page.Locator("//button[contains(@class, 'inventory_details_back_button')]");
    
    public InventoryPage inventoryPage => new InventoryPage(_page);

    public async Task<string?> GetItemTitleAsync()
    {
        return await _page.Locator("//div[contains(@class, 'inventory_details_name')]").TextContentAsync();
    }
    
    public async Task<string> GetItemDetailsPriceTextAsync()
    {
        return await ItemDetailsPrice.InnerTextAsync();
    }

    public async Task<bool> IsCartUpdatedCorrectlyAfterAddingOrRemovingItem()
    {
        CartHelper cartHelper =  new CartHelper(_page);
        var cartCount = await cartHelper.GetCartItemCountAsync();

        await ItemDetailsButton.ClickAsync();
        var buttonText = await ItemDetailsButton.TextContentAsync();

        if (buttonText == "Remove")
        {
            var expectedCartCount = await cartHelper.GetCartItemCountAsync();

            return expectedCartCount == cartCount + 1;
        }
        else
        {
            var expectedCartCount = await cartHelper.GetCartItemCountAsync();

            return expectedCartCount == cartCount - 1;
        }
    }
}