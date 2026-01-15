namespace WebShopTests.BlackBox.ClaudeSonnet45NoMCP.Helpers;

/// <summary>
/// Generates realistic test data for forms and user inputs
/// </summary>
public static class TestDataGenerator
{
    private static readonly Random Random = new();

    // Sample data arrays
    private static readonly string[] FirstNames = 
    {
        "John", "Jane", "Michael", "Sarah", "David", "Emily", 
        "Robert", "Lisa", "William", "Mary", "James", "Jennifer"
    };

    private static readonly string[] LastNames = 
    {
        "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia",
        "Miller", "Davis", "Rodriguez", "Martinez", "Hernandez", "Lopez"
    };

    private static readonly string[] Streets = 
    {
        "Main Street", "Oak Avenue", "Maple Drive", "Cedar Lane", 
        "Pine Road", "Elm Street", "Washington Boulevard", "Park Avenue"
    };

    private static readonly string[] Cities = 
    {
        "New York", "Los Angeles", "Chicago", "Houston", "Phoenix",
        "Philadelphia", "San Antonio", "San Diego", "Dallas", "San Jose"
    };

    private static readonly string[] States = 
    {
        "NY", "CA", "IL", "TX", "AZ", "PA", "FL", "OH", "NC", "MI"
    };

    /// <summary>
    /// Generate random first name
    /// </summary>
    public static string GenerateFirstName()
    {
        return FirstNames[Random.Next(FirstNames.Length)];
    }

    /// <summary>
    /// Generate random last name
    /// </summary>
    public static string GenerateLastName()
    {
        return LastNames[Random.Next(LastNames.Length)];
    }

    /// <summary>
    /// Generate random full name
    /// </summary>
    public static string GenerateFullName()
    {
        return $"{GenerateFirstName()} {GenerateLastName()}";
    }

    /// <summary>
    /// Generate unique email address
    /// </summary>
    public static string GenerateEmail()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var firstName = GenerateFirstName().ToLower();
        return $"test_{firstName}_{timestamp}@example.com";
    }

    /// <summary>
    /// Generate valid phone number
    /// </summary>
    public static string GeneratePhoneNumber()
    {
        return $"555-{Random.Next(100, 999):D3}-{Random.Next(1000, 9999):D4}";
    }

    /// <summary>
    /// Generate random address
    /// </summary>
    public static string GenerateAddress()
    {
        var number = Random.Next(100, 9999);
        var street = Streets[Random.Next(Streets.Length)];
        return $"{number} {street}";
    }

    /// <summary>
    /// Generate random city
    /// </summary>
    public static string GenerateCity()
    {
        return Cities[Random.Next(Cities.Length)];
    }

    /// <summary>
    /// Generate random state code
    /// </summary>
    public static string GenerateState()
    {
        return States[Random.Next(States.Length)];
    }

    /// <summary>
    /// Generate random ZIP code
    /// </summary>
    public static string GenerateZipCode()
    {
        return Random.Next(10000, 99999).ToString();
    }

    /// <summary>
    /// Generate test credit card number (Visa test card)
    /// </summary>
    public static string GenerateTestCardNumber()
    {
        return "4111111111111111"; // Standard test Visa card
    }

    /// <summary>
    /// Generate alternative test credit card numbers
    /// </summary>
    public static string GenerateAlternativeCardNumber(int variant = 0)
    {
        var testCards = new[]
        {
            "4111111111111111", // Visa
            "5555555555554444", // Mastercard
            "378282246310005",  // American Express
            "6011111111111117"  // Discover
        };
        
        return testCards[variant % testCards.Length];
    }

    /// <summary>
    /// Generate future expiry date (MM/YY format)
    /// </summary>
    public static string GenerateExpiryDate()
    {
        var month = Random.Next(1, 13);
        var year = DateTime.Now.Year + Random.Next(1, 5); // 1-5 years in future
        return $"{month:D2}/{year.ToString().Substring(2)}";
    }

    /// <summary>
    /// Generate CVV code
    /// </summary>
    public static string GenerateCVV()
    {
        return Random.Next(100, 999).ToString();
    }

    /// <summary>
    /// Generate invalid email addresses for testing
    /// </summary>
    public static string[] GetInvalidEmails()
    {
        return new[]
        {
            "invalid",
            "invalid@",
            "@invalid.com",
            "invalid@.com",
            "invalid..test@example.com",
            "invalid@example",
            "invalid @example.com",
            "invalid@exam ple.com"
        };
    }

    /// <summary>
    /// Generate invalid phone numbers for testing
    /// </summary>
    public static string[] GetInvalidPhoneNumbers()
    {
        return new[]
        {
            "123",
            "abcdefg",
            "123-abc-defg",
            "000-000-0000",
            "111-111-1111"
        };
    }

    /// <summary>
    /// Generate search terms for testing
    /// </summary>
    public static string[] GetSearchTerms()
    {
        return new[]
        {
            "laptop",
            "phone",
            "headphones",
            "camera",
            "watch",
            "tablet",
            "speaker",
            "keyboard",
            "mouse",
            "monitor"
        };
    }

    /// <summary>
    /// Generate XSS test strings
    /// </summary>
    public static string[] GetXSSTestStrings()
    {
        return new[]
        {
            "<script>alert('XSS')</script>",
            "<img src=x onerror=alert('XSS')>",
            "javascript:alert('XSS')",
            "<svg/onload=alert('XSS')>",
            "'; DROP TABLE users; --"
        };
    }

    /// <summary>
    /// Generate boundary value test data for quantities
    /// </summary>
    public static int[] GetQuantityBoundaryValues()
    {
        return new[] { 0, 1, 2, 10, 99, 100, 999, 1000, -1, -10 };
    }

    /// <summary>
    /// Generate complete random user data
    /// </summary>
    public static UserTestData GenerateUserData()
    {
        return new UserTestData
        {
            FirstName = GenerateFirstName(),
            LastName = GenerateLastName(),
            Email = GenerateEmail(),
            Phone = GeneratePhoneNumber(),
            Address = GenerateAddress(),
            City = GenerateCity(),
            State = GenerateState(),
            ZipCode = GenerateZipCode(),
            CardNumber = GenerateTestCardNumber(),
            CardName = $"{GenerateFirstName()} {GenerateLastName()}",
            ExpiryDate = GenerateExpiryDate(),
            CVV = GenerateCVV()
        };
    }
}

/// <summary>
/// Complete user test data
/// </summary>
public class UserTestData
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string ZipCode { get; set; } = "";
    public string CardNumber { get; set; } = "";
    public string CardName { get; set; } = "";
    public string ExpiryDate { get; set; } = "";
    public string CVV { get; set; } = "";
    
    public string FullName => $"{FirstName} {LastName}";
    public string FullAddress => $"{Address}, {City}, {State} {ZipCode}";
}
