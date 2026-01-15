using Microsoft.Playwright;

namespace WebShopTests.BlackBox.ClaudeSonnet45.PageObjects;

/// <summary>
/// Page Object for the Login/Registration modal
/// Handles user authentication and registration
/// </summary>
public class LoginPage
{
    private readonly IPage _page;

    // Locators
    private ILocator LoginHeading => _page.GetByRole(AriaRole.Heading, new() { Name = "Login / Registrierung" });
    private ILocator UsernameInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "Benutzername:" });
    private ILocator PasswordInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "Passwort:" });
    private ILocator LoginButton => _page.Locator("#loginForm").GetByRole(AriaRole.Button, new() { Name = "Login" });
    private ILocator RegisterButton => _page.GetByRole(AriaRole.Button, new() { Name = "Registrieren" });
    private ILocator CancelButton => _page.GetByRole(AriaRole.Button, new() { Name = "Abbrechen" });
    private ILocator SuccessMessage => _page.Locator(".success-message");
    private ILocator ErrorMessage => _page.Locator(".error-message");

    public LoginPage(IPage page)
    {
        _page = page;
    }

    public async Task<bool> IsLoginFormVisibleAsync()
    {
        try
        {
            await LoginHeading.WaitForAsync(new() { Timeout = 3000 });
            return await LoginHeading.IsVisibleAsync();
        }
        catch
        {
            return false;
        }
    }

    public async Task FillUsernameAsync(string username)
    {
        await UsernameInput.FillAsync(username);
    }

    public async Task FillPasswordAsync(string password)
    {
        await PasswordInput.FillAsync(password);
    }

    public async Task ClickLoginAsync()
    {
        await LoginButton.ClickAsync();
        await _page.WaitForTimeoutAsync(500);
    }

    public async Task ClickRegisterAsync()
    {
        await RegisterButton.ClickAsync();
        await _page.WaitForTimeoutAsync(500);
    }

    public async Task ClickCancelAsync()
    {
        await CancelButton.ClickAsync();
        await _page.WaitForTimeoutAsync(300);
    }

    public async Task<string?> GetSuccessMessageAsync()
    {
        try
        {
            await SuccessMessage.WaitForAsync(new() { Timeout = 2000 });
            return await SuccessMessage.TextContentAsync();
        }
        catch
        {
            return null;
        }
    }

    public async Task<string?> GetErrorMessageAsync()
    {
        try
        {
            await ErrorMessage.WaitForAsync(new() { Timeout = 2000 });
            return await ErrorMessage.TextContentAsync();
        }
        catch
        {
            return null;
        }
    }

    public async Task RegisterUserAsync(string username, string password)
    {
        await FillUsernameAsync(username);
        await FillPasswordAsync(password);
        await ClickRegisterAsync();
    }

    public async Task LoginUserAsync(string username, string password)
    {
        await FillUsernameAsync(username);
        await FillPasswordAsync(password);
        await ClickLoginAsync();
    }

    public async Task<string> GetUsernamePlaceholderAsync()
    {
        return await UsernameInput.GetAttributeAsync("placeholder") ?? "";
    }

    public async Task<string> GetPasswordPlaceholderAsync()
    {
        return await PasswordInput.GetAttributeAsync("placeholder") ?? "";
    }

    public async Task<bool> AreInputFieldsEmptyAsync()
    {
        var username = await UsernameInput.InputValueAsync();
        var password = await PasswordInput.InputValueAsync();
        return string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password);
    }

    public async Task<bool> IsLoginButtonEnabledAsync()
    {
        return await LoginButton.IsEnabledAsync();
    }

    public async Task<bool> IsRegisterButtonEnabledAsync()
    {
        return await RegisterButton.IsEnabledAsync();
    }
}
