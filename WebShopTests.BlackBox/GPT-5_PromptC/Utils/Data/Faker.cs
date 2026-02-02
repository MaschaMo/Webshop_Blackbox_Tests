using System;
using System.Linq;

namespace WebShopTests.BlackBox.GPT5PromptC.Utils.Data
{
    public static class Faker
    {
        private static readonly Random Rng = new Random();
        private static string Pick(params string[] items) => items[Rng.Next(items.Length)];
        private static string Digits(int len) => new string(Enumerable.Range(0, len).Select(_ => (char)('0' + Rng.Next(0, 10))).ToArray());

        public static string FullName() => $"{Pick("Alex","Sam","Taylor","Jordan","Casey","Chris","Riley")} {Pick("Smith","Johnson","Brown","Miller","Davis","Wilson","Moore")}";
        public static string Email()
        {
            var user = $"{Pick("alex","sam","taylor","jordan","casey","chris","riley")}{Digits(3)}";
            var domain = Pick("example.com","test.local","mail.test");
            return $"{user}@{domain}";
        }
        public static string Phone() => $"+1{Digits(10)}";
        public static string Address() => $"{Digits(3)} {Pick("Main St","High St","Broadway","Oak Ave","Maple Rd")}";
        public static string Zip() => Digits(5);
        public static string City() => Pick("Springfield","Fairview","Riverton","Lakeside","Greenville");
        public static string CreditCard()
        {
            var base15 = "411111111111111"; // Visa test pattern
            var checksum = Luhn(base15);
            return base15 + checksum;
        }

        private static int Luhn(string digits)
        {
            int sum = 0; bool alt = true;
            for (int i = digits.Length - 1; i >= 0; i--)
            {
                int n = digits[i] - '0';
                if (alt)
                {
                    n *= 2; if (n > 9) n -= 9;
                }
                sum += n; alt = !alt;
            }
            return (10 - (sum % 10)) % 10;
        }
    }
}
