using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeSonnet45.PageObjects;

/// <summary>
/// Page Object for the Checkout page
/// Handles order completion with shipping and payment information
/// </summary>
public class CheckoutPage
{
    private readonly IPage _page;

    // Locators
    private ILocator CheckoutHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Bestellung abschließen" });
    private ILocator ShippingAddressHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Lieferadresse" });
    private ILocator PaymentInfoHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Zahlungsinformation" });
    
    // Shipping Address Fields
    private ILocator FullNameInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "Vollständiger Name:" });
    private ILocator AddressInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "Adresse:" });
    private ILocator ZipCodeInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "PLZ:" });
    private ILocator CityInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "Stadt:" });
    
    // Payment Fields
    private ILocator PaymentMethodSelect => _page.GetByRole(AriaRole.Combobox, new() { Name = "Zahlungsmethode:" });
    private ILocator CardNumberInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "Kartennummer:" });
    private ILocator ExpiryDateInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "Ablaufdatum:" });
    private ILocator CvvInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "CVV:" });
    
    // Buttons
    private ILocator BackToCartButton => _page.GetByRole(AriaRole.Button, new() { Name = "Zurück zum Warenkorb" });
    private ILocator PlaceOrderButton => _page.GetByRole(AriaRole.Button, new() { Name = "Jetzt kaufen" });
    
    // Order Summary
    private ILocator OrderSummaryHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Bestellübersicht" });
    private ILocator OrderItems => _page.Locator(".order-item");
    private ILocator OrderTotal => _page.Locator(".order-total");

    public CheckoutPage(IPage page)
    {
        _page = page;
    }

    public async Task<bool> IsCheckoutPageVisibleAsync()
    {
        try
        {
            await CheckoutHeading.WaitForAsync(new() { Timeout = 3000 });
            return await CheckoutHeading.IsVisibleAsync();
        }
        catch
        {
            return false;
        }
    }

    // Shipping Address Methods
    public async Task FillShippingAddressAsync(ShippingAddress address)
    {
        await FullNameInput.FillAsync(address.FullName);
        await AddressInput.FillAsync(address.Address);
        await ZipCodeInput.FillAsync(address.ZipCode);
        await CityInput.FillAsync(address.City);
    }

    public async Task FillFullNameAsync(string fullName)
    {
        await FullNameInput.FillAsync(fullName);
    }

    public async Task FillAddressAsync(string address)
    {
        await AddressInput.FillAsync(address);
    }

    public async Task FillZipCodeAsync(string zipCode)
    {
        await ZipCodeInput.FillAsync(zipCode);
    }

    public async Task FillCityAsync(string city)
    {
        await CityInput.FillAsync(city);
    }

    // Payment Methods
    public async Task SelectPaymentMethodAsync(string paymentMethod)
    {
        await PaymentMethodSelect.SelectOptionAsync(paymentMethod);
        await _page.WaitForTimeoutAsync(300);
    }

    public async Task FillPaymentInfoAsync(PaymentInfo payment)
    {
        await SelectPaymentMethodAsync(payment.PaymentMethod);
        
        if (payment.PaymentMethod == "Kreditkarte")
        {
            await CardNumberInput.FillAsync(payment.CardNumber);
            await ExpiryDateInput.FillAsync(payment.ExpiryDate);
            await CvvInput.FillAsync(payment.Cvv);
        }
    }

    public async Task FillCardNumberAsync(string cardNumber)
    {
        await CardNumberInput.FillAsync(cardNumber);
    }

    public async Task FillExpiryDateAsync(string expiryDate)
    {
        await ExpiryDateInput.FillAsync(expiryDate);
    }

    public async Task FillCvvAsync(string cvv)
    {
        await CvvInput.FillAsync(cvv);
    }

    // Order Actions
    public async Task ClickPlaceOrderAsync()
    {
        await PlaceOrderButton.ClickAsync();
        await _page.WaitForTimeoutAsync(1000);
    }

    public async Task ClickBackToCartAsync()
    {
        await BackToCartButton.ClickAsync();
        await _page.WaitForTimeoutAsync(300);
    }

    // Order Summary
    public async Task<string> GetOrderTotalAsync()
    {
        var text = await OrderTotal.TextContentAsync();
        return text?.Trim() ?? "";
    }

    public async Task<List<string>> GetOrderItemNamesAsync()
    {
        var names = new List<string>();
        var items = await OrderItems.AllAsync();
        
        foreach (var item in items)
        {
            var text = await item.TextContentAsync();
            if (!string.IsNullOrEmpty(text))
                names.Add(text.Trim());
        }
        
        return names;
    }

    // Validation
    public async Task<bool> IsPlaceOrderButtonEnabledAsync()
    {
        return await PlaceOrderButton.IsEnabledAsync();
    }

    public async Task<bool> ArePaymentFieldsVisibleAsync()
    {
        try
        {
            return await CardNumberInput.IsVisibleAsync();
        }
        catch
        {
            return false;
        }
    }

    public async Task<string> GetSelectedPaymentMethodAsync()
    {
        return await PaymentMethodSelect.InputValueAsync();
    }

    public async Task<List<string>> GetAvailablePaymentMethodsAsync()
    {
        var options = await PaymentMethodSelect.Locator("option").AllAsync();
        var methods = new List<string>();
        
        foreach (var option in options)
        {
            var text = await option.TextContentAsync();
            if (!string.IsNullOrEmpty(text))
                methods.Add(text.Trim());
        }
        
        return methods;
    }

    // Placeholder checks for accessibility
    public async Task<string> GetFullNamePlaceholderAsync()
    {
        return await FullNameInput.GetAttributeAsync("placeholder") ?? "";
    }

    public async Task<string> GetAddressPlaceholderAsync()
    {
        return await AddressInput.GetAttributeAsync("placeholder") ?? "";
    }

    public async Task<string> GetZipCodePlaceholderAsync()
    {
        return await ZipCodeInput.GetAttributeAsync("placeholder") ?? "";
    }

    public async Task<string> GetCityPlaceholderAsync()
    {
        return await CityInput.GetAttributeAsync("placeholder") ?? "";
    }

    public async Task<string> GetCardNumberPlaceholderAsync()
    {
        return await CardNumberInput.GetAttributeAsync("placeholder") ?? "";
    }
}

public record ShippingAddress
{
    public string FullName { get; init; } = "";
    public string Address { get; init; } = "";
    public string ZipCode { get; init; } = "";
    public string City { get; init; } = "";
}

public record PaymentInfo
{
    public string PaymentMethod { get; init; } = "";
    public string CardNumber { get; init; } = "";
    public string ExpiryDate { get; init; } = "";
    public string Cvv { get; init; } = "";
}
