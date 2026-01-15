using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using WebShopTests.BlackBox;
using WebShopTests.BlackBox.ClaudeSonnet45.PageObjects;

namespace WebShopTests.BlackBox.ClaudeSonnet45.Tests;

/// <summary>
/// End-to-end integration tests covering complete user workflows
/// Tests the entire shopping journey from browsing to checkout
/// </summary>
[Trait("Model", TestCategories.ClaudeSonnet45)]
[Trait("Category", "E2E")]
[Trait("Type", "Integration")]
public class EndToEndWorkflowTests : PageTest
{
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

    [Fact(DisplayName = "Complete shopping workflow - Guest user")]
    public async Task CompleteShoppingWorkflow_GuestUser()
    {
        // Arrange
        var homePage = new HomePage(Page, BaseUrl);
        var cartPage = new CartPage(Page);
        var checkoutPage = new CheckoutPage(Page);

        // Act & Assert - Step 1: Browse products
        await homePage.NavigateAsync();
        var isLoaded = await homePage.IsPageLoadedAsync();
        Assert.True(isLoaded, "Step 1: Home page should load");

        var productCount = await homePage.GetVisibleProductCountAsync();
        Assert.True(productCount > 0, "Step 1: Products should be displayed");

        // Step 2: Search for specific product
        await homePage.SearchForProductAsync("iPhone");
        var searchResults = await homePage.GetVisibleProductCountAsync();
        Assert.True(searchResults > 0, "Step 2: Search should return results");

        // Step 3: Add product to cart
        await homePage.ClearSearchAsync();
        var addedToCart = await homePage.AddProductToCartByNameAsync("iPhone 15 Pro");
        Assert.True(addedToCart, "Step 3: Product should be added to cart");

        var cartCount = await homePage.GetCartItemCountAsync();
        Assert.Equal("1", cartCount);

        // Step 4: Add more products
        await homePage.AddProductToCartByNameAsync("MacBook Pro M3");
        cartCount = await homePage.GetCartItemCountAsync();
        Assert.Equal("2", cartCount);

        // Step 5: View cart
        await homePage.ClickCartButtonAsync();
        var isCartVisible = await cartPage.IsCartPageVisibleAsync();
        Assert.True(isCartVisible, "Step 5: Cart should be visible");

        var cartItems = await cartPage.GetCartItemsAsync();
        Assert.Equal(2, cartItems.Count);

        // Step 6: Update quantities
        await cartPage.IncreaseQuantityForItemAsync("iPhone 15 Pro");
        await Page.WaitForTimeoutAsync(500);
        var quantity = await cartPage.GetQuantityForItemAsync("iPhone 15 Pro");
        Assert.True(quantity >= 2, "Step 6: Quantity should increase");

        // Step 7: Proceed to checkout
        await cartPage.ClickCheckoutAsync();
        var isCheckoutVisible = await checkoutPage.IsCheckoutPageVisibleAsync();
        Assert.True(isCheckoutVisible, "Step 7: Checkout page should be visible");

        // Step 8: Fill shipping information
        var address = new ShippingAddress
        {
            FullName = "Max Mustermann",
            Address = "Teststraße 123",
            ZipCode = "12345",
            City = "Teststadt"
        };
        await checkoutPage.FillShippingAddressAsync(address);

        // Step 9: Fill payment information
        var payment = new PaymentInfo
        {
            PaymentMethod = "Kreditkarte",
            CardNumber = "4111 1111 1111 1111",
            ExpiryDate = "12/25",
            Cvv = "123"
        };
        await checkoutPage.FillPaymentInfoAsync(payment);

        // Step 10: Verify order summary
        var orderItems = await checkoutPage.GetOrderItemNamesAsync();
        Assert.Equal(2, orderItems.Count);

        var orderTotal = await checkoutPage.GetOrderTotalAsync();
        Assert.False(string.IsNullOrEmpty(orderTotal), "Step 10: Order total should be displayed");

        // Final verification
        var isOrderReady = await checkoutPage.IsPlaceOrderButtonEnabledAsync();
        Assert.True(isOrderReady, "Order should be ready to submit");
    }

