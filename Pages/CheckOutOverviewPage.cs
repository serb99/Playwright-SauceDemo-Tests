using Microsoft.Playwright;
using UIAutomation.SauceDemo.Helpers;
using UIAutomation.SauceDemo.Models;
using UIAutomation.SauceDemo.Pages;

public class CheckOutOverviewPage(IPage page) : BasePage(page)
{
    public ILocator ItemLabels => _page.Locator("//div[@class='cart_item_label']//a");
    public ILocator ItemPrice => _page.Locator("//div[@class='inventory_item_price']");
    public ILocator CancelButton => _page.Locator("//button[@id='cancel']");
    public ILocator FinishButton => _page.Locator("//button[@id='finish']");
    public ILocator TotalPrice => _page.Locator("//div[@class='summary_total_label']");
    public ILocator Tax => _page.Locator("//div[@class='summary_tax_label']");

    public InventoryPage inventoryPage => new InventoryPage(_page);
    public CartPage cartPage => new CartPage(_page);
    public CheckOutPage checkOutPage => new CheckOutPage(_page);

    public async Task<double> CalculateTheTotalPrice()
    {
        var prices = await ItemPrice.AllInnerTextsAsync();

        return prices
            .Select(p => double.Parse(p.Replace("$", "").Trim()))
            .Sum();
    }

    public async Task<bool> IsTheTotalCorrectlyCalculated()
    {
        var prices = await CalculateTheTotalPrice();
        var tax = double.Parse((await Tax.TextContentAsync())!.Replace("Tax:", "").Replace("$", "").Trim());
        var totalPrice = double.Parse((await TotalPrice.TextContentAsync())!.Replace("Total:","").Replace("$", "").Trim());

        return totalPrice == prices + tax;
    }

    public async Task AccessProductDetails(string label)
    {
        if (string.IsNullOrEmpty(label))
        {
            throw new Exception("The Product Name can't be null or empty!");
        }

        var productName = ItemLabels.Locator($"xpath=//div[contains(text(), '{label}')]");

        await productName.ClickAsync();
    }

    public async Task AddItemsInTheCart_AndFinishTheCheckout(CheckOutPageModel checkOutPageModel)
    {
        NavigationHelper navigationHelper = new NavigationHelper(_page);

        await inventoryPage.AddToCartItemByLabel("Sauce Labs Onesie");
        await inventoryPage.AddToCartItemByLabel("Sauce Labs Backpack");
        await inventoryPage.AddToCartItemByLabel("Sauce Labs Bike Light");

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

        await checkOutPage.FillInRequiredFields(checkOutPageModel);
        await checkOutPage.ContinueButton.ClickAsync();
    }
}