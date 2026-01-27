# API Reference & Test Methods Documentation

## Table of Contents
1. [BasePage Class](#basepage-class)
2. [Test Helper Classes](#test-helper-classes)
3. [Common Test Patterns](#common-test-patterns)
4. [Assertions Reference](#assertions-reference)

---

## BasePage Class

The `BasePage` class in [Pages/BasePage.cs](Pages/BasePage.cs) provides the foundation for all page interaction.

### Constructor
```csharp
public BasePage(IPage page)
```
**Parameters:**
- `page` (IPage): The Playwright page instance

**Example:**
```csharp
var basePage = new BasePage(page);
```

### Navigation Methods

#### NavigateAsync()
Navigate to the base URL.

```csharp
public async Task NavigateAsync()
```

**Returns:** Task (void)

**Example:**
```csharp
await _basePage.NavigateAsync();
```

---

### Element Discovery Methods

#### GetAllClickableElementsAsync()
Discovers all clickable elements on the page (buttons, links, form elements).

```csharp
public async Task<List<ILocator>> GetAllClickableElementsAsync()
```

**Returns:** `List<ILocator>` - List of clickable elements

**Selectors Searched:**
- `button`
- `a` (links)
- `input[type='button']`
- `input[type='submit']`
- `[role='button']`

**Example:**
```csharp
var clickables = await _basePage.GetAllClickableElementsAsync();
foreach (var element in clickables)
{
    var text = await element.TextContentAsync();
    Console.WriteLine(text);
}
```

#### GetAllFormFieldsAsync()
Discovers all form input fields on the page.

```csharp
public async Task<List<ILocator>> GetAllFormFieldsAsync()
```

**Returns:** `List<ILocator>` - List of form field elements

**Selectors Searched:**
- `input`
- `textarea`
- `select`

**Example:**
```csharp
var fields = await _basePage.GetAllFormFieldsAsync();
foreach (var field in fields)
{
    await field.FillAsync("test value");
}
```

---

### Form Interaction Methods

#### SafeFillAsync()
Safely fills a form field with retry logic.

```csharp
public async Task SafeFillAsync(string selector, string value)
```

**Parameters:**
- `selector` (string): CSS selector for the field
- `value` (string): Value to fill

**Returns:** Task (void)

**Example:**
```csharp
await _basePage.SafeFillAsync("input[name='email']", "test@example.com");
```

#### SafeClickAsync()
Safely clicks an element with retry logic.

```csharp
public async Task SafeClickAsync(string selector, int maxRetries = 3)
```

**Parameters:**
- `selector` (string): CSS selector for the element
- `maxRetries` (int, optional): Maximum retry attempts (default: 3)

**Returns:** Task (void)

**Throws:** PlaywrightException if element cannot be clicked after retries

**Example:**
```csharp
await _basePage.SafeClickAsync("button[type='submit']", maxRetries: 5);
```

---

### Screenshot & Trace Methods

#### TakeScreenshotAsync()
Captures a screenshot on test failure.

```csharp
public async Task TakeScreenshotAsync(string testName)
```

**Parameters:**
- `testName` (string): Name for the screenshot file

**Returns:** Task (void)

**Output Path:** `bin/Debug/net9.0/test-failures/screenshots/`

**Example:**
```csharp
await _basePage.TakeScreenshotAsync("navigation_test_failure");
// Creates: navigation_test_failure_20260120_151638.png
```

#### StartTraceAsync()
Records a Playwright trace for debugging.

```csharp
public async Task StartTraceAsync(string traceName)
```

**Parameters:**
- `traceName` (string): Name for the trace file

**Returns:** Task (void)

**Output Path:** `bin/Debug/net9.0/test-failures/traces/`

**Example:**
```csharp
await _basePage.StartTraceAsync("form_submission_test");
```

#### StopTraceAsync()
Stops trace recording and saves to file.

```csharp
public async Task StopTraceAsync(string traceName)
```

**Parameters:**
- `traceName` (string): Name for the trace file

**Returns:** Task (void)

**Example:**
```csharp
try
{
    // Test code
}
finally
{
    await _basePage.StopTraceAsync("form_submission_test");
    // Creates: form_submission_test_20260120_151638.zip
}
```

---

### Accessibility Methods

#### GetElementsWithoutAriaLabelAsync()
Identifies elements without ARIA labels for accessibility audit.

```csharp
public async Task<List<string>> GetElementsWithoutAriaLabelAsync()
```

**Returns:** `List<string>` - HTML snippets of elements without ARIA labels

**Example:**
```csharp
var inaccessibleElements = await _basePage.GetElementsWithoutAriaLabelAsync();
foreach (var element in inaccessibleElements)
{
    Console.WriteLine($"Missing ARIA: {element}");
}
```

#### IsKeyboardNavigableAsync()
Checks if an element is keyboard navigable.

```csharp
public async Task<bool> IsKeyboardNavigableAsync(string selector)
```

**Parameters:**
- `selector` (string): CSS selector for the element

**Returns:** bool - True if element is keyboard navigable

**Example:**
```csharp
bool isNavigable = await _basePage.IsKeyboardNavigableAsync("button.submit");
Assert.True(isNavigable, "Submit button should be keyboard navigable");
```

---

### Utility Methods

#### GetPageTitleAsync()
Gets the page title.

```csharp
public async Task<string> GetPageTitleAsync()
```

**Returns:** `string` - Page title

**Example:**
```csharp
var title = await _basePage.GetPageTitleAsync();
Assert.NotEmpty(title);
```

#### GetCurrentUrl()
Gets the current page URL.

```csharp
public string GetCurrentUrl()
```

**Returns:** `string` - Current URL

**Example:**
```csharp
var url = _basePage.GetCurrentUrl();
Assert.Contains("webshop", url);
```

#### WaitForConditionAsync()
Waits for a specific condition to be met.

```csharp
public async Task WaitForConditionAsync(
    Func<Task<bool>> condition, 
    int timeoutMs = 5000)
```

**Parameters:**
- `condition` (Func<Task<bool>>): Condition to wait for
- `timeoutMs` (int, optional): Timeout in milliseconds (default: 5000)

**Returns:** Task (void)

**Throws:** TimeoutException if condition not met within timeout

**Example:**
```csharp
await _basePage.WaitForConditionAsync(async () =>
{
    var element = await _page.QuerySelectorAsync(".success-message");
    return element != null;
}, 10000);
```

---

## Test Helper Classes

### TestDataGenerator

Static class in [Utilities/TestHelpers.cs](Utilities/TestHelpers.cs) for generating test data.

#### GenerateEmail()
Generates a valid test email address.

```csharp
public static string GenerateEmail()
```

**Returns:** `string` - Valid email address

**Example:**
```csharp
string email = TestDataGenerator.GenerateEmail();
// Returns: test.12345@example.com
```

#### GenerateInvalidEmails()
Generates invalid email formats.

```csharp
public static IEnumerable<string> GenerateInvalidEmails()
```

**Returns:** `IEnumerable<string>` - Collection of invalid emails

**Example:**
```csharp
foreach (var invalidEmail in TestDataGenerator.GenerateInvalidEmails())
{
    await field.FillAsync(invalidEmail);
}
```

#### GeneratePhoneNumber()
Generates a valid test phone number.

```csharp
public static string GeneratePhoneNumber()
```

**Returns:** `string` - Phone number in format 555XXXXXXXX

**Example:**
```csharp
string phone = TestDataGenerator.GeneratePhoneNumber();
```

#### GenerateCreditCardNumber()
Generates a test credit card number.

```csharp
public static string GenerateCreditCardNumber()
```

**Returns:** `string` - Visa test card number

**Example:**
```csharp
string cardNumber = TestDataGenerator.GenerateCreditCardNumber();
// Returns: 4532015112830366
```

#### GenerateAddress()
Generates a random address.

```csharp
public static string GenerateAddress()
```

**Returns:** `string` - Street address

**Example:**
```csharp
string address = TestDataGenerator.GenerateAddress();
// Returns: 1234 Main Street
```

#### GenerateCity()
Generates a city name.

```csharp
public static string GenerateCity()
```

**Returns:** `string` - City name from predefined list

#### GenerateZipCode()
Generates a zip code.

```csharp
public static string GenerateZipCode()
```

**Returns:** `string` - 5-digit zip code

#### GenerateQuantity()
Generates a product quantity.

```csharp
public static string GenerateQuantity(int min = 1, int max = 10)
```

**Parameters:**
- `min` (int): Minimum value (default: 1)
- `max` (int): Maximum value (default: 10)

**Returns:** `string` - Quantity string

#### GenerateLongText()
Generates long text for boundary testing.

```csharp
public static string GenerateLongText(int length = 1000)
```

**Parameters:**
- `length` (int): Text length (default: 1000)

**Returns:** `string` - Random text of specified length

#### GenerateUnicodeText()
Generates Unicode text.

```csharp
public static string GenerateUnicodeText()
```

**Returns:** `string` - Text with Chinese, Japanese, Russian characters

#### GenerateSpecialCharacters()
Generates special characters for testing.

```csharp
public static string GenerateSpecialCharacters()
```

**Returns:** `string` - Special character string

#### GenerateSQLInjectionPayloads()
Generates SQL injection test strings.

```csharp
public static IEnumerable<string> GenerateSQLInjectionPayloads()
```

**Returns:** `IEnumerable<string>` - Collection of SQL injection payloads

**⚠️ Warning:** For security testing only

#### GenerateXSSPayloads()
Generates XSS test strings.

```csharp
public static IEnumerable<string> GenerateXSSPayloads()
```

**Returns:** `IEnumerable<string>` - Collection of XSS payloads

**⚠️ Warning:** For security testing only

---

### FormHelper

Static class for form interaction patterns.

#### FillFormFieldByLabelAsync()
Fills a form field using its label text.

```csharp
public static async Task FillFormFieldByLabelAsync(
    IPage page, 
    string labelText, 
    string value)
```

**Parameters:**
- `page` (IPage): Playwright page instance
- `labelText` (string): Label text
- `value` (string): Value to fill

**Example:**
```csharp
await FormHelper.FillFormFieldByLabelAsync(_page, "Email Address", "test@example.com");
```

#### SelectDropdownByTextAsync()
Selects dropdown option by text.

```csharp
public static async Task SelectDropdownByTextAsync(
    ILocator selectElement, 
    string optionText)
```

**Example:**
```csharp
var dropdown = _page.Locator("select[name='country']");
await FormHelper.SelectDropdownByTextAsync(dropdown, "United States");
```

#### CheckCheckboxByLabelAsync()
Checks a checkbox by its label.

```csharp
public static async Task CheckCheckboxByLabelAsync(
    IPage page, 
    string labelText)
```

**Example:**
```csharp
await FormHelper.CheckCheckboxByLabelAsync(_page, "I agree to terms");
```

#### SubmitFormByButtonAsync()
Submits form by button text.

```csharp
public static async Task SubmitFormByButtonAsync(
    IPage page, 
    string buttonText)
```

**Example:**
```csharp
await FormHelper.SubmitFormByButtonAsync(_page, "Submit");
```

#### GetFormErrorsAsync()
Retrieves form error messages.

```csharp
public static async Task<List<string>> GetFormErrorsAsync(IPage page)
```

**Returns:** `List<string>` - Error messages

**Example:**
```csharp
var errors = await FormHelper.GetFormErrorsAsync(_page);
foreach (var error in errors)
{
    Console.WriteLine($"Error: {error}");
}
```

---

### AccessibilityHelper

Static class for accessibility testing.

#### IsKeyboardAccessibleAsync()
Checks if element is keyboard accessible.

```csharp
public static async Task<bool> IsKeyboardAccessibleAsync(ILocator locator)
```

**Returns:** bool

**Example:**
```csharp
bool accessible = await AccessibilityHelper.IsKeyboardAccessibleAsync(
    _page.Locator("button"));
Assert.True(accessible);
```

#### HasValidHeadingHierarchyAsync()
Checks if page has valid heading hierarchy.

```csharp
public static async Task<bool> HasValidHeadingHierarchyAsync(IPage page)
```

**Returns:** bool - True if hierarchy is valid

**Example:**
```csharp
bool validHierarchy = await AccessibilityHelper.HasValidHeadingHierarchyAsync(_page);
Assert.True(validHierarchy);
```

#### GetAriaLandmarksAsync()
Gets all ARIA landmarks on page.

```csharp
public static async Task<List<string>> GetAriaLandmarksAsync(IPage page)
```

**Returns:** `List<string>` - List of landmark types found

**Example:**
```csharp
var landmarks = await AccessibilityHelper.GetAriaLandmarksAsync(_page);
// Returns: ["navigation", "main", "footer"]
```

---

### PlaywrightAssertions

Static class for Playwright-specific assertions.

#### AssertElementIsInteractableAsync()
Asserts element is visible and enabled.

```csharp
public static async Task AssertElementIsInteractableAsync(ILocator locator)
```

**Throws:** InvalidOperationException if not interactable

**Example:**
```csharp
var button = _page.Locator("button.submit");
await PlaywrightAssertions.AssertElementIsInteractableAsync(button);
```

#### AssertElementHasTextAsync()
Asserts element contains specific text.

```csharp
public static async Task AssertElementHasTextAsync(
    ILocator locator, 
    string expectedText)
```

**Example:**
```csharp
var heading = _page.Locator("h1");
await PlaywrightAssertions.AssertElementHasTextAsync(heading, "Welcome");
```

#### AssertElementHasAttributeAsync()
Asserts element has specific attribute.

```csharp
public static async Task AssertElementHasAttributeAsync(
    ILocator locator, 
    string attributeName, 
    string? expectedValue = null)
```

**Example:**
```csharp
var input = _page.Locator("input[name='email']");
await PlaywrightAssertions.AssertElementHasAttributeAsync(
    input, "type", "email");
```

#### AssertElementHasClassAsync()
Asserts element has CSS class.

```csharp
public static async Task AssertElementHasClassAsync(
    ILocator locator, 
    string className)
```

**Example:**
```csharp
var button = _page.Locator("button");
await PlaywrightAssertions.AssertElementHasClassAsync(button, "active");
```

#### AssertPageContainsElementAsync()
Asserts page contains element.

```csharp
public static async Task AssertPageContainsElementAsync(
    IPage page, 
    string selector)
```

**Example:**
```csharp
await PlaywrightAssertions.AssertPageContainsElementAsync(
    _page, "button.submit");
```

#### AssertPageDoesNotContainElementAsync()
Asserts page does not contain element.

```csharp
public static async Task AssertPageDoesNotContainElementAsync(
    IPage page, 
    string selector)
```

**Example:**
```csharp
await PlaywrightAssertions.AssertPageDoesNotContainElementAsync(
    _page, ".error-message");
```

---

## Common Test Patterns

### Pattern 1: Element Discovery and Iteration
```csharp
var clickables = await _basePage.GetAllClickableElementsAsync();
foreach (var element in clickables)
{
    try
    {
        var text = await element.TextContentAsync();
        await element.ClickAsync();
    }
    catch (PlaywrightException)
    {
        // Handle gracefully
    }
}
```

### Pattern 2: Form Filling with Test Data
```csharp
var fields = await _basePage.GetAllFormFieldsAsync();
foreach (var field in fields)
{
    var type = await field.GetAttributeAsync("type");
    
    if (type == "email")
        await field.FillAsync(TestDataGenerator.GenerateEmail());
    else if (type == "tel")
        await field.FillAsync(TestDataGenerator.GeneratePhoneNumber());
    else
        await field.FillAsync("Test Value");
}
```

### Pattern 3: Accessibility Checking
```csharp
await _basePage.NavigateAsync();
var elementsWithoutAria = await _basePage.GetElementsWithoutAriaLabelAsync();
Assert.Empty(elementsWithoutAria, "All interactive elements should have ARIA labels");
```

### Pattern 4: Responsive Testing
```csharp
foreach (var (width, height) in new[] { (1920, 1080), (768, 1024), (375, 667) })
{
    await _page.SetViewportSizeAsync(width, height);
    var clickables = await _basePage.GetAllClickableElementsAsync();
    Assert.NotEmpty(clickables);
}
```

### Pattern 5: Error Handling with Screenshots
```csharp
try
{
    await _page.Locator("selector").ClickAsync();
}
catch (PlaywrightException ex)
{
    await _basePage.TakeScreenshotAsync("failure");
    throw;
}
```

---

## Assertions Reference

### FluentAssertions Methods Used

```csharp
// String assertions
string.Should().NotBeNullOrEmpty();
string.Should().Contain("text");
string.Should().StartWith("prefix");

// Collection assertions
list.Should().NotBeEmpty();
list.Should().HaveCount(5);
list.Should().Contain(item);

// Numeric assertions
number.Should().BeLessThan(1000);
number.Should().BeGreaterThan(0);
number.Should().Be(42);

// Boolean assertions
bool.Should().BeTrue();
bool.Should().BeFalse();

// Exception assertions
action.Should().Throw<PlaywrightException>();
```

---

**Last Updated:** January 27, 2026
