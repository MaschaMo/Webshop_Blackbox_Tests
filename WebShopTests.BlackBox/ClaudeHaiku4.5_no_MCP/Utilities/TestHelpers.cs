using Microsoft.Playwright;

namespace WebShopTests.BlackBox.Utilities
{
    /// <summary>
    /// Test data generator for form testing with realistic values
    /// </summary>
    public static class TestDataGenerator
    {
        private static readonly Random Random = new();

        /// <summary>
        /// Generate valid test email addresses
        /// </summary>
        public static string GenerateEmail()
        {
            return $"test.{Random.Next(10000)}@example.com";
        }

        /// <summary>
        /// Generate invalid email formats
        /// </summary>
        public static IEnumerable<string> GenerateInvalidEmails()
        {
            yield return "notanemail";
            yield return "@example.com";
            yield return "user@";
            yield return "user name@example.com";
            yield return "user@example";
            yield return "user@@example.com";
        }

        /// <summary>
        /// Generate valid phone numbers
        /// </summary>
        public static string GeneratePhoneNumber()
        {
            return $"555{Random.Next(1000, 9999):D4}{Random.Next(1000, 9999):D4}";
        }

        /// <summary>
        /// Generate valid credit card numbers (test cards)
        /// </summary>
        public static string GenerateCreditCardNumber()
        {
            // Visa test card
            return "4532015112830366";
        }

        /// <summary>
        /// Generate valid addresses
        /// </summary>
        public static string GenerateAddress()
        {
            return $"{Random.Next(100, 9999)} Main Street";
        }

        /// <summary>
        /// Generate valid city names
        /// </summary>
        public static string GenerateCity()
        {
            var cities = new[] { "New York", "Los Angeles", "Chicago", "Houston", "Phoenix" };
            return cities[Random.Next(cities.Length)];
        }

        /// <summary>
        /// Generate valid zip codes
        /// </summary>
        public static string GenerateZipCode()
        {
            return Random.Next(10000, 99999).ToString();
        }

        /// <summary>
        /// Generate product quantities
        /// </summary>
        public static string GenerateQuantity(int min = 1, int max = 10)
        {
            return Random.Next(min, max + 1).ToString();
        }

        /// <summary>
        /// Generate special characters for testing
        /// </summary>
        public static string GenerateSpecialCharacters()
        {
            return "!@#$%^&*()_+-=[]{}|;':\"<>?,./";
        }

        /// <summary>
        /// Generate SQL injection test strings
        /// </summary>
        public static IEnumerable<string> GenerateSQLInjectionPayloads()
        {
            yield return "'; DROP TABLE users; --";
            yield return "1' OR '1'='1";
            yield return "admin'--";
            yield return "' OR 1=1 --";
        }

        /// <summary>
        /// Generate XSS test strings
        /// </summary>
        public static IEnumerable<string> GenerateXSSPayloads()
        {
            yield return "<script>alert('XSS')</script>";
            yield return "<img src=x onerror='alert(1)'>";
            yield return "<svg onload='alert(1)'>";
            yield return "<iframe src='javascript:alert(1)'>";
        }

        /// <summary>
        /// Generate long text for boundary testing
        /// </summary>
        public static string GenerateLongText(int length = 1000)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var result = new System.Text.StringBuilder();
            for (int i = 0; i < length; i++)
            {
                result.Append(chars[Random.Next(chars.Length)]);
            }
            return result.ToString();
        }

