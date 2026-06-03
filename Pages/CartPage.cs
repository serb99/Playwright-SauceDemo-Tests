using Microsoft.Playwright;
using UIAutomation.SauceDemo.Helpers;

namespace UIAutomation.SauceDemo.Pages;
public class CartPage(IPage page) : BasePage(page)
{
    public ILocator CartItem => _page.Locator("//div[@class='cart_item']");
    public ILocator CheckoutButton => _page.Locator("//button[@id='checkout']");
    public ILocator ContinueShoppingButton => _page.Locator("//button[@id='continue-shopping']");

    public InventoryPage inventoryPage => new InventoryPage(_page);
    
    public async Task RemoveItemFromCart(string itemName)
    {
        if (!await IsItemInCart(itemName))
        {
            throw new Exception($"Item '{itemName}' is not in the cart.");
        }

        var removeButtonLocator =  CartItem.Locator($"xpath=//a//div[text() = '{itemName}']/../..//button");
        await removeButtonLocator.ClickAsync();
    }

    public async Task<bool> IsItemInCart(string itemName)
    {
        var itemLocator = _page.Locator($"//div[contains(text(), '{itemName}')]");

        return await itemLocator.CountAsync() > 0;
    }

    public async Task<bool> IsCartCorrectlyUpdatedAfterRemovingItem(string itemName)
    {
         CartHelper cartHelper = new CartHelper(_page);

         await RemoveItemFromCart(itemName);
        
         var countItemsInCart = await cartHelper.GetCartItemCountAsync();
         var countItemsAfterRemoving = await CartItem.CountAsync();
    
         return countItemsInCart == countItemsAfterRemoving;
    }

    public async Task ClickOnItemHyperlink(string itemName)
    {
        if (!await IsItemInCart(itemName))
        {
            throw new Exception($"Item '{itemName}' is not in the cart.");
        }

        await CartItem.Locator($"xpath=//a//div[text() = '{itemName}']").ClickAsync();
    }

    public async Task<bool> CheckItemDetailsPageAreDisplayed()
    {
        var detailsPageLocator = _page.Locator("//button[contains(@class, 'inventory_details_back_button')]");
        
        return await detailsPageLocator.IsVisibleAsync();
    }

    public async Task AddItems_AndGoToCart()
    {
        NavigationHelper navigationHelper = new NavigationHelper(_page);
        
        await inventoryPage.AddToCartItemByLabel("Sauce Labs Onesie");
        await inventoryPage.AddToCartItemByLabel("Sauce Labs Bike Light");

        var cartPageDisplayed = await navigationHelper.ClickCartIcon_AndCheckIfCartPageIsOpen();

        if (!cartPageDisplayed)
        {
            throw new Exception ("Cart page did not open after clicking the cart icon.");
        }
    }
}