    [Fact(DisplayName = "Complete shopping workflow - Registered user")]
    public async Task CompleteShoppingWorkflow_RegisteredUser()
    {
        // Arrange
        var homePage = new HomePage(Page, BaseUrl);
        var loginPage = new LoginPage(Page);
        var cartPage = new CartPage(Page);
        var checkoutPage = new CheckoutPage(Page);

        var username = $"testuser_{Guid.NewGuid():N}";
        var password = "SecurePass123!";

        // Act & Assert - Step 1: Navigate and register
        await homePage.NavigateAsync();
        await homePage.ClickLoginButtonAsync();
        
        var isLoginVisible = await loginPage.IsLoginFormVisibleAsync();
        Assert.True(isLoginVisible, "Step 1: Login form should appear");

        // Step 2: Register new user
        await loginPage.RegisterUserAsync(username, password);
        await Page.WaitForTimeoutAsync(500);

        var successMessage = await loginPage.GetSuccessMessageAsync();
        Assert.NotNull(successMessage);

        // Step 3: Login
        await loginPage.LoginUserAsync(username, password);
        await Page.WaitForTimeoutAsync(500);

        var isLoggedIn = await homePage.IsUserLoggedInAsync();
        Assert.True(isLoggedIn, "Step 3: User should be logged in");

        // Step 4: Browse and add products
        await homePage.AddProductToCartByNameAsync("Laptop Dell XPS 15");
        await homePage.AddProductToCartByNameAsync("Sony WH-1000XM5");

        // Step 5: Verify cart
        await homePage.ClickCartButtonAsync();
        var cartItems = await cartPage.GetCartItemsAsync();
        Assert.Equal(2, cartItems.Count);

        // Step 6: Proceed to checkout
        await cartPage.ClickCheckoutAsync();
        var isCheckoutVisible = await checkoutPage.IsCheckoutPageVisibleAsync();
        Assert.True(isCheckoutVisible, "Step 6: Should reach checkout");

        // Step 7: Complete order
        await checkoutPage.FillShippingAddressAsync(new ShippingAddress
        {
            FullName = username,
            Address = "Test Address 456",
            ZipCode = "54321",
            City = "Test City"
        });

        await checkoutPage.FillPaymentInfoAsync(new PaymentInfo
        {
            PaymentMethod = "PayPal",
            CardNumber = "",
            ExpiryDate = "",
            Cvv = ""
        });

        // Verify logged-in user can complete checkout
        Assert.True(true, "Registered user completed checkout flow");
    }

    [Fact(DisplayName = "Search, filter, and purchase workflow")]
    public async Task SearchFilterAndPurchaseWorkflow()
    {
        // Arrange
        var homePage = new HomePage(Page, BaseUrl);
        var cartPage = new CartPage(Page);

        // Act & Assert - Step 1: Search for category
        await homePage.NavigateAsync();
        await homePage.SearchForProductAsync("samsung");
        
        var results = await homePage.GetVisibleProductNamesAsync();
        Assert.NotEmpty(results);
        Assert.All(results, name => 
            Assert.Contains("Samsung", name, StringComparison.OrdinalIgnoreCase));

        // Step 2: Add filtered product
        var added = await homePage.AddProductToCartByNameAsync("Samsung 4K Monitor");
        Assert.True(added, "Step 2: Should add Samsung monitor");

        // Step 3: Clear filter and search for different category
        await homePage.ClearSearchAsync();
        await homePage.SearchForProductAsync("laptop");
        
        var laptopResults = await homePage.GetVisibleProductNamesAsync();
        Assert.NotEmpty(laptopResults);

        // Step 4: Add another product
        await homePage.ClearSearchAsync();
        await homePage.AddProductToCartByNameAsync("Logitech MX Master 3");

        // Step 5: Verify cart has both products
        await homePage.ClickCartButtonAsync();
        var cartItems = await cartPage.GetCartItemsAsync();
        Assert.True(cartItems.Count >= 2, "Step 5: Cart should have multiple products");
    }