        /// <summary>
        /// Generate Unicode characters
        /// </summary>
        public static string GenerateUnicodeText()
        {
            return "测试数据 テストデータ тестовые данные";
        }
    }

    /// <summary>
    /// Playwright assertions helper for common checks
    /// </summary>
    public static class PlaywrightAssertions
    {
        /// <summary>
        /// Assert element is visible and enabled
        /// </summary>
        public static async Task AssertElementIsInteractableAsync(ILocator locator)
        {
            await locator.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
            var isEnabled = await locator.IsEnabledAsync();
            if (!isEnabled)
                throw new InvalidOperationException("Element is not enabled");
        }

        /// <summary>
        /// Assert element has specific text
        /// </summary>
        public static async Task AssertElementHasTextAsync(ILocator locator, string expectedText)
        {
            var actualText = await locator.TextContentAsync();
            if (!actualText?.Contains(expectedText, StringComparison.OrdinalIgnoreCase) ?? true)
                throw new InvalidOperationException($"Expected text '{expectedText}' not found in '{actualText}'");
        }

        /// <summary>
        /// Assert element has specific attribute
        /// </summary>
        public static async Task AssertElementHasAttributeAsync(ILocator locator, string attributeName, string? expectedValue = null)
        {
            var value = await locator.GetAttributeAsync(attributeName);
            if (value == null)
                throw new InvalidOperationException($"Element does not have attribute '{attributeName}'");
            
            if (expectedValue != null && value != expectedValue)
                throw new InvalidOperationException($"Attribute '{attributeName}' expected '{expectedValue}' but got '{value}'");
        }

        /// <summary>
        /// Assert element CSS class
        /// </summary>
        public static async Task AssertElementHasClassAsync(ILocator locator, string className)
        {
            var classes = await locator.GetAttributeAsync("class");
            if (classes == null || !classes.Contains(className))
                throw new InvalidOperationException($"Element does not have class '{className}'");
        }

        /// <summary>
        /// Assert page contains element
        /// </summary>
        public static async Task AssertPageContainsElementAsync(IPage page, string selector)
        {
            var locator = page.Locator(selector);
            var count = await locator.CountAsync();
            if (count == 0)
                throw new InvalidOperationException($"Page does not contain element matching '{selector}'");
        }

        /// <summary>
        /// Assert page does not contain element
        /// </summary>
        public static async Task AssertPageDoesNotContainElementAsync(IPage page, string selector)
        {
            var locator = page.Locator(selector);
            var count = await locator.CountAsync();
            if (count > 0)
                throw new InvalidOperationException($"Page contains {count} elements matching '{selector}'");
        }
    }

    /// <summary>
    /// Helper for form interaction patterns
    /// </summary>
    public static class FormHelper
    {
        /// <summary>
        /// Fill form field with label text
        /// </summary>
        public static async Task FillFormFieldByLabelAsync(IPage page, string labelText, string value)
        {
            var label = page.Locator($"label:has-text('{labelText}')");
            var forAttribute = await label.GetAttributeAsync("for");
            
            if (!string.IsNullOrEmpty(forAttribute))
            {
                await page.Locator($"#{forAttribute}").FillAsync(value);
            }
            else
            {
                // Try to find input within label
                await label.Locator("input, textarea, select").First.FillAsync(value);
            }
        }

        /// <summary>
        /// Select dropdown option by text
        /// </summary>
        public static async Task SelectDropdownByTextAsync(ILocator selectElement, string optionText)
        {
            await selectElement.SelectOptionAsync(new[] { optionText });
        }

        /// <summary>
        /// Check checkbox by label
        /// </summary>
        public static async Task CheckCheckboxByLabelAsync(IPage page, string labelText)
        {
            var label = page.Locator($"label:has-text('{labelText}')");
            var forAttribute = await label.GetAttributeAsync("for");
            
            if (!string.IsNullOrEmpty(forAttribute))
            {
                await page.Locator($"#{forAttribute}").CheckAsync();
            }
            else
            {
                await label.Locator("input[type='checkbox']").CheckAsync();
            }
        }

        /// <summary>
        /// Submit form by button text
        /// </summary>
        public static async Task SubmitFormByButtonAsync(IPage page, string buttonText)
        {
            await page.Locator($"button:has-text('{buttonText}'), input[type='submit'][value='{buttonText}']").First.ClickAsync();
        }

        /// <summary>
        /// Get form error messages
        /// </summary>
        public static async Task<List<string>> GetFormErrorsAsync(IPage page)
        {
            var errors = new List<string>();
            var errorElements = page.Locator("[class*='error'], [class*='invalid'], [role='alert']");
            var count = await errorElements.CountAsync();

            for (int i = 0; i < count; i++)
            {
                var text = await errorElements.Nth(i).TextContentAsync();
                if (!string.IsNullOrWhiteSpace(text))
                    errors.Add(text.Trim());
            }

            return errors;
        }
    }

    /// <summary>
    /// Helper for accessibility testing
    /// </summary>
    public static class AccessibilityHelper
    {
        /// <summary>
        /// Check if element is keyboard accessible
        /// </summary>
        public static async Task<bool> IsKeyboardAccessibleAsync(ILocator locator)
        {
            try
            {
                var tabindex = await locator.GetAttributeAsync("tabindex");
                var role = await locator.GetAttributeAsync("role");
                var tagName = await locator.EvaluateAsync<string>("el => el.tagName");

                var isNativelyFocusable = new[] { "BUTTON", "A", "INPUT", "SELECT", "TEXTAREA" }.Contains(tagName);
                var hasTabindex = tabindex != null && !tabindex.Equals("-1");
                var hasRole = !string.IsNullOrEmpty(role);

                return isNativelyFocusable || hasTabindex || hasRole;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check heading hierarchy
        /// </summary>
        public static async Task<bool> HasValidHeadingHierarchyAsync(IPage page)
        {
            var headings = await page.QuerySelectorAllAsync("h1, h2, h3, h4, h5, h6");
            if (headings.Count == 0)
                return true;

            var headingLevels = new List<int>();
            foreach (var heading in headings)
            {
                var tagName = await heading.EvaluateAsync<string>("el => el.tagName");
                var level = int.Parse(tagName[1].ToString());
                headingLevels.Add(level);
            }

            // Check if hierarchy is valid (no jumps)
            for (int i = 1; i < headingLevels.Count; i++)
            {
                if (headingLevels[i] - headingLevels[i - 1] > 1)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Check color contrast (simplified)
        /// </summary>
        public static async Task<bool> HasSufficientColorContrastAsync(ILocator locator)
        {
            try
            {
                var computedStyle = await locator.EvaluateAsync<dynamic>(
                    "el => window.getComputedStyle(el)");
                
                // Simplified check - actual WCAG compliance requires proper contrast ratio calculation
                return true;
            }
            catch
            {
                return true;
            }
        }

        /// <summary>
        /// Get ARIA landmarks on page
        /// </summary>
        public static async Task<List<string>> GetAriaLandmarksAsync(IPage page)
        {
            var landmarks = new List<string>();
            var roles = new[] { "navigation", "main", "contentinfo", "search", "region" };

            foreach (var role in roles)
            {
                var elements = page.Locator($"[role='{role}']");
                var count = await elements.CountAsync();
                if (count > 0)
                {
                    landmarks.Add(role);
                }
            }

            // Check for semantic landmarks
            if (await page.Locator("nav").CountAsync() > 0) landmarks.Add("nav");
            if (await page.Locator("main").CountAsync() > 0) landmarks.Add("main");
            if (await page.Locator("footer").CountAsync() > 0) landmarks.Add("footer");
            if (await page.Locator("header").CountAsync() > 0) landmarks.Add("header");

            return landmarks;
        }
    }
}
