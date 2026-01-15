using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeSonnet45NoMCP.PageObjects;

/// <summary>
/// Page Object Model for checkout process
/// </summary>
public class CheckoutPageModel : BasePage
{
    // Form field locators
    private const string FirstNameInputSelector = "input[name*='firstname' i], input[name*='first_name' i], input[id*='firstname' i], #firstName";
    private const string LastNameInputSelector = "input[name*='lastname' i], input[name*='last_name' i], input[id*='lastname' i], #lastName";
    private const string EmailInputSelector = "input[type='email'], input[name*='email' i], #email";
    private const string PhoneInputSelector = "input[type='tel'], input[name*='phone' i], input[name*='telephone' i], #phone";
    private const string AddressInputSelector = "input[name*='address' i], input[name*='street' i], #address, #street";
    private const string CityInputSelector = "input[name*='city' i], #city";
    private const string StateInputSelector = "input[name*='state' i], select[name*='state' i], #state";
    private const string ZipInputSelector = "input[name*='zip' i], input[name*='postal' i], #zip, #postalCode";
    private const string CountryInputSelector = "input[name*='country' i], select[name*='country' i], #country";
    
    // Payment locators
    private const string CardNumberInputSelector = "input[name*='card' i], input[placeholder*='card' i], #cardNumber";
    private const string CardNameInputSelector = "input[name*='cardholder' i], input[name*='name on card' i], #cardName";
    private const string ExpiryInputSelector = "input[name*='expiry' i], input[name*='exp' i], #expiry";
    private const string CVVInputSelector = "input[name*='cvv' i], input[name*='cvc' i], #cvv";
    
    // Button locators
    private const string PlaceOrderButtonSelector = "button[type='submit'], button:has-text('Place Order'), button:has-text('Complete'), .place-order";
    private const string BackToCartSelector = "a:has-text('Back'), button:has-text('Back'), .back-to-cart";
    
    // Validation message locators
    private const string ErrorMessageSelector = ".error, .error-message, .invalid-feedback, .field-error, [role='alert']";
    private const string SuccessMessageSelector = ".success, .success-message, .alert-success";
    
    // Order summary locators
    private const string OrderSummarySelector = ".order-summary, .checkout-summary, #orderSummary";
    private const string OrderTotalSelector = ".order-total, .grand-total, #orderTotal";

    public CheckoutPageModel(IPage page, string? baseUrl = null) 
        : base(page, baseUrl ?? "http://localhost:5253/checkout.html")
    {
    }

    /// <summary>
    /// Fill shipping information
    /// </summary>
    public async Task FillShippingInfoAsync(
        string firstName,
        string lastName,
        string email,
        string phone,
        string address,
        string city,
        string state,
        string zip,
        string country = "United States")
    {
        if (await IsElementVisibleAsync(FirstNameInputSelector))
            await FillInputAsync(FirstNameInputSelector, firstName);
            
        if (await IsElementVisibleAsync(LastNameInputSelector))
            await FillInputAsync(LastNameInputSelector, lastName);
            
        if (await IsElementVisibleAsync(EmailInputSelector))
            await FillInputAsync(EmailInputSelector, email);
            
        if (await IsElementVisibleAsync(PhoneInputSelector))
            await FillInputAsync(PhoneInputSelector, phone);
            
        if (await IsElementVisibleAsync(AddressInputSelector))
            await FillInputAsync(AddressInputSelector, address);
            
        if (await IsElementVisibleAsync(CityInputSelector))
            await FillInputAsync(CityInputSelector, city);
            
        if (await IsElementVisibleAsync(StateInputSelector))
        {
            // Check if it's a select or input
            var element = await Page.QuerySelectorAsync(StateInputSelector);
            var tagName = await element!.EvaluateAsync<string>("el => el.tagName");
            
            if (tagName.ToLower() == "select")
                await SelectOptionAsync(StateInputSelector, state);
            else
                await FillInputAsync(StateInputSelector, state);
        }
            
        if (await IsElementVisibleAsync(ZipInputSelector))
            await FillInputAsync(ZipInputSelector, zip);
            
        if (await IsElementVisibleAsync(CountryInputSelector))
        {
            var element = await Page.QuerySelectorAsync(CountryInputSelector);
            var tagName = await element!.EvaluateAsync<string>("el => el.tagName");
            
            if (tagName.ToLower() == "select")
                await SelectOptionAsync(CountryInputSelector, country);
            else
                await FillInputAsync(CountryInputSelector, country);
        }
    }

    /// <summary>
    /// Fill payment information
    /// </summary>
    public async Task FillPaymentInfoAsync(
        string cardNumber,
        string cardName,
        string expiry,
        string cvv)
    {
        if (await IsElementVisibleAsync(CardNumberInputSelector))
            await FillInputAsync(CardNumberInputSelector, cardNumber);
            
        if (await IsElementVisibleAsync(CardNameInputSelector))
            await FillInputAsync(CardNameInputSelector, cardName);
            
        if (await IsElementVisibleAsync(ExpiryInputSelector))
            await FillInputAsync(ExpiryInputSelector, expiry);
            
        if (await IsElementVisibleAsync(CVVInputSelector))
            await FillInputAsync(CVVInputSelector, cvv);
    }

