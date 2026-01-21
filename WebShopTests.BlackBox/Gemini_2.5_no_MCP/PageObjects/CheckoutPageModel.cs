using Microsoft.Playwright;
using System.Threading.Tasks;

namespace WebShopTests.BlackBox.Gemini_2._5_no_MCP.PageObjects
{
    /// <summary>
    /// Page Object Model for the Checkout Page.
    /// Encapsulates locators and actions for the checkout process.
    /// </summary>
    public class CheckoutPageModel : BasePage
    {
        public CheckoutPageModel(IPage page, string baseUrl) : base(page, baseUrl) { }

        // Form Fields
        public ILocator FullNameInput => _page.Locator("#fullName");
        public ILocator EmailInput => _page.Locator("#email");
        public ILocator AddressInput => _page.Locator("#address");
        public ILocator CityInput => _page.Locator("#city");
        public ILocator ZipCodeInput => _page.Locator("#zipCode");
        public ILocator CountryInput => _page.Locator("#country");
        public ILocator CreditCardInput => _page.Locator("#creditCard");
        public ILocator ExpiryDateInput => _page.Locator("#expiryDate");
        public ILocator CvvInput => _page.Locator("#cvv");

        // Actions
        public ILocator SubmitOrderButton => _page.Locator("button[type='submit']");
        public ILocator SuccessMessage => _page.Locator(".alert-success");
        public ILocator ErrorMessage => _page.Locator(".alert-danger");

        public async Task FillShippingForm(string fullName, string email, string address, string city, string zip, string country)
        {
            await FullNameInput.FillAsync(fullName);
            await EmailInput.FillAsync(email);
            await AddressInput.FillAsync(address);
            await CityInput.FillAsync(city);
            await ZipCodeInput.FillAsync(zip);
            await CountryInput.FillAsync(country);
        }

        public async Task FillPaymentForm(string cc, string expiry, string cvv)
        {
            await CreditCardInput.FillAsync(cc);
            await ExpiryDateInput.FillAsync(expiry);
            await CvvInput.FillAsync(cvv);
        }

        public async Task SubmitOrderAsync()
        {
            await SubmitOrderButton.ClickAsync();
        }
    }
}
