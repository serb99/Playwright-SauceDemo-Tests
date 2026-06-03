using Microsoft.Playwright;
using UIAutomation.SauceDemo.Pages;

public class CheckOutCompletePage(IPage page): BasePage(page)
{
    public ILocator BackHome => _page.Locator("//button[@id='back-to-products']");

    public InventoryPage inventoryPage => new InventoryPage(_page);
    public CartPage cartPage => new CartPage(_page);
    public CheckOutPage checkOutPage => new CheckOutPage(_page);
    public CheckOutOverviewPage checkOutOverviewPage => new CheckOutOverviewPage(_page);
}