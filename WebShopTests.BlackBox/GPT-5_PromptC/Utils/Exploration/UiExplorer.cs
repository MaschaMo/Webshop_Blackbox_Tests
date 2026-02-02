using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace WebShopTests.BlackBox.GPT5PromptC.Utils.Exploration
{
    public class UiExplorer
    {
        private readonly IPage _page;
        private readonly HashSet<string> _visited = new(StringComparer.OrdinalIgnoreCase);
        private readonly Uri _origin;

        public UiExplorer(IPage page)
        {
            _page = page;
            _origin = new Uri(page.Url);
        }

        public async Task<HashSet<string>> ExploreAsync(int maxPages = 25)
        {
            var queue = new Queue<string>();
            queue.Enqueue(_page.Url);

            while (queue.Count > 0 && _visited.Count < maxPages)
            {
                var url = queue.Dequeue();
                if (_visited.Contains(url)) continue;
                _visited.Add(url);

                await _page.GotoAsync(url, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });
                await _page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

                foreach (var next in await DiscoverLinksAsync())
                {
                    if (!_visited.Contains(next) && IsSameOrigin(next))
                        queue.Enqueue(next);
                }

                await ClickAllButtonsAsync();
                await SubmitFormsAsync();
                await FollowInPageNavigationAsync();
            }

            return _visited;
        }

        private bool IsSameOrigin(string href)
        {
            if (!Uri.TryCreate(href, UriKind.Absolute, out var u)) return false;
            return u.Scheme == _origin.Scheme && u.Host == _origin.Host && u.Port == _origin.Port;
        }

        private async Task<List<string>> DiscoverLinksAsync()
        {
            var hrefs = await _page.EvaluateAsync<string[]>(@"() => Array.from(document.querySelectorAll('a[href]'))
                .map(a => a.getAttribute('href'))
                .filter(h => !!h)
                .map(h => new URL(h, window.location.href).href)");
            return hrefs.Distinct().ToList();
        }

        private async Task ClickAllButtonsAsync()
        {
            var selectors = new[]
            {
                "button, [role=button]",
                "[onclick]",
                "a[role=button]",
                "input[type=button], input[type=submit]"
            };

            foreach (var sel in selectors)
            {
                var items = _page.Locator(sel);
                var count = await items.CountAsync();
                for (int i = 0; i < count && i < 50; i++)
                {
                    var el = items.Nth(i);
                    try
                    {
                        if (await el.IsVisibleAsync())
                        {
                            await el.ClickAsync(new LocatorClickOptions { Timeout = 5000 });
                            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 10000 });
                        }
                    }
                    catch { /* ignore flaky click */ }
                }
            }
        }

        private async Task SubmitFormsAsync()
        {
            var forms = _page.Locator("form");
            var formCount = await forms.CountAsync();
            for (int i = 0; i < formCount && i < 10; i++)
            {
                var form = forms.Nth(i);
                await FillFormAsync(form, valid: true);
                try
                {
                    await form.EvaluateAsync("f => f.requestSubmit ? f.requestSubmit() : f.submit()");
                    await _page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 10000 });
                }
                catch { }

                await _page.GoBackAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });

                await FillFormAsync(form, valid: false);
                try
                {
                    await form.EvaluateAsync("f => f.requestSubmit ? f.requestSubmit() : f.submit()");
                    await _page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 10000 });
                }
                catch { }
            }
        }

        private async Task FillFormAsync(ILocator form, bool valid)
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

        private async Task FollowInPageNavigationAsync()
        {
            // Click safe navigation links
            var anchors = _page.Locator("a[href]");
            var count = await anchors.CountAsync();
            for (int i = 0; i < count && i < 50; i++)
            {
                var a = anchors.Nth(i);
                var href = await a.GetAttributeAsync("href");
                if (string.IsNullOrWhiteSpace(href)) continue;
                try
                {
                    await a.ClickAsync();
                    await _page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 10000 });
                }
                catch { }
            }
        }
    }
}
