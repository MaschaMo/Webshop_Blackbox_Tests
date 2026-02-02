using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Playwright;
using Xunit;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.GPT5PromptC.Tests.Accessibility
{
    [Trait("Model", TestCategories.GPT5)]
    public class AccessibilityTests : BaseUiTest
    {
        [Fact(DisplayName = "ARIA labels and alt texts present")]
        public async Task Aria_And_Alt_Present()
        {
            await GoHomeAsync();
            var missingNames = await Page.EvaluateAsync<int>(@"() => {
                const hasName = (el) => {
                    const label = el.getAttribute('aria-label');
                    const labelledby = el.getAttribute('aria-labelledby');
                    const title = el.getAttribute('title');
                    const text = (el.innerText || '').trim();
                    let fromLabelled = '';
                    if (labelledby) {
                        fromLabelled = labelledby.split(/\s+/).map(id => document.getElementById(id)?.innerText?.trim() || '').join(' ').trim();
                    }
                    return (label && label.trim().length > 0) || (fromLabelled && fromLabelled.length > 0) || (title && title.trim().length > 0) || (text && text.length > 0);
                };
                const interactive = Array.from(document.querySelectorAll('button, [role=button], a[href], input, select, textarea'));
                return interactive.filter(el => !hasName(el)).length;
            }");
            missingNames.Should().Be(0, "interactive elements should have accessible names");

            var missingAlt = await Page.EvaluateAsync<int>(@"() => Array.from(document.images)
                .filter(img => !(img.getAttribute('alt') || '').trim())
                .length");
            missingAlt.Should().Be(0, "images should have alt text");
        }

        [Fact(DisplayName = "Keyboard navigation reaches actionable elements")]
        public async Task Keyboard_Navigation_Works()
        {
            await GoHomeAsync();
            await Page.EvaluateAsync("() => { window.__focusCount = 0; document.addEventListener('focusin', () => window.__focusCount++); }");
            for (int i = 0; i < 30; i++)
                await Page.Keyboard.PressAsync("Tab");
            var focusCount = await Page.EvaluateAsync<int>("() => window.__focusCount || 0");
            focusCount.Should().BeGreaterThan(0, "Tab should move focus across elements");
        }
    }
}
