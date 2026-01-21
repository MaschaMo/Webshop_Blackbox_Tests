namespace WebShopTests.BlackBox.ClaudeHaiku45NoMCP.Helpers;

/// <summary>
/// Helper class for generating test data for form validation tests
/// </summary>
public static class TestDataGenerator
{
    private static readonly Random Random = new Random();

    /// <summary>
    /// Generate valid customer data
    /// </summary>
    public static CustomerData GenerateValidCustomerData()
    {
        return new CustomerData
        {
            FirstName = GenerateFirstName(),
            LastName = GenerateLastName(),
            Email = GenerateValidEmail(),
            Address = GenerateAddress(),
            City = GenerateCity(),
            ZipCode = GenerateValidZipCode(),
            Phone = GenerateValidPhoneNumber(),
            CreditCard = GenerateValidCreditCard()
        };
    }

    /// <summary>
    /// Generate invalid customer data for negative testing
    /// </summary>
    public static CustomerData GenerateInvalidCustomerData(string invalidField)
    {
        var data = GenerateValidCustomerData();

        switch (invalidField.ToLower())
        {
            case "email":
                data.Email = "invalid-email";
                break;
            case "zipcode":
                data.ZipCode = "abc";
                break;
            case "phone":
                data.Phone = "123";
                break;
            case "creditcard":
                data.CreditCard = "1234";
                break;
            case "firstname":
                data.FirstName = "";
                break;
            case "lastname":
                data.LastName = "";
                break;
        }

        return data;
    }

    /// <summary>
    /// Generate multiple test data sets
    /// </summary>
    public static List<CustomerData> GenerateMultipleCustomers(int count)
    {
        var customers = new List<CustomerData>();
        for (int i = 0; i < count; i++)
        {
            customers.Add(GenerateValidCustomerData());
        }
        return customers;
    }

    private static string GenerateFirstName()
    {
        var firstNames = new[] { "John", "Jane", "Michael", "Sarah", "David", "Emma", "Robert", "Lisa", "William", "Anna" };
        return firstNames[Random.Next(firstNames.Length)];
    }

    private static string GenerateLastName()
    {
        var lastNames = new[] { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez" };
        return lastNames[Random.Next(lastNames.Length)];
    }

    private static string GenerateValidEmail()
    {
        var domains = new[] { "example.com", "test.com", "mail.com", "email.com" };
        var username = $"user{Random.Next(1000, 9999)}";
        var domain = domains[Random.Next(domains.Length)];
        return $"{username}@{domain}";
    }

    private static string GenerateAddress()
    {
        var streetNumber = Random.Next(1, 999);
        var streetNames = new[] { "Main St", "Oak Ave", "Elm St", "Park Ave", "Maple Dr", "Cedar Ln" };
        var streetName = streetNames[Random.Next(streetNames.Length)];
        return $"{streetNumber} {streetName}";
    }

    private static string GenerateCity()
    {
        var cities = new[] { "New York", "Los Angeles", "Chicago", "Houston", "Phoenix", "Philadelphia", "San Antonio", "San Diego" };
        return cities[Random.Next(cities.Length)];
    }

    private static string GenerateValidZipCode()
    {
        return Random.Next(10000, 99999).ToString();
    }

    private static string GenerateValidPhoneNumber()
    {
        return $"+1-{Random.Next(200, 999)}-{Random.Next(200, 999)}-{Random.Next(1000, 9999)}";
    }

    private static string GenerateValidCreditCard()
    {
        // Generate a valid Luhn algorithm credit card number
        var cardNumber = "4";
        for (int i = 0; i < 14; i++)
        {
            cardNumber += Random.Next(0, 9);
        }
        cardNumber += CalculateLuhnCheckDigit(cardNumber);
        return cardNumber;
    }

    private static int CalculateLuhnCheckDigit(string number)
    {
        int sum = 0;
        bool alternate = true;

        for (int i = number.Length - 1; i >= 0; i--)
        {
            int n = int.Parse(number[i].ToString());

            if (alternate)
            {
                n *= 2;
                if (n > 9)
                {
                    n = (n % 10) + 1;
                }
            }

            sum += n;
            alternate = !alternate;
        }

        return (10 - (sum % 10)) % 10;
    }

    /// <summary>
    /// Generate SQL injection test strings
    /// </summary>
    public static List<string> GetSqlInjectionTestStrings()
    {
        return new List<string>
        {
            "' OR '1'='1",
            "1; DROP TABLE users--",
            "admin'--",
            "' OR 1=1--",
            "<script>alert('XSS')</script>"
        };
    }

    /// <summary>
    /// Generate XSS test strings
    /// </summary>
    public static List<string> GetXssTestStrings()
    {
        return new List<string>
        {
            "<script>alert('XSS')</script>",
            "<img src=x onerror=alert('XSS')>",
            "<svg/onload=alert('XSS')>",
            "javascript:alert('XSS')",
            "<iframe src='javascript:alert(\"XSS\")'>"
        };
    }

    /// <summary>
    /// Generate boundary value test data
    /// </summary>
    public static List<string> GetBoundaryValueTestStrings()
    {
        return new List<string>
        {
            "",                                              // Empty
            "a",                                             // Single character
            new string('a', 255),                            // Max length
            new string('a', 256),                            // Over max length
            "Test",                                          // Normal
            "Test123!@#",                                    // Special characters
            "Тест",                                          // Unicode
            "   Test   ",                                    // Leading/trailing spaces
        };
    }
}

/// <summary>
/// Customer data for testing
/// </summary>
public class CustomerData
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string ZipCode { get; set; } = "";
    public string Phone { get; set; } = "";
    public string CreditCard { get; set; } = "";
}
