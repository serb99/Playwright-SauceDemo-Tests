using Microsoft.Playwright;
using UIAutomation.SauceDemo.Models;
using UIAutomation.SauceDemo.Helpers;

namespace UIAutomation.SauceDemo.Pages
{
    public class InventoryPage(IPage page) : BasePage(page)
    {
        public ILocator InventoryTitle => _page.Locator("//span[@class='title']");
        public ILocator InventoryItemsDescription => _page.Locator("//div[@class='inventory_item_description']");
        public ILocator InventoryDetails => _page.Locator("//div[@class='inventory_details']");
        public ILocator Filter => _page.Locator("xpath=//select[@class='product_sort_container']");

        public async Task<bool> IsInventoryTitleVisibleAsync()
        {
            return await InventoryTitle.IsVisibleAsync();
        }

        public ILocator GetInventoryItemByLabel(string label)
        {
            return InventoryItemsDescription.Locator($"xpath=//a//div[text()='{label}']");
        }

        public async Task<bool> AreInventoryDetailsDisplayed_AfterClickingOnItemHyperlink(string label)
        {
            var item = GetInventoryItemByLabel(label);

            if (await item.IsVisibleAsync())
            {
                await item.ClickAsync();
            }
            else
            {
                throw new Exception($"Item with label '{label}' is not visible.");
            }

            return await InventoryDetails.IsVisibleAsync();
        }

        public async Task AddToCartItemByLabel(string label)
        {
            var names = await GetItemNamesAsync();

            if (!names.Any(name => name.Equals(label, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception($"Item with label '{label}' is not available.");
            }

            var item = GetInventoryItemByLabel(label).Locator("xpath=/../../../div[@class='pricebar']//button[text()='Add to cart']");

            if (await item.IsVisibleAsync())
            {
                await item.ClickAsync();
            }
            else
            {
                throw new Exception($"Add to Cart button for item with label '{label}' is not visible.");
            }
        }

        public async Task RemoveFromCartItemByLabel(string label)
        {
            var names = await GetItemNamesAsync();
            
            if (!names.Any(name => name.Equals(label, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception($"Item with label '{label}' is not available.");
            }

            var item = GetInventoryItemByLabel(label).Locator("xpath=../../../div[@class='pricebar']//button[text()='Remove']");

            if (await item.IsVisibleAsync())
            {
                await item.ClickAsync();
            }
            else
            {
                throw new Exception($"Remove button for item with label '{label}' is not visible.");
            }
        }

        public async Task <List<string>> GetItemNamesAsync()
        {
             var names = await InventoryItemsDescription
                .Locator("xpath=//a//div")
                .AllInnerTextsAsync();
            
            return names.ToList();
        }

        public async Task <List<double>> GetItemPricesAsync()
        {
            var prices = await InventoryItemsDescription
                .Locator("xpath=//div[@class='pricebar']/div")
                .AllInnerTextsAsync();
            
            return prices.Select(p => double.Parse(p.Replace("$", ""))).ToList();
        }

        public async Task SelectFilterOptionAsync(SortingOptionsModel option)
        {
            var value = option switch
            {
              SortingOptionsModel.NameAsc => "az",
              SortingOptionsModel.NameDesc => "za",
              SortingOptionsModel.PriceAsc => "lohi",
              SortingOptionsModel.PriceDesc => "hilo",
              _ => throw new ArgumentException("Invalid sorting option", nameof(option))
            };
            
            await Filter.SelectOptionAsync(value);
        }
    
        public async Task<int> GetActualAddedItemsCountAsync()
        {
            // This method counts the number of items with the "Remove" button, which indicates they have been added to the cart
            var removeButtons = _page.Locator("//div[@class='pricebar']//button[text()='Remove']");
            return await removeButtons.CountAsync();
        }

        public async Task<bool> IsCartCountMatchingActualAddedItemsAsync()
        {
            var actualAddedItemsCount = await GetActualAddedItemsCountAsync();
            CartHelper cartHelper = new CartHelper(_page);

            return await cartHelper.CartCountIsAsync(actualAddedItemsCount);
        }

        public async Task ClickOnItemHyperlink(string label)
        {
            var item = GetInventoryItemByLabel(label);
            await item.ClickAsync();
        }
    }
}