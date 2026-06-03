using Microsoft.Playwright;

namespace UIAutomation.SauceDemo.Helpers;
public class CartHelper
{
    private readonly IPage _page;

    public CartHelper(IPage page)
    {
        _page = page;
    }

    private ILocator CartBadge => _page.Locator("//div[@id='shopping_cart_container']");

    public async Task<int> GetCartItemCountAsync()
    {
        if (!await CartBadge.Locator("xpath=//span").IsVisibleAsync())
        {
            return 0;
        }
        
        var count = await CartBadge.InnerTextAsync();
        return int.Parse(count);
    }

    public async Task<bool> CartCountIsAsync(int expectedCount)
    {
        var badgeCount = await GetCartItemCountAsync();
        if (badgeCount != expectedCount)
        {
            throw new Exception($"Expected cart count to be {expectedCount}, but was {badgeCount}.");
        }
        
        return true;
    }
}