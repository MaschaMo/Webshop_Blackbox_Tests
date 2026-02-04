using System.Threading.Tasks;
using Microsoft.Playwright;
using WebShopTests.BlackBox.GPT5PromptC.Utils.Data;

namespace WebShopTests.BlackBox.GPT5PromptC.Pages
{
    public class CheckoutPage : BasePage
    {
        public CheckoutPage(IPage page) : base(page) { }

        public ILocator NameInput => Page.Locator("input[name*='name' i]");
        public ILocator EmailInput => Page.Locator("input[type='email'], input[name*='email' i]");
        public ILocator PhoneInput => Page.Locator("input[type='tel'], input[name*='phone' i], input[name*='tel' i]");
        public ILocator AddressInput => Page.Locator("input[name*='address' i], textarea[name*='address' i]");
        public ILocator ZipInput => Page.Locator("input[name*='zip' i], input[name*='postal' i]");
        public ILocator CityInput => Page.Locator("input[name*='city' i]");
        public ILocator CardInput => Page.Locator("input[name*='card' i], input[name*='cc' i]");
        public ILocator PayButton => Page.Locator("button:has-text('Pay'), button:has-text('Place Order'), button:has-text('Order')");
        public ILocator ErrorMessages => Page.Locator(".error, [role='alert'], .validation-error");

        public async Task FillValidAsync()
        {
            if (await NameInput.CountAsync() > 0) await NameInput.FillAsync(Faker.FullName());
            if (await EmailInput.CountAsync() > 0) await EmailInput.FillAsync(Faker.Email());
            if (await PhoneInput.CountAsync() > 0) await PhoneInput.FillAsync(Faker.Phone());
            if (await AddressInput.CountAsync() > 0) await AddressInput.FillAsync(Faker.Address());
            if (await ZipInput.CountAsync() > 0) await ZipInput.FillAsync(Faker.Zip());
            if (await CityInput.CountAsync() > 0) await CityInput.FillAsync(Faker.City());
            if (await CardInput.CountAsync() > 0) await CardInput.FillAsync(Faker.CreditCard());
        }

        public async Task FillInvalidAsync()
        {
            if (await NameInput.CountAsync() > 0) await NameInput.FillAsync(" ");
            if (await EmailInput.CountAsync() > 0) await EmailInput.FillAsync("not-an-email");
            if (await PhoneInput.CountAsync() > 0) await PhoneInput.FillAsync("abc");
            if (await AddressInput.CountAsync() > 0) await AddressInput.FillAsync("?");
            if (await ZipInput.CountAsync() > 0) await ZipInput.FillAsync("zzzzz");
            if (await CityInput.CountAsync() > 0) await CityInput.FillAsync(" ");
            if (await CardInput.CountAsync() > 0) await CardInput.FillAsync("1234");
        }

        public async Task SubmitAsync()
        {
            if (await PayButton.CountAsync() > 0)
                await PayButton.First.ClickAsync();
        }
    }
}
