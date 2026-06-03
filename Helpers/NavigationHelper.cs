using Microsoft.Playwright;
using UIAutomation.SauceDemo.Models;   

namespace UIAutomation.SauceDemo.Helpers;
public class NavigationHelper
{
    private readonly IPage _page;
    public ILocator CartLink => _page.Locator("//a[@class='shopping_cart_link']");
    private ILocator MenuButton => _page.Locator("//div[@class='bm-burger-button']//button");
    private ILocator NavigationMenu => _page.Locator("//nav[@class='bm-item-list']");
    private ILocator CloseMenuButton => _page.Locator("//div[@class='bm-cross-button']//button");
    
    public NavigationHelper(IPage page)
    {
        _page = page;
    }

    public async Task<bool> ClickCartIcon_AndCheckIfCartPageIsOpen()
    {
        await CartLink.ClickAsync();
        return await _page.Locator("//span[text()='Your Cart']").IsVisibleAsync();
    }

    public async Task<bool> ClickMenu_AndCheckIfMenuOpen()
    {
        await MenuButton.ClickAsync();
        await NavigationMenu.WaitForAsync(new () { State = WaitForSelectorState.Visible });
        return await NavigationMenu.IsVisibleAsync();
    }

    public async Task<bool> CloseMenu_AndCheckMenuClosed()
    {
        if (!await NavigationMenu.IsVisibleAsync())
        {
            throw new Exception("Navigation menu is not open, cannot close it.");
        }

        await CloseMenuButton.ClickAsync();
        await NavigationMenu.WaitForAsync(new () { State = WaitForSelectorState.Hidden });
        return await NavigationMenu.IsHiddenAsync();
    }
    
    public async Task SelectPageFromMenu(NavigationPageModel navigationPage)
    {
        var pageLink = navigationPage switch
        {
            NavigationPageModel.AllItems => "inventory_sidebar_link",
            NavigationPageModel.About => "about_sidebar_link",
            NavigationPageModel.Logout => "logout_sidebar_link",
            NavigationPageModel.ResetAppState => "reset_sidebar_link",
            _ => throw new ArgumentOutOfRangeException(nameof(navigationPage), navigationPage, null)
        };

        var openMenu = await ClickMenu_AndCheckIfMenuOpen();
        
        if (openMenu)
        {
            await NavigationMenu.Locator($"//a[@id='{pageLink}']").ClickAsync(); 

        }
        else
        {
            throw new InvalidOperationException("Menu did not open after clicking the menu button");
        } 
    }
} 