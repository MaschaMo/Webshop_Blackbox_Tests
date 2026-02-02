using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Playwright;
using WebShopTests.BlackBox.GPT5PromptC.Utils.Exploration;
using Xunit;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.GPT5PromptC.Tests.Exploratory
{
    [Trait("Model", TestCategories.GPT5)]
    public class FormTests : BaseUiTest
    {
        [Fact(DisplayName = "Fill Forms With Valid And Invalid Data")]
        public async Task Fill_Forms_With_Valid_And_Invalid_Data()
        {
            await GoHomeAsync();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var queue = new Queue<string>();
            queue.Enqueue(Page.Url);

            int pages = 0;
            while (queue.Count > 0 && pages < 25)
            {
                var url = queue.Dequeue();
                if (!visited.Add(url)) continue;

                await Page.GotoAsync(url, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle, Timeout = 60000 });
                pages++;

                var forms = Page.Locator("form");
                var formCount = await forms.CountAsync();
                for (int i = 0; i < formCount && i < 10; i++)
                {
                    var form = forms.Nth(i);
                    await FormHelper.FillFormAsync(form, valid: true);
                    try { await form.EvaluateAsync("f => f.requestSubmit ? f.requestSubmit() : f.submit()"); } catch { }
                    await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

                    await Page.GoBackAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });

                    await FormHelper.FillFormAsync(form, valid: false);
                    try { await form.EvaluateAsync("f => f.requestSubmit ? f.requestSubmit() : f.submit()"); } catch { }
                    await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                }

                var links = await Page.EvaluateAsync<string[]>(@"() => Array.from(document.querySelectorAll('a[href]'))
                    .slice(0, 30)
                    .map(a => new URL(a.getAttribute('href'), window.location.href).href)");
                foreach (var link in links)
                {
                    try
                    {
                        var u = new Uri(link);
                        var cur = new Uri(url);
                        if (u.Host == cur.Host && u.Scheme == cur.Scheme && u.Port == cur.Port)
                            queue.Enqueue(link);
                    }
                    catch { }
                }
            }

            Assert.NotEmpty(visited);
        }
    }
}
