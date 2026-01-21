using Microsoft.Playwright;
using System.Threading.Tasks;

namespace WebShopTests.BlackBox.Gemini_2._5_no_MCP.PageObjects
{
    /// <summary>
    /// Base class for all Page Object Models.
    /// Provides the IPage instance and common navigation logic.
    /// </summary>
    public abstract class BasePage
    {
        protected readonly IPage _page;
        protected readonly string _baseUrl;

        protected BasePage(IPage page, string baseUrl)
        {
            _page = page;
            _baseUrl = baseUrl;
        }

        public virtual async Task NavigateAsync(string path = "")
        {
            var finalUrl = _baseUrl;
            if (!string.IsNullOrEmpty(path))
            {
                finalUrl = new System.Uri(new System.Uri(_baseUrl), path).ToString();
            }
            await _page.GotoAsync(finalUrl);
        }
    }
}
