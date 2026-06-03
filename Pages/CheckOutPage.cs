using Microsoft.Playwright;
using UIAutomation.SauceDemo.Helpers;
using UIAutomation.SauceDemo.Models;
using UIAutomation.SauceDemo.Pages;

public class CheckOutPage(IPage page) : BasePage(page)
{
    public ILocator FirstName => _page.Locator("//input[@id='first-name']");
    public ILocator LastName => _page.Locator("//input[@id='last-name']");
    public ILocator PostalCode => _page.Locator("//input[@id='postal-code']");
    public ILocator CancelButton => _page.Locator("//button[contains(@class, 'cart_cancel')]");
    public ILocator ContinueButton => _page.Locator("//input[@type='submit']");
    public ILocator ErrorMessage => _page.Locator("//div[contains(@class, 'error-message')]//h3");

    public CartPage cartPage => new CartPage(_page);
    public InventoryPage inventoryPage => new InventoryPage(_page);
    
    public async Task FillInRequiredFields(CheckOutPageModel checkOutPageModel)
    {
        await FirstName.FillAsync(checkOutPageModel.FirstName);
        await LastName.FillAsync(checkOutPageModel.LastName);
        await PostalCode.FillAsync(checkOutPageModel.ZipCode);
    }

    public async Task<string> GetErrorMessage()
    {
        if (!await ErrorMessage.IsVisibleAsync())
        {
            throw new Exception("Error message is not visible on the page");
        }

        return await ErrorMessage.InnerTextAsync();
    }

    public async Task AddItemsAndGoToCheckout()
    {
        NavigationHelper navigationHelper = new(_page);

        await inventoryPage.AddToCartItemByLabel("Sauce Labs Fleece Jacket");
        await inventoryPage.AddToCartItemByLabel("Test.allTheThings() T-Shirt (Red)");

        var cartPageDisplayed = await navigationHelper.ClickCartIcon_AndCheckIfCartPageIsOpen();

        if (!cartPageDisplayed)
        {
            throw new Exception ("Cart page did not open after clicking the cart icon.");
        }

        await cartPage.CheckoutButton.ClickAsync();

        var checkoutPageDisplayed = await IsPageSubtitleVisible("Checkout: Your Information");

        if (!checkoutPageDisplayed)
        {
            throw new Exception("Checkout page did not load correctly.");
        }
    }       
}