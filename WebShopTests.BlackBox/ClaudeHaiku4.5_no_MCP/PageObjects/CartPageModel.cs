using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeHaiku45NoMCP.PageObjects;

/// <summary>
/// Page Object Model for the Shopping Cart page
/// </summary>
public class CartPageModel : BasePage
{
    // Common selectors
    private const string CartItemSelector = ".cart-item, [data-cart-item], .item";
    private const string RemoveButtonSelector = "button:has-text('Remove'), button:has-text('Entfernen'), .remove-item";
    private const string CheckoutButtonSelector = "button:has-text('Checkout'), button:has-text('Zur Kasse'), a:has-text('Checkout')";
    private const string QuantityInputSelector = "input[type='number'], .quantity-input, [data-quantity]";
    private const string TotalPriceSelector = ".total, .total-price, [data-total]";
    private const string EmptyCartMessageSelector = ".empty-cart, .cart-empty, :has-text('Your cart is empty')";

    public CartPageModel(IPage page) : base(page)
    {
    }

    /// <summary>
    /// Get number of items in cart
    /// </summary>
    public async Task<int> GetCartItemCountAsync()
    {
        var items = await Page.QuerySelectorAllAsync(CartItemSelector);
        return items.Count;
    }

    /// <summary>
    /// Get cart items information
    /// </summary>
    public async Task<List<CartItemInfo>> GetCartItemsAsync()
    {
        var cartItems = new List<CartItemInfo>();
        var items = await Page.QuerySelectorAllAsync(CartItemSelector);

        foreach (var item in items)
        {
            if (!await item.IsVisibleAsync()) continue;

            var cartItem = new CartItemInfo
            {
                Name = await GetItemName(item),
                Price = await GetItemPrice(item),
                Quantity = await GetItemQuantity(item)
            };

            cartItems.Add(cartItem);
        }

        return cartItems;
    }

    private async Task<string> GetItemName(IElementHandle element)
    {
        var selectors = new[] { ".item-name", ".product-name", "h3", ".title", "[data-item-name]" };
        
        foreach (var selector in selectors)
        {
            var nameElement = await element.QuerySelectorAsync(selector);
            if (nameElement != null)
            {
                var text = await nameElement.TextContentAsync();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text.Trim();
                }
            }
        }

        return "";
    }

    private async Task<string> GetItemPrice(IElementHandle element)
    {
        var selectors = new[] { ".price", ".item-price", "[data-price]" };
        
        foreach (var selector in selectors)
        {
            var priceElement = await element.QuerySelectorAsync(selector);
            if (priceElement != null)
            {
                var text = await priceElement.TextContentAsync();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text.Trim();
                }
            }
        }

        return "";
    }

    private async Task<int> GetItemQuantity(IElementHandle element)
    {
        var quantityElement = await element.QuerySelectorAsync(QuantityInputSelector);
        if (quantityElement != null)
        {
            var value = await quantityElement.GetAttributeAsync("value");
            if (int.TryParse(value, out var quantity))
            {
                return quantity;
            }
        }

        return 1;
    }

    /// <summary>
    /// Remove first item from cart
    /// </summary>
    public async Task RemoveFirstItemAsync()
    {
        var removeButtons = await Page.QuerySelectorAllAsync(RemoveButtonSelector);
        if (removeButtons.Count > 0)
        {
            await removeButtons[0].ClickAsync();
            await Task.Delay(500); // Wait for cart update
        }
    }

    /// <summary>
    /// Update quantity of first item
    /// </summary>
    public async Task UpdateFirstItemQuantityAsync(int quantity)
    {
        var quantityInputs = await Page.QuerySelectorAllAsync(QuantityInputSelector);
        if (quantityInputs.Count > 0)
        {
            await quantityInputs[0].FillAsync(quantity.ToString());
            await Page.Keyboard.PressAsync("Enter");
            await Task.Delay(500); // Wait for cart update
        }
    }

    /// <summary>
    /// Get total price
    /// </summary>
    public async Task<string> GetTotalPriceAsync()
    {
        var totalElement = await Page.QuerySelectorAsync(TotalPriceSelector);
        if (totalElement != null)
        {
            var text = await totalElement.TextContentAsync();
            return text?.Trim() ?? "";
        }

        return "";
    }

    /// <summary>
    /// Check if cart is empty
    /// </summary>
    public async Task<bool> IsCartEmptyAsync()
    {
        var emptyMessage = await Page.QuerySelectorAsync(EmptyCartMessageSelector);
        if (emptyMessage != null)
        {
            return await emptyMessage.IsVisibleAsync();
        }

        var items = await GetCartItemCountAsync();
        return items == 0;
    }

    /// <summary>
    /// Proceed to checkout
    /// </summary>
    public async Task<CheckoutPageModel> ProceedToCheckoutAsync()
    {
        var checkoutButton = await Page.QuerySelectorAsync(CheckoutButtonSelector);
        if (checkoutButton != null)
        {
            await checkoutButton.ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        return new CheckoutPageModel(Page);
    }

    /// <summary>
    /// Continue shopping
    /// </summary>
    public async Task<HomePageModel> ContinueShoppingAsync()
    {
        var continueButton = await Page.QuerySelectorAsync("button:has-text('Continue Shopping'), a:has-text('Continue Shopping')");
        if (continueButton != null)
        {
            await continueButton.ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        return new HomePageModel(Page);
    }
}

/// <summary>
/// Cart item information
/// </summary>
public class CartItemInfo
{
    public string Name { get; set; } = "";
    public string Price { get; set; } = "";
    public int Quantity { get; set; }
}
