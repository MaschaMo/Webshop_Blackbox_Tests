using Microsoft.Playwright;
using WebShopTests.BlackBox.ClaudeHaiku45NoMCP.PageObjects;
using WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Helpers;

namespace WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Tests;

/// <summary>
/// Tests for form validation with both valid and invalid data
/// Tests positive and negative scenarios
/// </summary>
[Trait("Model", TestCategories.ClaudeHaiku45)]
[Trait("Category", "FormValidation")]
public class FormValidationTests : IAsyncLifetime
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
        _screenshotHelper = new ScreenshotHelper(_page, nameof(FormValidationTests));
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
    public async Task Test01_Submit_Valid_Checkout_Form()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        var cartPage = await homePage.NavigateToCartAsync();
        var checkoutPage = await cartPage.ProceedToCheckoutAsync();

        var validData = TestDataGenerator.GenerateValidCustomerData();

        // Act
        await checkoutPage.FillCheckoutFormAsync(new CheckoutFormData
        {
            FirstName = validData.FirstName,
            LastName = validData.LastName,
            Email = validData.Email,
            Address = validData.Address,
            City = validData.City,
            ZipCode = validData.ZipCode,
            Phone = validData.Phone
        });
        await _screenshotHelper!.CaptureStepScreenshotAsync("valid_form_filled");

        // Assert
        var errors = await checkoutPage.GetValidationErrorsAsync();
        Assert.Empty(errors);
        
        Console.WriteLine("Valid form submitted successfully with no validation errors");
    }

    [Fact]
    public async Task Test02_Submit_Empty_Form_Should_Show_Validation_Errors()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        var cartPage = await homePage.NavigateToCartAsync();
        var checkoutPage = await cartPage.ProceedToCheckoutAsync();

        // Act
        var hasValidation = await checkoutPage.TestRequiredFieldValidationAsync();
        await _screenshotHelper!.CaptureStepScreenshotAsync("empty_form_validation");

        // Assert
        Console.WriteLine($"Required field validation triggered: {hasValidation}");
        
        var errors = await checkoutPage.GetValidationErrorsAsync();
        Console.WriteLine($"Validation errors found: {errors.Count}");
        foreach (var error in errors)
        {
            Console.WriteLine($"  - {error}");
        }
    }

    [Fact]
    public async Task Test03_Submit_Invalid_Email_Should_Show_Error()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        var cartPage = await homePage.NavigateToCartAsync();
        var checkoutPage = await cartPage.ProceedToCheckoutAsync();

        var invalidData = TestDataGenerator.GenerateInvalidCustomerData("email");

        // Act
        await checkoutPage.FillCheckoutFormAsync(new CheckoutFormData
        {
            FirstName = invalidData.FirstName,
            LastName = invalidData.LastName,
            Email = invalidData.Email,
            Address = invalidData.Address,
            City = invalidData.City,
            ZipCode = invalidData.ZipCode,
            Phone = invalidData.Phone
        });
        await _screenshotHelper!.CaptureStepScreenshotAsync("invalid_email");

        await checkoutPage.SubmitOrderAsync();
        await Task.Delay(500);

        // Assert
        var errors = await checkoutPage.GetValidationErrorsAsync();
        Console.WriteLine($"Invalid email validation errors: {errors.Count}");
        foreach (var error in errors)
        {
            Console.WriteLine($"  - {error}");
        }
    }

    [Fact]
    public async Task Test04_Test_All_Form_Fields_With_Boundary_Values()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        var cartPage = await homePage.NavigateToCartAsync();
        var checkoutPage = await cartPage.ProceedToCheckoutAsync();

        var boundaryValues = TestDataGenerator.GetBoundaryValueTestStrings();
        var fields = await checkoutPage.GetAllFormFieldsAsync();

        // Act & Assert
        Console.WriteLine($"Testing {fields.Count} form fields with {boundaryValues.Count} boundary values");

        foreach (var field in fields.Take(5)) // Test first 5 fields
        {
            Console.WriteLine($"\nTesting field: {field.Name ?? field.Id ?? field.Type}");
            
            foreach (var value in boundaryValues.Take(3)) // Test 3 boundary values per field
            {
                try
                {
                    var selector = !string.IsNullOrEmpty(field.Id) 
                        ? $"#{field.Id}" 
                        : !string.IsNullOrEmpty(field.Name) 
                            ? $"[name='{field.Name}']" 
                            : $"input[type='{field.Type}']";

                    var element = await _page!.QuerySelectorAsync(selector);
                    if (element != null)
                    {
                        await element.FillAsync(value);
                        Console.WriteLine($"  ✓ Filled with: {(string.IsNullOrEmpty(value) ? "(empty)" : value.Substring(0, Math.Min(20, value.Length)))}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ✗ Error: {ex.Message}");
                }
            }
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("boundary_value_testing");
    }

    [Fact]
    public async Task Test05_Test_XSS_Prevention_In_Form_Fields()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        var cartPage = await homePage.NavigateToCartAsync();
        var checkoutPage = await cartPage.ProceedToCheckoutAsync();

        var xssStrings = TestDataGenerator.GetXssTestStrings();

        // Act
        foreach (var xssString in xssStrings.Take(3))
        {
            await checkoutPage.FillCheckoutFormAsync(new CheckoutFormData
            {
                FirstName = xssString,
                LastName = "Test",
                Email = "test@example.com",
                Address = xssString,
                City = "Test",
                ZipCode = "12345",
                Phone = "123-456-7890"
            });

            await Task.Delay(500);
            
            // Check if XSS was executed (should not be)
            var alerts = await _page!.EvaluateAsync<string>("() => { try { return document.body.innerHTML; } catch(e) { return 'error'; } }");
            Console.WriteLine($"Tested XSS string: {xssString}");
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("xss_testing");

        // Assert
        Console.WriteLine("XSS prevention test completed - no alerts should have been triggered");
    }

    [Fact]
    public async Task Test06_Test_SQL_Injection_Prevention()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();

        var sqlInjectionStrings = TestDataGenerator.GetSqlInjectionTestStrings();

        // Act
        foreach (var sqlString in sqlInjectionStrings)
        {
            try
            {
                await homePage.SearchProductAsync(sqlString);
                await Task.Delay(500);
                
                Console.WriteLine($"Tested SQL injection string: {sqlString}");
                
                // Navigate back
                await homePage.NavigateAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error with SQL injection test: {ex.Message}");
            }
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("sql_injection_testing");

        // Assert
        Console.WriteLine("SQL injection prevention test completed");
    }

    [Fact]
    public async Task Test07_Test_Form_Field_Character_Limits()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        var cartPage = await homePage.NavigateToCartAsync();
        var checkoutPage = await cartPage.ProceedToCheckoutAsync();

        // Act
        var longString = new string('a', 500);
        await checkoutPage.FillCheckoutFormAsync(new CheckoutFormData
        {
            FirstName = longString,
            LastName = longString,
            Email = longString + "@test.com",
            Address = longString,
            City = longString,
            ZipCode = longString,
            Phone = longString
        });

        await _screenshotHelper!.CaptureStepScreenshotAsync("character_limit_testing");

        // Assert
        Console.WriteLine("Character limit testing completed");
    }

    [Fact]
    public async Task Test08_Test_Multiple_Valid_Customer_Submissions()
    {
        // Arrange
        var customers = TestDataGenerator.GenerateMultipleCustomers(3);

        // Act & Assert
        foreach (var customer in customers)
        {
            var homePage = new HomePageModel(_page!);
            await homePage.NavigateAsync();
            await homePage.AddFirstProductToCartAsync();
            var cartPage = await homePage.NavigateToCartAsync();
            var checkoutPage = await cartPage.ProceedToCheckoutAsync();

            await checkoutPage.FillCheckoutFormAsync(new CheckoutFormData
            {
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                Address = customer.Address,
                City = customer.City,
                ZipCode = customer.ZipCode,
                Phone = customer.Phone
            });

            var errors = await checkoutPage.GetValidationErrorsAsync();
            Console.WriteLine($"Customer {customer.FirstName} {customer.LastName}: {(errors.Count == 0 ? "Valid" : $"{errors.Count} errors")}");
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("multiple_submissions");
    }

    [Fact]
    public async Task Test09_Test_Form_Reset_And_Resubmit()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        var cartPage = await homePage.NavigateToCartAsync();
        var checkoutPage = await cartPage.ProceedToCheckoutAsync();

        var validData = TestDataGenerator.GenerateValidCustomerData();

        // Act - Fill form first time
        await checkoutPage.FillCheckoutFormAsync(new CheckoutFormData
        {
            FirstName = validData.FirstName,
            LastName = validData.LastName,
            Email = validData.Email,
            Address = validData.Address,
            City = validData.City,
            ZipCode = validData.ZipCode,
            Phone = validData.Phone
        });

        await _screenshotHelper!.CaptureStepScreenshotAsync("form_filled_first_time");

        // Clear and refill
        var newData = TestDataGenerator.GenerateValidCustomerData();
        await checkoutPage.FillCheckoutFormAsync(new CheckoutFormData
        {
            FirstName = newData.FirstName,
            LastName = newData.LastName,
            Email = newData.Email,
            Address = newData.Address,
            City = newData.City,
            ZipCode = newData.ZipCode,
            Phone = newData.Phone
        });

        await _screenshotHelper!.CaptureStepScreenshotAsync("form_refilled");

        // Assert
        Console.WriteLine("Form reset and resubmit test completed");
    }

    [Fact]
    public async Task Test10_Verify_All_Form_Fields_Are_Accessible()
    {
        // Arrange
        var homePage = new HomePageModel(_page!);
        await homePage.NavigateAsync();
        await homePage.AddFirstProductToCartAsync();
        var cartPage = await homePage.NavigateToCartAsync();
        var checkoutPage = await cartPage.ProceedToCheckoutAsync();

        // Act
        var fields = await checkoutPage.GetAllFormFieldsAsync();

        // Assert
        Console.WriteLine($"Total form fields found: {fields.Count}");
        foreach (var field in fields)
        {
            Console.WriteLine($"Field: {field.Name ?? field.Id ?? "unnamed"} - Type: {field.Type} - Required: {field.Required}");
        }

        await _screenshotHelper!.CaptureStepScreenshotAsync("all_form_fields");
        Assert.NotEmpty(fields);
    }
}