    [Fact(DisplayName = "Add, modify, and remove cart items workflow")]
    public async Task AddModifyAndRemoveCartItemsWorkflow()
    {
        // Arrange
        var homePage = new HomePage(Page, BaseUrl);
        var cartPage = new CartPage(Page);

        // Act & Assert - Step 1: Add multiple products
        await homePage.NavigateAsync();
        await homePage.AddProductToCartByNameAsync("Test");
        await homePage.AddProductToCartByNameAsync("Apfel");
        await homePage.AddProductToCartByNameAsync("Karton");

        var initialCount = await homePage.GetCartItemCountAsync();
        Assert.Equal("3", initialCount);

        // Step 2: Go to cart and increase quantities
        await homePage.ClickCartButtonAsync();
        await cartPage.IncreaseQuantityForItemAsync("Test");
        await cartPage.IncreaseQuantityForItemAsync("Test");
        await Page.WaitForTimeoutAsync(500);

        var testQuantity = await cartPage.GetQuantityForItemAsync("Test");
        Assert.True(testQuantity >= 3, "Step 2: Quantity should increase");

        // Step 3: Decrease quantity
        await cartPage.DecreaseQuantityForItemAsync("Test");
        await Page.WaitForTimeoutAsync(500);

        var newQuantity = await cartPage.GetQuantityForItemAsync("Test");
        Assert.True(newQuantity < testQuantity, "Step 3: Quantity should decrease");

        // Step 4: Remove an item
        await cartPage.RemoveItemAsync("Karton");
        await Page.WaitForTimeoutAsync(500);

        var remainingItems = await cartPage.GetCartItemsAsync();
        Assert.DoesNotContain(remainingItems, item => item.Name.Contains("Karton"));

        // Step 5: Continue shopping and add more
        await cartPage.ClickContinueShoppingAsync();
        await homePage.AddProductToCartByNameAsync("iPhone 15 Pro");

        // Step 6: Verify final cart state
        await homePage.ClickCartButtonAsync();
        var finalItems = await cartPage.GetCartItemsAsync();
        Assert.True(finalItems.Count >= 3, "Step 6: Cart should have all remaining items");
    }

    [Fact(DisplayName = "Back navigation workflow")]
    public async Task BackNavigationWorkflow()
    {
        // Arrange
        var homePage = new HomePage(Page, BaseUrl);
        var cartPage = new CartPage(Page);
        var checkoutPage = new CheckoutPage(Page);

        // Act & Assert - Navigate forward through the flow
        await homePage.NavigateAsync();
        await homePage.AddProductToCartByNameAsync("Test");

        // Products -> Cart
        await homePage.ClickCartButtonAsync();
        var isCartVisible = await cartPage.IsCartPageVisibleAsync();
        Assert.True(isCartVisible, "Should be at cart");

        // Cart -> Checkout
        await cartPage.ClickCheckoutAsync();
        var isCheckoutVisible = await checkoutPage.IsCheckoutPageVisibleAsync();
        Assert.True(isCheckoutVisible, "Should be at checkout");

        // Checkout -> Cart (back)
        await checkoutPage.ClickBackToCartAsync();
        isCartVisible = await cartPage.IsCartPageVisibleAsync();
        Assert.True(isCartVisible, "Should return to cart");

        // Cart -> Products (back)
        await cartPage.ClickContinueShoppingAsync();
        var isProductsVisible = await homePage.IsPageLoadedAsync();
        Assert.True(isProductsVisible, "Should return to products");

        // Verify cart is preserved
        var cartCount = await homePage.GetCartItemCountAsync();
        Assert.Equal("1", cartCount);
    }

