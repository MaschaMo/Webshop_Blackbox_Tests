using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeSonnet45.PageObjects;

/// <summary>
/// Page Object for the Shopping Cart
/// Handles cart item management and navigation to checkout
/// </summary>
public class CartPage
{
    private readonly IPage _page;

    // Locators
    private ILocator CartHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Ihr Warenkorb" });
    private ILocator CartItems => _page.Locator(".cart-item");
    private ILocator SubtotalElement => _page.Locator(".cart-summary .subtotal");
    private ILocator ShippingElement => _page.Locator(".cart-summary .shipping");
    private ILocator TotalElement => _page.Locator(".cart-summary .total");
    private ILocator ContinueShoppingButton => _page.GetByRole(AriaRole.Button, new() { Name = "Weiter einkaufen" });
    private ILocator CheckoutButton => _page.GetByRole(AriaRole.Button, new() { Name = "Zur Kasse" });
    private ILocator EmptyCartMessage => _page.Locator(".empty-cart-message");

    public CartPage(IPage page)
    {
        _page = page;
    }

    public async Task<bool> IsCartPageVisibleAsync()
    {
        try
        {
            await CartHeading.WaitForAsync(new() { Timeout = 3000 });
            return await CartHeading.IsVisibleAsync();
        }
        catch
        {
            return false;
        }
    }

    public async Task<int> GetCartItemCountAsync()
    {
        var items = await CartItems.AllAsync();
        return items.Count;
    }

    public async Task<List<CartItemInfo>> GetCartItemsAsync()
    {
        var items = new List<CartItemInfo>();
        var itemElements = await CartItems.AllAsync();

        foreach (var item in itemElements)
        {
            var nameElement = item.Locator(".cart-item-name");
            var priceElement = item.Locator(".cart-item-price");
            var quantityElement = item.Locator(".quantity-display");

            var name = await nameElement.TextContentAsync();
            var priceText = await priceElement.TextContentAsync();
            var quantityText = await quantityElement.TextContentAsync();

            items.Add(new CartItemInfo
            {
                Name = name?.Trim() ?? "",
                PriceText = priceText?.Trim() ?? "",
                Quantity = int.TryParse(quantityText?.Trim(), out var qty) ? qty : 0
            });
        }

        return items;
    }

    public async Task<string> GetSubtotalAsync()
    {
        var text = await SubtotalElement.TextContentAsync();
        return text?.Trim() ?? "";
    }

    public async Task<string> GetShippingAsync()
    {
        var text = await ShippingElement.TextContentAsync();
        return text?.Trim() ?? "";
    }

    public async Task<string> GetTotalAsync()
    {
        var text = await TotalElement.TextContentAsync();
        return text?.Trim() ?? "";
    }

    public async Task ClickContinueShoppingAsync()
    {
        await ContinueShoppingButton.ClickAsync();
        await _page.WaitForTimeoutAsync(300);
    }

    public async Task ClickCheckoutAsync()
    {
        await CheckoutButton.ClickAsync();
        await _page.WaitForTimeoutAsync(500);
    }

    public async Task IncreaseQuantityForItemAsync(string productName)
    {
        var items = await CartItems.AllAsync();
        
        foreach (var item in items)
        {
            var nameElement = item.Locator(".cart-item-name");
            var name = await nameElement.TextContentAsync();
            
            if (name?.Contains(productName, StringComparison.OrdinalIgnoreCase) == true)
            {
                var plusButton = item.GetByRole(AriaRole.Button, new() { Name = "+" });
                await plusButton.ClickAsync();
                await _page.WaitForTimeoutAsync(300);
                return;
            }
        }
    }

    public async Task DecreaseQuantityForItemAsync(string productName)
    {
        var items = await CartItems.AllAsync();
        
        foreach (var item in items)
        {
            var nameElement = item.Locator(".cart-item-name");
            var name = await nameElement.TextContentAsync();
            
            if (name?.Contains(productName, StringComparison.OrdinalIgnoreCase) == true)
            {
                var minusButton = item.GetByRole(AriaRole.Button, new() { Name = "-" });
                await minusButton.ClickAsync();
                await _page.WaitForTimeoutAsync(300);
                return;
            }
        }
    }

    public async Task RemoveItemAsync(string productName)
    {
        var items = await CartItems.AllAsync();
        
        foreach (var item in items)
        {
            var nameElement = item.Locator(".cart-item-name");
            var name = await nameElement.TextContentAsync();
            
            if (name?.Contains(productName, StringComparison.OrdinalIgnoreCase) == true)
            {
                var removeButton = item.GetByRole(AriaRole.Button, new() { Name = "Entfernen" });
                await removeButton.ClickAsync();
                await _page.WaitForTimeoutAsync(300);
                return;
            }
        }
    }

    public async Task<bool> IsCartEmptyAsync()
    {
        try
        {
            return await EmptyCartMessage.IsVisibleAsync();
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> IsCheckoutButtonEnabledAsync()
    {
        return await CheckoutButton.IsEnabledAsync();
    }

    public async Task<int> GetQuantityForItemAsync(string productName)
    {
        var items = await CartItems.AllAsync();
        
        foreach (var item in items)
        {
            var nameElement = item.Locator(".cart-item-name");
            var name = await nameElement.TextContentAsync();
            
            if (name?.Contains(productName, StringComparison.OrdinalIgnoreCase) == true)
            {
                var quantityElement = item.Locator(".quantity-display");
                var quantityText = await quantityElement.TextContentAsync();
                return int.TryParse(quantityText?.Trim(), out var qty) ? qty : 0;
            }
        }
        
        return 0;
    }
}

public record CartItemInfo
{
    public string Name { get; init; } = "";
    public string PriceText { get; init; } = "";
    public int Quantity { get; init; }
}
