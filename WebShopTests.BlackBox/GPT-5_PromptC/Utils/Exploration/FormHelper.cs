using System.Threading.Tasks;
using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5PromptC.Utils.Exploration
{
    public static class FormHelper
    {
        public static async Task FillFormAsync(ILocator form, bool valid)
        {
            var inputs = form.Locator("input, textarea, select");
            var count = await inputs.CountAsync();
            for (int i = 0; i < count; i++)
            {
                var el = inputs.Nth(i);
                var type = (await el.GetAttributeAsync("type"))?.ToLowerInvariant() ?? "";
                var name = (await el.GetAttributeAsync("name"))?.ToLowerInvariant() ?? "";
                var placeholder = (await el.GetAttributeAsync("placeholder"))?.ToLowerInvariant() ?? "";
                var key = name + " " + placeholder;

                if (type == "hidden" || type == "submit" || type == "button") continue;

                try
                {
                    if (type == "checkbox" || type == "radio")
                    {
                        await el.CheckAsync(new LocatorCheckOptions { Force = true });
                        continue;
                    }
                    string value = GuessValue(key, type, valid);
                    await el.FillAsync(value);
                }
                catch { }
            }
        }

        private static string GuessValue(string key, string type, bool valid)
        {
            key = key ?? string.Empty;
            if (type == "email" || key.Contains("email")) return valid ? Utils.Data.Faker.Email() : "invalid-email";
            if (type == "tel" || key.Contains("phone") || key.Contains("tel")) return valid ? Utils.Data.Faker.Phone() : "abc";
            if (key.Contains("name")) return valid ? Utils.Data.Faker.FullName() : " ";
            if (key.Contains("address")) return valid ? Utils.Data.Faker.Address() : "?";
            if (key.Contains("zip") || key.Contains("postal")) return valid ? Utils.Data.Faker.Zip() : "zzzzz";
            if (key.Contains("city")) return valid ? Utils.Data.Faker.City() : " ";
            if (key.Contains("card") || key.Contains("cc")) return valid ? Utils.Data.Faker.CreditCard() : "1234";
            if (type == "number") return valid ? "1" : "-1";
            return valid ? "test" : string.Empty;
        }
    }
}
