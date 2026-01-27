using Microsoft.Playwright;

namespace WebShopTests.BlackBox.Claude_Sonnet45_PromptC.Helpers;

/// <summary>
/// Helper class for exploring and testing interactive elements
/// </summary>
public class ExplorationHelper
{
    private readonly IPage _page;
    private readonly HashSet<string> _visitedUrls = new();
    private readonly List<string> _discoveredIssues = new();

    public ExplorationHelper(IPage page)
    {
        _page = page;
    }

    public IReadOnlyList<string> DiscoveredIssues => _discoveredIssues.AsReadOnly();

    /// <summary>
    /// Discover and test all clickable elements on the current page
    /// </summary>
    public async Task<List<ElementInfo>> DiscoverClickableElementsAsync()
    {
        var elements = new List<ElementInfo>();
        var selectors = new[]
        {
            "a[href]:visible",
            "button:visible:not([disabled])",
            "input[type='submit']:visible:not([disabled])",
            "input[type='button']:visible:not([disabled])",
            "[role='button']:visible:not([disabled])"
        };

        foreach (var selector in selectors)
        {
            try
            {
                var locators = await _page.QuerySelectorAllAsync(selector);
                foreach (var locator in locators)
                {
                    try
                    {
                        if (await locator.IsVisibleAsync())
                        {
                            var tagName = await locator.EvaluateAsync<string>("el => el.tagName");
                            var text = await locator.TextContentAsync() ?? "";
                            var href = await locator.GetAttributeAsync("href");
                            var ariaLabel = await locator.GetAttributeAsync("aria-label");
                            var id = await locator.GetAttributeAsync("id");
                            var className = await locator.GetAttributeAsync("class");

                            elements.Add(new ElementInfo
                            {
                                TagName = tagName,
                                Text = text.Trim(),
                                Href = href,
                                AriaLabel = ariaLabel,
                                Id = id,
                                ClassName = className,
                                Selector = selector
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        _discoveredIssues.Add($"Error evaluating element: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                _discoveredIssues.Add($"Error with selector {selector}: {ex.Message}");
            }
        }

        return elements;
    }

    /// <summary>
    /// Discover all form inputs and their properties
    /// </summary>
    public async Task<List<FormInputInfo>> DiscoverFormInputsAsync()
    {
        var inputs = new List<FormInputInfo>();
        var selectors = new[]
        {
            "input:visible:not([type='submit']):not([type='button']):not([disabled])",
            "textarea:visible:not([disabled])",
            "select:visible:not([disabled])"
        };

        foreach (var selector in selectors)
        {
            try
            {
                var locators = await _page.QuerySelectorAllAsync(selector);
                foreach (var locator in locators)
                {
                    try
                    {
                        if (await locator.IsVisibleAsync())
                        {
                            var tagName = await locator.EvaluateAsync<string>("el => el.tagName");
                            var type = await locator.GetAttributeAsync("type") ?? "";
                            var name = await locator.GetAttributeAsync("name") ?? "";
                            var id = await locator.GetAttributeAsync("id") ?? "";
                            var placeholder = await locator.GetAttributeAsync("placeholder") ?? "";
                            var required = await locator.EvaluateAsync<bool>("el => el.required");
                            var pattern = await locator.GetAttributeAsync("pattern");
                            var ariaLabel = await locator.GetAttributeAsync("aria-label");

                            inputs.Add(new FormInputInfo
                            {
                                TagName = tagName,
                                Type = type,
                                Name = name,
                                Id = id,
                                Placeholder = placeholder,
                                IsRequired = required,
                                Pattern = pattern,
                                AriaLabel = ariaLabel
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        _discoveredIssues.Add($"Error evaluating form input: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                _discoveredIssues.Add($"Error with selector {selector}: {ex.Message}");
            }
        }

        return inputs;
    }

    /// <summary>
    /// Test form inputs with valid and invalid data
    /// </summary>
    public async Task<List<FormTestResult>> TestFormInputsAsync(List<FormInputInfo> inputs)
    {
        var results = new List<FormTestResult>();

        foreach (var input in inputs)
        {
            var result = new FormTestResult
            {
                InputInfo = input,
                TestCases = new List<TestCase>()
            };

            // Generate test data based on input type
            var testData = GenerateTestData(input);

            foreach (var (value, isValid) in testData)
            {
                try
                {
                    var selector = !string.IsNullOrEmpty(input.Id)
                        ? $"#{input.Id}"
                        : !string.IsNullOrEmpty(input.Name)
                            ? $"[name='{input.Name}']"
                            : $"{input.TagName}[placeholder='{input.Placeholder}']";

                    var element = await _page.QuerySelectorAsync(selector);
                    if (element != null)
                    {
                        await element.FillAsync(value);
                        await Task.Delay(100); // Wait for validation

                        var hasError = await CheckForValidationErrorAsync(element);

                        result.TestCases.Add(new TestCase
                        {
                            InputValue = value,
                            ExpectedValid = isValid,
                            ActuallyValid = !hasError,
                            Passed = isValid == !hasError
                        });
                    }
                }
                catch (Exception ex)
                {
                    _discoveredIssues.Add($"Error testing input {input.Name}: {ex.Message}");
                }
            }

            results.Add(result);
        }

        return results;
    }

    /// <summary>
    /// Check for accessibility issues
    /// </summary>
    public async Task<List<AccessibilityIssue>> CheckAccessibilityAsync()
    {
        var issues = new List<AccessibilityIssue>();

        // Check for images without alt text
        var images = await _page.QuerySelectorAllAsync("img");
        foreach (var img in images)
        {
            var alt = await img.GetAttributeAsync("alt");
            var src = await img.GetAttributeAsync("src");
            if (string.IsNullOrEmpty(alt))
            {
                issues.Add(new AccessibilityIssue
                {
                    Type = "Missing Alt Text",
                    Element = "img",
                    Description = $"Image without alt text: {src}",
                    Severity = "High"
                });
            }
        }

        // Check for buttons without aria-label or text
        var buttons = await _page.QuerySelectorAllAsync("button");
        foreach (var button in buttons)
        {
            var text = await button.TextContentAsync();
            var ariaLabel = await button.GetAttributeAsync("aria-label");
            if (string.IsNullOrWhiteSpace(text) && string.IsNullOrEmpty(ariaLabel))
            {
                issues.Add(new AccessibilityIssue
                {
                    Type = "Missing Label",
                    Element = "button",
                    Description = "Button without text or aria-label",
                    Severity = "High"
                });
            }
        }

        // Check for form inputs without labels
        var inputs = await _page.QuerySelectorAllAsync("input:not([type='hidden']):not([type='submit']):not([type='button'])");
        foreach (var input in inputs)
        {
            var id = await input.GetAttributeAsync("id");
            var ariaLabel = await input.GetAttributeAsync("aria-label");
            var ariaLabelledBy = await input.GetAttributeAsync("aria-labelledby");

            IElementHandle? label = null;
            if (!string.IsNullOrEmpty(id))
            {
                label = await _page.QuerySelectorAsync($"label[for='{id}']");
            }

            if (label == null && string.IsNullOrEmpty(ariaLabel) && string.IsNullOrEmpty(ariaLabelledBy))
            {
                var name = await input.GetAttributeAsync("name");
                issues.Add(new AccessibilityIssue
                {
                    Type = "Missing Label",
                    Element = "input",
                    Description = $"Input without label: {name}",
                    Severity = "Medium"
                });
            }
        }

        // Check for links without text
        var links = await _page.QuerySelectorAllAsync("a[href]");
        foreach (var link in links)
        {
            var text = await link.TextContentAsync();
            var ariaLabel = await link.GetAttributeAsync("aria-label");
            if (string.IsNullOrWhiteSpace(text) && string.IsNullOrEmpty(ariaLabel))
            {
                var href = await link.GetAttributeAsync("href");
                issues.Add(new AccessibilityIssue
                {
                    Type = "Missing Link Text",
                    Element = "a",
                    Description = $"Link without text: {href}",
                    Severity = "High"
                });
            }
        }

        return issues;
    }

    /// <summary>
    /// Navigate through application and discover all pages
    /// </summary>
    public async Task<List<string>> DiscoverPagesAsync(int maxDepth = 2)
    {
        var discoveredPages = new List<string> { _page.Url };
        _visitedUrls.Add(_page.Url);

        await DiscoverPagesRecursiveAsync(_page.Url, 0, maxDepth, discoveredPages);

        return discoveredPages;
    }

    private async Task DiscoverPagesRecursiveAsync(string currentUrl, int depth, int maxDepth, List<string> discoveredPages)
    {
        if (depth >= maxDepth) return;

        var links = await _page.QuerySelectorAllAsync("a[href]");
        var baseUri = new Uri(currentUrl);

        foreach (var link in links)
        {
            try
            {
                var href = await link.GetAttributeAsync("href");
                if (string.IsNullOrEmpty(href) || href.StartsWith("#") || href.StartsWith("javascript:") || href.StartsWith("mailto:"))
                    continue;

                var absoluteUrl = new Uri(baseUri, href).ToString();
                
                // Only follow internal links
                if (absoluteUrl.StartsWith(baseUri.GetLeftPart(UriPartial.Authority)))
                {
                    if (!_visitedUrls.Contains(absoluteUrl))
                    {
                        _visitedUrls.Add(absoluteUrl);
                        discoveredPages.Add(absoluteUrl);

                        // Visit the page
                        await _page.GotoAsync(absoluteUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 10000 });
                        await Task.Delay(500);

                        await DiscoverPagesRecursiveAsync(absoluteUrl, depth + 1, maxDepth, discoveredPages);

                        // Go back
                        await _page.GoBackAsync(new PageGoBackOptions { WaitUntil = WaitUntilState.NetworkIdle });
                    }
                }
            }
            catch (Exception ex)
            {
                _discoveredIssues.Add($"Error navigating to link: {ex.Message}");
            }
        }
    }

    private List<(string value, bool isValid)> GenerateTestData(FormInputInfo input)
    {
        var testData = new List<(string, bool)>();

        switch (input.Type.ToLower())
        {
            case "email":
                testData.Add(("test@example.com", true));
                testData.Add(("valid.email@domain.co.uk", true));
                testData.Add(("invalid-email", false));
                testData.Add(("@example.com", false));
                testData.Add(("test@", false));
                break;

            case "tel":
            case "phone":
                testData.Add(("+1234567890", true));
                testData.Add(("123-456-7890", true));
                testData.Add(("invalid-phone", false));
                testData.Add(("abc", false));
                break;

            case "number":
                testData.Add(("123", true));
                testData.Add(("45.67", true));
                testData.Add(("abc", false));
                testData.Add(("-999", input.Pattern == null || !input.Pattern.Contains("\\d+"))); // Depends on pattern
                break;

            case "url":
                testData.Add(("https://www.example.com", true));
                testData.Add(("http://test.com", true));
                testData.Add(("not-a-url", false));
                testData.Add(("www.example", false));
                break;

            case "password":
                testData.Add(("ValidP@ssw0rd", true));
                testData.Add(("12345", !input.IsRequired || input.Pattern == null)); // Weak password
                testData.Add(("", !input.IsRequired));
                break;

            case "text":
            case "":
                if (input.Name.ToLower().Contains("email") || input.Placeholder.ToLower().Contains("email"))
                {
                    testData.Add(("test@example.com", true));
                    testData.Add(("invalid-email", false));
                }
                else if (input.Name.ToLower().Contains("phone") || input.Placeholder.ToLower().Contains("phone"))
                {
                    testData.Add(("+1234567890", true));
                    testData.Add(("invalid", false));
                }
                else
                {
                    testData.Add(("Valid Input Text", true));
                    testData.Add(("", !input.IsRequired));
                    testData.Add(("<script>alert('xss')</script>", false)); // XSS attempt
                }
                break;

            default:
                testData.Add(("Valid Input", true));
                testData.Add(("", !input.IsRequired));
                break;
        }

        return testData;
    }

    private async Task<bool> CheckForValidationErrorAsync(IElementHandle element)
    {
        try
        {
            // Check for HTML5 validity
            var isValid = await element.EvaluateAsync<bool>("el => el.validity && el.validity.valid");
            if (!isValid) return true;

            // Check for error classes or attributes
            var className = await element.GetAttributeAsync("class") ?? "";
            if (className.Contains("error") || className.Contains("invalid"))
                return true;

            var ariaInvalid = await element.GetAttributeAsync("aria-invalid");
            if (ariaInvalid == "true") return true;

            // Check for nearby error messages
            var parent = await element.EvaluateAsync<bool>(@"
                el => {
                    const parent = el.parentElement;
                    if (!parent) return false;
                    const errorEl = parent.querySelector('.error, .invalid, [class*=""error""], [class*=""invalid""]');
                    return errorEl !== null;
                }
            ");

            return parent;
        }
        catch
        {
            return false;
        }
    }
}

/// <summary>
/// Information about a clickable element
/// </summary>
public class ElementInfo
{
    public string TagName { get; set; } = "";
    public string Text { get; set; } = "";
    public string? Href { get; set; }
    public string? AriaLabel { get; set; }
    public string? Id { get; set; }
    public string? ClassName { get; set; }
    public string Selector { get; set; } = "";
}

/// <summary>
/// Information about a form input
/// </summary>
public class FormInputInfo
{
    public string TagName { get; set; } = "";
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Id { get; set; } = "";
    public string Placeholder { get; set; } = "";
    public bool IsRequired { get; set; }
    public string? Pattern { get; set; }
    public string? AriaLabel { get; set; }
}

/// <summary>
/// Result of form input testing
/// </summary>
public class FormTestResult
{
    public FormInputInfo InputInfo { get; set; } = new();
    public List<TestCase> TestCases { get; set; } = new();
}

/// <summary>
/// Individual test case for form input
/// </summary>
public class TestCase
{
    public string InputValue { get; set; } = "";
    public bool ExpectedValid { get; set; }
    public bool ActuallyValid { get; set; }
    public bool Passed { get; set; }
}

/// <summary>
/// Accessibility issue found during testing
/// </summary>
public class AccessibilityIssue
{
    public string Type { get; set; } = "";
    public string Element { get; set; } = "";
    public string Description { get; set; } = "";
    public string Severity { get; set; } = "";
}
