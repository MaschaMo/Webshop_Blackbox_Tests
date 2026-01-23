using Microsoft.Playwright;
using System.Threading.Tasks;
using Xunit;

namespace WebShopTests.BlackBox
{
    public class FormValidationTests : Gpt5BaseTest
    {
        [Trait("Model", TestCategories.GPT5)]
        [Fact]
        public async Task Login_InvalidEmail_ShowsError()
        {
            await NavigateToHomeAsync();

            var loginBtn = TrySelect(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Login" }),
                p => p.Locator("button:has-text('Login')"),
                p => p.Locator("text=Login")
            );
            await loginBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(300);
            await CaptureScreenshotAsync("login_modal_open");

            var emailField = TrySelect(
                p => p.GetByPlaceholder("E-Mail"),
                p => p.GetByRole(AriaRole.Textbox, new() { Name = "E-Mail" }),
                p => p.Locator("input[type='email']")
            );
            await emailField.FillAsync("not-an-email");

            var passwordField = TrySelect(
                p => p.GetByPlaceholder("Passwort"),
                p => p.GetByRole(AriaRole.Textbox, new() { Name = "Passwort" }),
                p => p.Locator("input[type='password']")
            );
            await passwordField.FillAsync("secret123!");

            var submit = TrySelect(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Anmelden" }),
                p => p.Locator("button:has-text('Anmelden')"),
                p => p.Locator("text=Anmelden")
            );
            await submit.ClickAsync();
            await _page.WaitForTimeoutAsync(300);
            await CaptureScreenshotAsync("login_invalid_email_attempt");

            var error = TrySelect(
                p => p.Locator("text=Ungültige E-Mail"),
                p => p.Locator("text=Bitte eine gültige E-Mail eingeben"),
                p => p.Locator("[data-test='email-error']")
            );

            Assert.True(await error.IsVisibleAsync(), "Invalid email should trigger a visible error message.");
        }

        [Trait("Model", TestCategories.GPT5)]
        [Fact]
        public async Task Registration_MissingRequiredFields_ShowsValidation()
        {
            await NavigateToHomeAsync();

            var loginBtn = TrySelect(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Login" }),
                p => p.Locator("button:has-text('Login')"),
                p => p.Locator("text=Login")
            );
            await loginBtn.ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            var switchToRegister = TrySelect(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }),
                p => p.Locator("button:has-text('Registrieren')"),
                p => p.Locator("text=Registrieren")
            );
            await switchToRegister.ClickAsync();
            await _page.WaitForTimeoutAsync(300);
            await CaptureScreenshotAsync("registration_form_open");

            // Try submit without filling required fields
            var submit = TrySelect(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }),
                p => p.Locator("button:has-text('Registrieren')"),
                p => p.Locator("text=Registrieren")
            );
            await submit.ClickAsync();
            await _page.WaitForTimeoutAsync(300);

            var requiredError = TrySelect(
                p => p.Locator("text=Pflichtfeld"),
                p => p.Locator("text=Dieses Feld ist erforderlich"),
                p => p.Locator("[data-test='required-error']")
            );

            Assert.True(await requiredError.IsVisibleAsync(), "Submitting empty registration form should show required-field validation.");
            await CaptureScreenshotAsync("registration_required_field_errors");
        }
    }
}
