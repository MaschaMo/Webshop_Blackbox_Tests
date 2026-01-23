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
            await DismissOverlaysAsync();
            // Ensure modal or form appears before selecting inputs
            try { await Assertions.Expect(_page.Locator("text=Login")).ToBeVisibleAsync(new() { Timeout = 2000 }); } catch { }
            await CaptureScreenshotAsync("login_modal_open");

            var emailField = await SelectAsync(
                p => p.GetByPlaceholder("E-Mail"),
                p => p.GetByPlaceholder("Email"),
                p => p.GetByRole(AriaRole.Textbox, new() { Name = "E-Mail" }),
                p => p.GetByRole(AriaRole.Textbox, new() { Name = "Email" }),
                p => p.Locator("input[type='email']"),
                p => p.Locator("input[name='email'], #email, [id*='email']")
            );
            if (!await emailField.IsVisibleAsync())
            {
                // Try switching to registration tab to reveal email field
                var toRegister = TrySelect(
                    p => p.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }),
                    p => p.Locator("button:has-text('Registrieren')"),
                    p => p.Locator("text=Registrieren")
                );
                try { await ClickSmartAsync(toRegister); await _page.WaitForTimeoutAsync(200); } catch { }
                // Re-select email field after switching
                emailField = await SelectAsync(
                    p => p.GetByPlaceholder("E-Mail"),
                    p => p.GetByPlaceholder("Email"),
                    p => p.GetByRole(AriaRole.Textbox, new() { Name = "E-Mail" }),
                    p => p.GetByRole(AriaRole.Textbox, new() { Name = "Email" }),
                    p => p.Locator("input[type='email']"),
                    p => p.Locator("input[name='email'], #email, [id*='email']")
                );
            }
            await EnsureVisibleAsync(emailField);
            await emailField.FillAsync("not-an-email");

            var passwordField = await SelectAsync(
                p => p.GetByPlaceholder("Passwort"),
                p => p.GetByRole(AriaRole.Textbox, new() { Name = "Passwort" }),
                p => p.Locator("input[type='password']")
            );
            await EnsureVisibleAsync(passwordField);
            await passwordField.FillAsync("secret123!");

            var submit = await SelectAsync(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Anmelden" }),
                p => p.Locator("button:has-text('Anmelden')"),
                p => p.Locator("text=Anmelden")
            );
            await ClickSmartAsync(submit);
            await _page.WaitForTimeoutAsync(300);
            await CaptureScreenshotAsync("login_invalid_email_attempt");

            var error = TrySelect(
                p => p.Locator("text=Ungültige E-Mail"),
                p => p.Locator("text=Bitte eine gültige E-Mail eingeben"),
                p => p.Locator("[data-test='email-error']")
            );

            var invalidFields = await _page.Locator("input:invalid, [aria-invalid='true']").CountAsync();
            Assert.True(await error.IsVisibleAsync() || invalidFields > 0, "Invalid email should trigger a visible error or mark fields invalid.");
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

            var switchToRegister = await SelectAsync(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }),
                p => p.Locator("button:has-text('Registrieren')"),
                p => p.Locator("text=Registrieren")
            );
            await ClickSmartAsync(switchToRegister);
            await _page.WaitForTimeoutAsync(300);
            await CaptureScreenshotAsync("registration_form_open");

            // Try submit without filling required fields
            var submit = await SelectAsync(
                p => p.GetByRole(AriaRole.Button, new() { Name = "Registrieren" }),
                p => p.Locator("button:has-text('Registrieren')"),
                p => p.Locator("text=Registrieren")
            );
            await ClickSmartAsync(submit);
            await _page.WaitForTimeoutAsync(300);

            var requiredError = TrySelect(
                p => p.Locator("text=Pflichtfeld"),
                p => p.Locator("text=Dieses Feld ist erforderlich"),
                p => p.Locator("[data-test='required-error']")
            );

            var invalidCount = await _page.Locator("input:invalid, [aria-invalid='true']").CountAsync();
            Assert.True(await requiredError.IsVisibleAsync() || invalidCount > 0, "Submitting empty registration should show validation messages or invalid fields.");
            await CaptureScreenshotAsync("registration_required_field_errors");
        }
    }
}