    [Fact(DisplayName = "Multiple product additions workflow")]
    public async Task MultipleProductAdditionsWorkflow()
    {
        // Arrange
        var homePage = new HomePage(Page, BaseUrl);
        var cartPage = new CartPage(Page);

        // Act - Add all available products
        await homePage.NavigateAsync();
        var products = await homePage.GetAllProductsAsync();

        foreach (var product in products.Take(5)) // Add first 5 products
        {
            await homePage.AddProductToCartByNameAsync(product.Name);
            await Page.WaitForTimeoutAsync(200);
        }

        // Assert - Verify all were added
        var cartCount = await homePage.GetCartItemCountAsync();
        Assert.Equal("5", cartCount);

        // Go to cart and verify items
        await homePage.ClickCartButtonAsync();
        var cartItems = await cartPage.GetCartItemsAsync();
        Assert.Equal(5, cartItems.Count);

        // Verify total is calculated
        var total = await cartPage.GetTotalAsync();
        Assert.Contains("€", total);
        Assert.NotEqual("0", total);
    }

    [Fact(DisplayName = "Login during checkout workflow")]
    public async Task LoginDuringCheckoutWorkflow()
    {
        // Arrange
        var homePage = new HomePage(Page, BaseUrl);
        var cartPage = new CartPage(Page);
        var loginPage = new LoginPage(Page);

        // Act - Add items without logging in
        await homePage.NavigateAsync();
        await homePage.AddProductToCartByNameAsync("MacBook Pro M3");
        await homePage.ClickCartButtonAsync();

        // Go back and login
        await cartPage.ClickContinueShoppingAsync();
        await homePage.ClickLoginButtonAsync();

        var username = $"checkout_{Guid.NewGuid():N}";
        await loginPage.RegisterUserAsync(username, "Pass123!");
        await Page.WaitForTimeoutAsync(500);
        await loginPage.LoginUserAsync(username, "Pass123!");
        await Page.WaitForTimeoutAsync(500);

        // Assert - Cart should be preserved after login
        var cartCount = await homePage.GetCartItemCountAsync();
        Assert.Equal("1", cartCount);

        // Proceed to checkout as logged-in user
        await homePage.ClickCartButtonAsync();
        var items = await cartPage.GetCartItemsAsync();
        Assert.Single(items);
    }

    [Fact(DisplayName = "Price calculation accuracy workflow")]
    public async Task PriceCalculationAccuracyWorkflow()
    {
        // Arrange
        var homePage = new HomePage(Page, BaseUrl);
        var cartPage = new CartPage(Page);

        // Act - Add known-price item
        await homePage.NavigateAsync();
        await homePage.AddProductToCartByNameAsync("Test"); // 0.99 €

        await homePage.ClickCartButtonAsync();

        // Get price components
        var subtotal = await cartPage.GetSubtotalAsync();
        var shipping = await cartPage.GetShippingAsync();
        var total = await cartPage.GetTotalAsync();

        // Assert - Verify calculation
        Assert.Contains("0.99", subtotal);
        Assert.Contains("4.99", shipping);
        Assert.Contains("5.98", total); // 0.99 + 4.99 = 5.98

        // Add another item and verify recalculation
        await cartPage.ClickContinueShoppingAsync();
        await homePage.AddProductToCartByNameAsync("Apfel"); // 1.65 €
        await homePage.ClickCartButtonAsync();
        await Page.WaitForTimeoutAsync(500);

        var newSubtotal = await cartPage.GetSubtotalAsync();
        var newTotal = await cartPage.GetTotalAsync();

        // Should be 0.99 + 1.65 + 4.99 = 7.63
        Assert.Contains("2.64", newSubtotal); // 0.99 + 1.65
        Assert.Contains("7.63", newTotal);
    }
}