    /// <summary>
    /// Submit the checkout form
    /// </summary>
    public async Task PlaceOrderAsync()
    {
        await ClickElementAsync(PlaceOrderButtonSelector);
        await Task.Delay(2000); // Wait for processing
    }

    /// <summary>
    /// Submit form and wait for response
    /// </summary>
    public async Task SubmitFormAsync()
    {
        await ClickElementAsync(PlaceOrderButtonSelector);
        await WaitForNavigationAsync();
    }

    /// <summary>
    /// Get validation error messages
    /// </summary>
    public async Task<List<string>> GetErrorMessagesAsync()
    {
        var messages = new List<string>();
        var errorElements = await GetAllElementsAsync(ErrorMessageSelector);
        
        foreach (var element in errorElements)
        {
            if (await element.IsVisibleAsync())
            {
                var text = await element.TextContentAsync();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    messages.Add(text.Trim());
                }
            }
        }
        
        return messages;
    }

    /// <summary>
    /// Check if success message is displayed
    /// </summary>
    public async Task<bool> IsSuccessMessageVisibleAsync()
    {
        return await IsElementVisibleAsync(SuccessMessageSelector);
    }

    /// <summary>
    /// Get success message text
    /// </summary>
    public async Task<string> GetSuccessMessageAsync()
    {
        if (await IsElementVisibleAsync(SuccessMessageSelector))
        {
            var message = await GetTextContentAsync(SuccessMessageSelector);
            return message ?? "";
        }
        return "";
    }

    /// <summary>
    /// Get order total from summary
    /// </summary>
    public async Task<string> GetOrderTotalAsync()
    {
        if (await IsElementVisibleAsync(OrderTotalSelector))
        {
            var total = await GetTextContentAsync(OrderTotalSelector);
            return total ?? "0";
        }
        return "0";
    }

    /// <summary>
    /// Check if order summary is visible
    /// </summary>
    public async Task<bool> IsOrderSummaryVisibleAsync()
    {
        return await IsElementVisibleAsync(OrderSummarySelector);
    }

    /// <summary>
    /// Navigate back to cart
    /// </summary>
    public async Task BackToCartAsync()
    {
        if (await IsElementVisibleAsync(BackToCartSelector))
        {
            await ClickElementAsync(BackToCartSelector);
            await WaitForNavigationAsync();
        }
    }

    /// <summary>
    /// Test required field validation by submitting empty form
    /// </summary>
    public async Task<bool> TestRequiredFieldsAsync()
    {
        // Try to submit without filling any fields
        await ClickElementAsync(PlaceOrderButtonSelector);
        await Task.Delay(1000);
        
        // Check if error messages appear
        var errors = await GetErrorMessagesAsync();
        return errors.Count > 0;
    }

    /// <summary>
    /// Test email validation
    /// </summary>
    public async Task<bool> TestEmailValidationAsync(string invalidEmail)
    {
        if (await IsElementVisibleAsync(EmailInputSelector))
        {
            await FillInputAsync(EmailInputSelector, invalidEmail);
            await ClickElementAsync(PlaceOrderButtonSelector);
            await Task.Delay(1000);
            
            var errors = await GetErrorMessagesAsync();
            return errors.Any(e => e.Contains("email", StringComparison.OrdinalIgnoreCase));
        }
        return false;
    }

    /// <summary>
    /// Check form field accessibility
    /// </summary>
    public async Task<bool> AllFieldsHaveLabelsAsync()
    {
        var inputs = await GetAllElementsAsync("input, select, textarea");
        
        foreach (var input in inputs)
        {
            var id = await input.GetAttributeAsync("id");
            var ariaLabel = await input.GetAttributeAsync("aria-label");
            var ariaLabelledBy = await input.GetAttributeAsync("aria-labelledby");
            
            // Check if there's a label for this input
            bool hasLabel = false;
            
            if (!string.IsNullOrEmpty(id))
            {
                var label = await Page.QuerySelectorAsync($"label[for='{id}']");
                hasLabel = label != null;
            }
            
            // Must have either a label, aria-label, or aria-labelledby
            if (!hasLabel && string.IsNullOrEmpty(ariaLabel) && string.IsNullOrEmpty(ariaLabelledBy))
            {
                return false;
            }
        }
        
        return true;
    }

    /// <summary>
    /// Fill complete checkout form with valid data
    /// </summary>
    public async Task FillCompleteFormAsync(
        string firstName,
        string lastName,
        string email,
        string phone,
        string address,
        string city,
        string state,
        string zip,
        string cardNumber,
        string cardName,
        string expiry,
        string cvv)
    {
        await FillShippingInfoAsync(firstName, lastName, email, phone, address, city, state, zip);
        await FillPaymentInfoAsync(cardNumber, cardName, expiry, cvv);
    }
}
