using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeHaiku45NoMCP.PageObjects;

/// <summary>
/// Page Object Model for the Checkout page
/// </summary>
public class CheckoutPageModel : BasePage
{
    // Form field selectors
    private const string FirstNameSelector = "input[name*='first'], input[name*='vorname'], input[placeholder*='First'], #firstName";
    private const string LastNameSelector = "input[name*='last'], input[name*='nachname'], input[placeholder*='Last'], #lastName";
    private const string EmailSelector = "input[type='email'], input[name*='email'], #email";
    private const string AddressSelector = "input[name*='address'], input[name*='adresse'], textarea[name*='address'], #address";
    private const string CitySelector = "input[name*='city'], input[name*='stadt'], #city";
    private const string ZipSelector = "input[name*='zip'], input[name*='postal'], input[name*='plz'], #zip";
    private const string PhoneSelector = "input[type='tel'], input[name*='phone'], input[name*='telefon'], #phone";
    private const string SubmitButtonSelector = "button[type='submit'], button:has-text('Place Order'), button:has-text('Bestellen')";

    public CheckoutPageModel(IPage page) : base(page)
    {
    }

    /// <summary>
    /// Fill checkout form with customer data
    /// </summary>
    public async Task FillCheckoutFormAsync(CheckoutFormData data)
    {
        await FillFieldIfExists(FirstNameSelector, data.FirstName);
        await FillFieldIfExists(LastNameSelector, data.LastName);
        await FillFieldIfExists(EmailSelector, data.Email);
        await FillFieldIfExists(AddressSelector, data.Address);
        await FillFieldIfExists(CitySelector, data.City);
        await FillFieldIfExists(ZipSelector, data.ZipCode);
        await FillFieldIfExists(PhoneSelector, data.Phone);
    }

    private async Task FillFieldIfExists(string selector, string? value)
    {
        if (string.IsNullOrEmpty(value)) return;

        var element = await Page.QuerySelectorAsync(selector);
        if (element != null && await element.IsVisibleAsync())
        {
            await element.FillAsync(value);
        }
    }

    /// <summary>
    /// Submit checkout form
    /// </summary>
    public async Task SubmitOrderAsync()
    {
        var submitButton = await Page.QuerySelectorAsync(SubmitButtonSelector);
        if (submitButton != null && await submitButton.IsVisibleAsync())
        {
            await submitButton.ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }

    /// <summary>
    /// Get validation errors
    /// </summary>
    public async Task<List<string>> GetValidationErrorsAsync()
    {
        var errors = new List<string>();
        var errorSelectors = new[]
        {
            ".error", ".error-message", ".validation-error", ".invalid-feedback",
            "[role='alert']", ".field-validation-error"
        };

        foreach (var selector in errorSelectors)
        {
            var errorElements = await Page.QuerySelectorAllAsync(selector);
            foreach (var element in errorElements)
            {
                if (await element.IsVisibleAsync())
                {
                    var text = await element.TextContentAsync();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        errors.Add(text.Trim());
                    }
                }
            }
        }

        return errors;
    }

    /// <summary>
    /// Check if order was successful
    /// </summary>
    public async Task<bool> IsOrderSuccessfulAsync()
    {
        var successSelectors = new[]
        {
            ":has-text('Thank you')", ":has-text('Order confirmed')",
            ":has-text('Bestellung erfolgreich')", ".success-message"
        };

        foreach (var selector in successSelectors)
        {
            var element = await Page.QuerySelectorAsync(selector);
            if (element != null && await element.IsVisibleAsync())
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Get all form fields on the page
    /// </summary>
    public async Task<List<FormFieldInfo>> GetAllFormFieldsAsync()
    {
        var fields = new List<FormFieldInfo>();
        var inputs = await Page.QuerySelectorAllAsync("input, textarea, select");

        foreach (var input in inputs)
        {
            if (!await input.IsVisibleAsync()) continue;

            var field = new FormFieldInfo
            {
                Type = await input.GetAttributeAsync("type") ?? "text",
                Name = await input.GetAttributeAsync("name"),
                Id = await input.GetAttributeAsync("id"),
                Placeholder = await input.GetAttributeAsync("placeholder"),
                Required = await input.GetAttributeAsync("required") != null,
                Pattern = await input.GetAttributeAsync("pattern")
            };

            fields.Add(field);
        }

        return fields;
    }

    /// <summary>
    /// Test form validation by submitting empty form
    /// </summary>
    public async Task<bool> TestRequiredFieldValidationAsync()
    {
        var submitButton = await Page.QuerySelectorAsync(SubmitButtonSelector);
        if (submitButton != null)
        {
            await submitButton.ClickAsync();
            await Task.Delay(500);

            var errors = await GetValidationErrorsAsync();
            return errors.Count > 0;
        }

        return false;
    }

    /// <summary>
    /// Check if field has validation
    /// </summary>
    public async Task<bool> HasFieldValidationAsync(string selector)
    {
        var element = await Page.QuerySelectorAsync(selector);
        if (element == null) return false;

        var required = await element.GetAttributeAsync("required");
        var pattern = await element.GetAttributeAsync("pattern");
        var minLength = await element.GetAttributeAsync("minlength");
        var maxLength = await element.GetAttributeAsync("maxlength");

        return required != null || pattern != null || minLength != null || maxLength != null;
    }
}

/// <summary>
/// Checkout form data
/// </summary>
public class CheckoutFormData
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? ZipCode { get; set; }
    public string? Phone { get; set; }
}

/// <summary>
/// Form field information
/// </summary>
public class FormFieldInfo
{
    public string Type { get; set; } = "";
    public string? Name { get; set; }
    public string? Id { get; set; }
    public string? Placeholder { get; set; }
    public bool Required { get; set; }
    public string? Pattern { get; set; }
}
