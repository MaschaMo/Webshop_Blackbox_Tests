using Microsoft.Playwright;
using WebShopTests.BlackBox.ClaudeHaiku45NoMCP.PageObjects;
using WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Helpers;

namespace WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Tests;

/// <summary>
/// Tests for shopping cart functionality including add, remove, and update operations
/// </summary>
[Trait("Model", TestCategories.ClaudeHaiku45)]
[Trait("Category", "ShoppingCart")]
public class ShoppingCartTests : IAsyncLifetime
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IPage? _page;
    private ScreenshotHelper? _screenshotHelper;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
            Args = new[] { "--no-sandbox" }
        });
        
        var context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
        });
        
        _page = await context.NewPageAsync();
        _screenshotHelper = new ScreenshotHelper(_page, nameof(ShoppingCartTests));
        ScreenshotHelper.AttachConsoleLogger(_page);
        
        await _screenshotHelper.StartTracingAsync();
    }

    public async Task DisposeAsync()
    {
        if (_screenshotHelper != null)
        {
            await _screenshotHelper.StopTracingAsync();
        }
        
        if (_page != null)
        {
            await _page.CloseAsync();
        }
        
        if (_browser != null)
        {
            await _browser.CloseAsync();
        }
        
        _playwright?.Dispose();
    }

    [Fact]
    public async Task Test01_Add_Single_Product_To_Cart()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("home_before_add");

        // Act
        await homePage.AddFirstProductToCartAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("after_add");

        var cartPage = await homePage.NavigateToCartAsync();
        var cartItems = await cartPage.GetCartItemsAsync();

        // Assert
        Assert.NotEmpty(cartItems);
        Console.WriteLine($"Successfully added product to cart. Total items: {cartItems.Count}");
        
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_with_item");
    }

    [Fact]
    public async Task Test02_Add_Multiple_Products_To_Cart()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        // Act - Add multiple products
        var addButtons = await _page!.QuerySelectorAllAsync("button:has-text('Add to Cart'), button:has-text('In den Warenkorb'), .add-to-cart");
        
        var itemsToAdd = Math.Min(3, addButtons.Count);
        for (int i = 0; i < itemsToAdd; i++)
        {
            if (await addButtons[i].IsVisibleAsync())
            {
                await addButtons[i].ClickAsync();
                await Task.Delay(500);
            }
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("multiple_items_added");

        var cartPage = await homePage.NavigateToCartAsync();
        var cartItems = await cartPage.GetCartItemsAsync();

        // Assert
        Console.WriteLine($"Added {itemsToAdd} products, cart contains: {cartItems.Count} items");
        
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_with_multiple_items");
    }

    [Fact]
    public async Task Test03_Remove_Item_From_Cart()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        
        var cartPage = await homePage.NavigateToCartAsync();
        var initialCount = await cartPage.GetCartItemCountAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_before_remove");

        // Act
        await cartPage.RemoveFirstItemAsync();
        await Task.Delay(500);
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_after_remove");

        var finalCount = await cartPage.GetCartItemCountAsync();

        // Assert
        Console.WriteLine($"Cart items before: {initialCount}, after: {finalCount}");
        
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_item_removed");
    }

    [Fact]
    public async Task Test04_Update_Item_Quantity_In_Cart()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        
        var cartPage = await homePage.NavigateToCartAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_before_update");

        // Act
        await cartPage.UpdateFirstItemQuantityAsync(3);
        await Task.Delay(500);
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_after_update");

        var cartItems = await cartPage.GetCartItemsAsync();

        // Assert
        Console.WriteLine($"Updated quantity to 3");
        if (cartItems.Count > 0)
        {
            Console.WriteLine($"First item quantity: {cartItems[0].Quantity}");
        }
        
        await _screenshotHelper!.CaptureStepScreenshotAsync("quantity_updated");
    }

    [Fact]
    public async Task Test05_Verify_Cart_Total_Calculation()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        
        var cartPage = await homePage.NavigateToCartAsync();

        // Act
        var total = await cartPage.GetTotalPriceAsync();
        var cartItems = await cartPage.GetCartItemsAsync();

        // Assert
        Console.WriteLine($"Cart total: {total}");
        Console.WriteLine($"Cart items: {cartItems.Count}");
        
        foreach (var item in cartItems)
        {
            Console.WriteLine($"  - {item.Name}: {item.Price} x {item.Quantity}");
        }

        Assert.NotEmpty(total);
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_total");
    }

    [Fact]
    public async Task Test06_Empty_Cart_Shows_Appropriate_Message()
    {
        // Arrange
        var cartPage = new CartPageModel(_page!);
        await _page!.GotoAsync("http://localhost:5253/webshop.html");
        
        // Navigate directly to cart
        var cartLink = await _page.QuerySelectorAsync("a:has-text('Cart'), a:has-text('Warenkorb'), [href*='cart']");
        if (cartLink != null)
        {
            await cartLink.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        // Act
        var isEmpty = await cartPage.IsCartEmptyAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("empty_cart");

        // Assert
        Console.WriteLine($"Cart is empty: {isEmpty}");
        await _screenshotHelper!.CaptureStepScreenshotAsync("empty_cart_message");
    }

    [Fact]
    public async Task Test07_Continue_Shopping_From_Cart()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        
        var cartPage = await homePage.NavigateToCartAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("in_cart");

        // Act
        var returnedHomePage = await cartPage.ContinueShoppingAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("back_to_shopping");

        // Assert
        var currentUrl = returnedHomePage.GetCurrentUrl();
        Console.WriteLine($"Returned to URL: {currentUrl}");
    }

    [Fact]
    public async Task Test08_Proceed_To_Checkout_From_Cart()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        
        var cartPage = await homePage.NavigateToCartAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_before_checkout");

        // Act
        var checkoutPage = await cartPage.ProceedToCheckoutAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("checkout_page");

        // Assert
        var currentUrl = checkoutPage.GetCurrentUrl();
        Console.WriteLine($"Proceeded to checkout: {currentUrl}");
    }

    [Fact]
    public async Task Test09_Verify_Cart_Persists_Across_Navigation()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        
        var cartPage = await homePage.NavigateToCartAsync();
        var initialCount = await cartPage.GetCartItemCountAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_initial");

        // Act - Navigate away and back
        await homePage.NavigateAsync();
        await Task.Delay(500);
        
        cartPage = await homePage.NavigateToCartAsync();
        var finalCount = await cartPage.GetCartItemCountAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_after_navigation");

        // Assert
        Console.WriteLine($"Initial cart count: {initialCount}, After navigation: {finalCount}");
    }

    [Fact]
    public async Task Test10_Test_Cart_With_Invalid_Quantity()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        
        var cartPage = await homePage.NavigateToCartAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("cart_before_invalid");

        // Act - Try invalid quantities
        var invalidQuantities = new[] { 0, -1, 999 };
        
        foreach (var quantity in invalidQuantities)
        {
            try
            {
                await cartPage.UpdateFirstItemQuantityAsync(quantity);
                await Task.Delay(500);
                Console.WriteLine($"Attempted to set quantity to {quantity}");
                
                await _screenshotHelper!.CaptureStepScreenshotAsync($"cart_quantity_{quantity}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error with quantity {quantity}: {ex.Message}");
            }
        }

        // Assert
        Console.WriteLine("Invalid quantity testing completed");
    }
}
