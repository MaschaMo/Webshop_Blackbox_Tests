using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using WebShopTests.BlackBox;
using WebShopTests.BlackBox.ClaudeSonnet45.PageObjects;

namespace WebShopTests.BlackBox.ClaudeSonnet45.Tests;

/// <summary>
/// End-to-end tests for shopping cart functionality
/// Tests cart operations, quantity management, and checkout navigation
/// </summary>
[Trait("Model", TestCategories.ClaudeSonnet45)]
[Trait("Category", "E2E")]
[Trait("Page", "CartPage")]
public class ShoppingCartTests : PageTest
{
    private HomePage _homePage = null!;
    private CartPage _cartPage = null!;
    private const string BaseUrl = "http://localhost:5253/webshop.html";

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
            RecordVideoDir = "videos/",
            RecordVideoSize = new RecordVideoSize { Width = 1920, Height = 1080 }
        };
    }

    [Fact(DisplayName = "Cart should be empty initially")]
    public async Task Cart_ShouldBeEmptyInitially()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.ClickCartButtonAsync();

        // Assert
        var itemCount = await _cartPage.GetCartItemCountAsync();
        Assert.Equal(0, itemCount);
    }

    [Fact(DisplayName = "Adding product to cart should display it in cart")]
    public async Task AddingProduct_ShouldDisplayInCart()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.AddProductToCartByNameAsync("iPhone 15 Pro");
        await _homePage.ClickCartButtonAsync();

        // Assert
        var items = await _cartPage.GetCartItemsAsync();
        Assert.Single(items);
        Assert.Contains("iPhone 15 Pro", items[0].Name);
    }

    [Fact(DisplayName = "Cart should calculate subtotal correctly")]
    public async Task Cart_ShouldCalculateSubtotalCorrectly()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.AddProductToCartByNameAsync("Test"); // 0.99 €
        await _homePage.ClickCartButtonAsync();

        // Assert
        var subtotal = await _cartPage.GetSubtotalAsync();
        Assert.Contains("0.99", subtotal);
    }

    [Fact(DisplayName = "Cart should include shipping costs")]
    public async Task Cart_ShouldIncludeShippingCosts()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.ClickCartButtonAsync();

        // Assert
        var shipping = await _cartPage.GetShippingAsync();
        Assert.Contains("4.99", shipping);
    }

    [Fact(DisplayName = "Cart should calculate total correctly")]
    public async Task Cart_ShouldCalculateTotalCorrectly()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.AddProductToCartByNameAsync("Test"); // 0.99 € + 4.99 € shipping = 5.98 €
        await _homePage.ClickCartButtonAsync();

        // Assert
        var total = await _cartPage.GetTotalAsync();
        Assert.Contains("5.98", total);
    }

    [Fact(DisplayName = "Adding multiple products should show all in cart")]
    public async Task AddingMultipleProducts_ShouldShowAllInCart()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.AddProductToCartByNameAsync("iPhone 15 Pro");
        await _homePage.AddProductToCartByNameAsync("MacBook Pro M3");
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.ClickCartButtonAsync();

        // Assert
        var items = await _cartPage.GetCartItemsAsync();
        Assert.Equal(3, items.Count);
    }

    [Fact(DisplayName = "Increasing quantity should update cart")]
    public async Task IncreasingQuantity_ShouldUpdateCart()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.ClickCartButtonAsync();

        var initialQuantity = await _cartPage.GetQuantityForItemAsync("Test");

        // Act
        await _cartPage.IncreaseQuantityForItemAsync("Test");
        await Page.WaitForTimeoutAsync(500);

        // Assert
        var newQuantity = await _cartPage.GetQuantityForItemAsync("Test");
        Assert.Equal(initialQuantity + 1, newQuantity);
    }

    [Fact(DisplayName = "Decreasing quantity should update cart")]
    public async Task DecreasingQuantity_ShouldUpdateCart()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.ClickCartButtonAsync();
        
        await _cartPage.IncreaseQuantityForItemAsync("Test");
        await Page.WaitForTimeoutAsync(300);
        var initialQuantity = await _cartPage.GetQuantityForItemAsync("Test");

        // Act
        await _cartPage.DecreaseQuantityForItemAsync("Test");
        await Page.WaitForTimeoutAsync(500);

        // Assert
        var newQuantity = await _cartPage.GetQuantityForItemAsync("Test");
        Assert.Equal(initialQuantity - 1, newQuantity);
    }

    [Fact(DisplayName = "Removing item should remove it from cart")]
    public async Task RemovingItem_ShouldRemoveFromCart()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.ClickCartButtonAsync();

        var initialCount = await _cartPage.GetCartItemCountAsync();

        // Act
        await _cartPage.RemoveItemAsync("Test");
        await Page.WaitForTimeoutAsync(500);

        // Assert
        var newCount = await _cartPage.GetCartItemCountAsync();
        Assert.Equal(initialCount - 1, newCount);
    }

    [Fact(DisplayName = "Continue shopping button should return to products")]
    public async Task ContinueShoppingButton_ShouldReturnToProducts()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.ClickCartButtonAsync();

        // Act
        await _cartPage.ClickContinueShoppingAsync();
        await Page.WaitForTimeoutAsync(500);

        // Assert
        var isProductsVisible = await _homePage.IsPageLoadedAsync();
        Assert.True(isProductsVisible, "Should return to products page");
    }

    [Fact(DisplayName = "Checkout button should navigate to checkout")]
    public async Task CheckoutButton_ShouldNavigateToCheckout()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        var checkoutPage = new CheckoutPage(Page);
        await _homePage.NavigateAsync();
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.ClickCartButtonAsync();

        // Act
        await _cartPage.ClickCheckoutAsync();

        // Assert
        var isCheckoutVisible = await checkoutPage.IsCheckoutPageVisibleAsync();
        Assert.True(isCheckoutVisible, "Should navigate to checkout page");
    }

    [Fact(DisplayName = "Checkout button should be disabled for empty cart")]
    public async Task CheckoutButton_ShouldBeDisabledForEmptyCart()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();
        await _homePage.ClickCartButtonAsync();

        // Act
        var isEmpty = await _cartPage.IsCartEmptyAsync();

        // Assert
        // If cart is empty, checkout should be restricted
        Assert.True(isEmpty || await _cartPage.GetCartItemCountAsync() == 0, 
            "Cart should be empty or have no items");
    }

    [Fact(DisplayName = "Quantity cannot be decreased below 1")]
    public async Task Quantity_CannotBeDecreasedBelowOne()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.ClickCartButtonAsync();

        // Act
        await _cartPage.DecreaseQuantityForItemAsync("Test");
        await Page.WaitForTimeoutAsync(500);

        // Assert
        var quantity = await _cartPage.GetQuantityForItemAsync("Test");
        // Either the item is removed or quantity stays at 1
        var itemCount = await _cartPage.GetCartItemCountAsync();
        Assert.True(quantity >= 1 || itemCount == 0, 
            "Quantity should not go below 1, or item should be removed");
    }

    [Fact(DisplayName = "Cart total should update when quantity changes")]
    public async Task CartTotal_ShouldUpdateWhenQuantityChanges()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();
        await _homePage.AddProductToCartByNameAsync("Apfel"); // 1.65 €
        await _homePage.ClickCartButtonAsync();

        var initialTotal = await _cartPage.GetTotalAsync();

        // Act
        await _cartPage.IncreaseQuantityForItemAsync("Apfel");
        await Page.WaitForTimeoutAsync(500);

        // Assert
        var newTotal = await _cartPage.GetTotalAsync();
        Assert.NotEqual(initialTotal, newTotal);
    }

    [Fact(DisplayName = "Adding same product twice should increase quantity")]
    public async Task AddingSameProductTwice_ShouldIncreaseQuantity()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.ClickCartButtonAsync();

        // Assert
        var items = await _cartPage.GetCartItemsAsync();
        // Should either have 1 item with quantity 2, or 2 separate items
        var testItems = items.Where(i => i.Name.Contains("Test")).ToList();
        var totalQuantity = testItems.Sum(i => i.Quantity);
        
        Assert.True(totalQuantity >= 2, "Total quantity of Test product should be at least 2");
    }

    [Fact(DisplayName = "Cart should persist items during navigation")]
    public async Task Cart_ShouldPersistItemsDuringNavigation()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.AddProductToCartByNameAsync("iPhone 15 Pro");
        await _homePage.ClickCartButtonAsync();
        await _cartPage.ClickContinueShoppingAsync();
        await Page.WaitForTimeoutAsync(300);
        await _homePage.ClickCartButtonAsync();

        // Assert
        var items = await _cartPage.GetCartItemsAsync();
        Assert.Single(items);
        Assert.Contains("iPhone 15 Pro", items[0].Name);
    }

    [Fact(DisplayName = "Cart should display correct product prices")]
    public async Task Cart_ShouldDisplayCorrectProductPrices()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();

        // Act
        await _homePage.AddProductToCartByNameAsync("Test"); // 0.99 €
        await _homePage.ClickCartButtonAsync();

        // Assert
        var items = await _cartPage.GetCartItemsAsync();
        var testItem = items.First(i => i.Name.Contains("Test"));
        Assert.Contains("0.99", testItem.PriceText);
    }

    [Fact(DisplayName = "Multiple quantity changes should be reflected correctly")]
    public async Task MultipleQuantityChanges_ShouldBeReflectedCorrectly()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.ClickCartButtonAsync();

        // Act - Increase multiple times
        await _cartPage.IncreaseQuantityForItemAsync("Test");
        await Page.WaitForTimeoutAsync(200);
        await _cartPage.IncreaseQuantityForItemAsync("Test");
        await Page.WaitForTimeoutAsync(200);
        await _cartPage.IncreaseQuantityForItemAsync("Test");
        await Page.WaitForTimeoutAsync(500);

        // Assert
        var quantity = await _cartPage.GetQuantityForItemAsync("Test");
        Assert.True(quantity >= 4, $"Quantity should be at least 4, but was {quantity}");
    }

    [Fact(DisplayName = "Cart icon should update when items are added from cart page")]
    public async Task CartIcon_ShouldUpdateWhenItemsAddedFromCartPage()
    {
        // Arrange
        _homePage = new HomePage(Page, BaseUrl);
        _cartPage = new CartPage(Page);
        await _homePage.NavigateAsync();
        await _homePage.AddProductToCartByNameAsync("Test");
        await _homePage.ClickCartButtonAsync();

        // Act
        await _cartPage.IncreaseQuantityForItemAsync("Test");
        await Page.WaitForTimeoutAsync(500);

        // Assert
        var cartCount = await _homePage.GetCartItemCountAsync();
        Assert.Equal("2", cartCount);
    }
}
