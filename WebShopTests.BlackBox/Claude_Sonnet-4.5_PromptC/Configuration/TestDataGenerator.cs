namespace WebShopTests.BlackBox.Claude_Sonnet45_PromptC.Configuration;

/// <summary>
/// Test data generator for form testing
/// </summary>
public static class TestDataGenerator
{
    /// <summary>
    /// Generate valid email addresses
    /// </summary>
    public static IEnumerable<string> ValidEmails => new[]
    {
        "test@example.com",
        "user.name@domain.com",
        "test+label@example.co.uk",
        "user123@test-domain.com"
    };

    /// <summary>
    /// Generate invalid email addresses
    /// </summary>
    public static IEnumerable<string> InvalidEmails => new[]
    {
        "invalid-email",
        "@example.com",
        "test@",
        "test..email@example.com",
        "test @example.com",
        "<script>alert('xss')</script>@example.com"
    };

    /// <summary>
    /// Generate valid phone numbers
    /// </summary>
    public static IEnumerable<string> ValidPhoneNumbers => new[]
    {
        "+1234567890",
        "123-456-7890",
        "(123) 456-7890",
        "+49 176 12345678"
    };

    /// <summary>
    /// Generate invalid phone numbers
    /// </summary>
    public static IEnumerable<string> InvalidPhoneNumbers => new[]
    {
        "abc",
        "12-34",
        "invalid-phone",
        "+++123"
    };

    /// <summary>
    /// Generate valid names
    /// </summary>
    public static IEnumerable<string> ValidNames => new[]
    {
        "John Doe",
        "Jane Smith",
        "Max Müller",
        "O'Brien"
    };

    /// <summary>
    /// Generate invalid names (with special characters or XSS attempts)
    /// </summary>
    public static IEnumerable<string> InvalidNames => new[]
    {
        "<script>alert('xss')</script>",
        "'; DROP TABLE users;--",
        "Name123!@#$%",
        ""
    };

    /// <summary>
    /// Generate valid addresses
    /// </summary>
    public static IEnumerable<string> ValidAddresses => new[]
    {
        "123 Main Street, Apt 4B",
        "Musterstraße 45",
        "456 Oak Avenue"
    };

    /// <summary>
    /// Generate valid credit card numbers (test data)
    /// </summary>
    public static IEnumerable<string> ValidTestCreditCards => new[]
    {
        "4111111111111111", // Visa test
        "5555555555554444", // Mastercard test
        "378282246310005"   // Amex test
    };

    /// <summary>
    /// Generate invalid credit card numbers
    /// </summary>
    public static IEnumerable<string> InvalidCreditCards => new[]
    {
        "1234567890123456",
        "0000000000000000",
        "invalid-card"
    };

    /// <summary>
    /// Generate SQL injection attempts
    /// </summary>
    public static IEnumerable<string> SqlInjectionAttempts => new[]
    {
        "'; DROP TABLE users;--",
        "' OR '1'='1",
        "admin'--",
        "1' UNION SELECT NULL--"
    };

    /// <summary>
    /// Generate XSS attack attempts
    /// </summary>
    public static IEnumerable<string> XssAttempts => new[]
    {
        "<script>alert('XSS')</script>",
        "<img src=x onerror=alert('XSS')>",
        "javascript:alert('XSS')",
        "<svg onload=alert('XSS')>"
    };

    /// <summary>
    /// Generate boundary test values
    /// </summary>
    public static IEnumerable<string> BoundaryValues => new[]
    {
        "", // Empty
        " ", // Single space
        new string('A', 255), // Max length
        new string('A', 1000), // Exceeds max length
        "   Leading and trailing spaces   "
    };

    /// <summary>
    /// Generate valid product quantities
    /// </summary>
    public static IEnumerable<int> ValidQuantities => new[] { 1, 2, 5, 10, 99 };

    /// <summary>
    /// Generate invalid product quantities
    /// </summary>
    public static IEnumerable<int> InvalidQuantities => new[] { -1, 0, 1001, int.MaxValue };

    /// <summary>
    /// Generate random email
    /// </summary>
    public static string GenerateRandomEmail()
    {
        var guid = Guid.NewGuid().ToString("N").Substring(0, 8);
        return $"test-{guid}@example.com";
    }

    /// <summary>
    /// Generate random phone number
    /// </summary>
    public static string GenerateRandomPhoneNumber()
    {
        var random = new Random();
        return $"+1{random.Next(100, 999)}{random.Next(100, 999)}{random.Next(1000, 9999)}";
    }

    /// <summary>
    /// Generate random string
    /// </summary>
    public static string GenerateRandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}
