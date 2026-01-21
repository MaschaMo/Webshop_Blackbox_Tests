using System.Threading.Tasks;
using WebShopTests.BlackBox.Gemini_2._5_no_MCP.Helpers;
using WebShopTests.BlackBox.Gemini_2._5_no_MCP.PageObjects;
using Xunit;
using Microsoft.Playwright;
using FluentAssertions;
using WebShopTests.BlackBox;

namespace WebShopTests.BlackBox.Gemini_2._5_no_MCP.Tests
{
    /// <summary>
    /// Tests for form validation on the checkout page.
    /// </summary>
    [Trait("Model", TestCategories.Gemini25)]
    public class FormValidationTests : IClassFixture<PlaywrightFixture>
    {
        private readonly PlaywrightFixture _fixture;
        private const string BaseUrl = "http://localhost:5253/";

        public FormValidationTests(PlaywrightFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task SubmitEmptyForm_ShouldShowErrors()
        {
            try
            {
                var checkoutPage = new CheckoutPageModel(_fixture.Page!, BaseUrl);
                await checkoutPage.NavigateAsync("checkout.html");

                await checkoutPage.SubmitOrderAsync();

                var errorMessage = checkoutPage.ErrorMessage;
                await errorMessage.IsVisibleAsync();
                (await errorMessage.TextContentAsync()).Should().Contain("Please fill out all fields");
            }
            catch (System.Exception)
            {
                await _fixture.TakeScreenshotOnFailure(nameof(SubmitEmptyForm_ShouldShowErrors));
                throw;
            }
        }

        [Theory]
        [InlineData("invalid-email", "123 Test St", "Testville", "12345", "USA", "Please enter a valid email")]
        [InlineData("test@example.com", "", "Testville", "12345", "USA", "Please fill out all fields")]
        public async Task SubmitFormWithInvalidData_ShouldShowSpecificErrors(string email, string address, string city, string zip, string country, string expectedError)
        {
            try
            {
                var checkoutPage = new CheckoutPageModel(_fixture.Page!, BaseUrl);
                await checkoutPage.NavigateAsync("checkout.html");

                await checkoutPage.FillShippingForm("Test User", email, address, city, zip, country);
                await checkoutPage.FillPaymentForm("1234567812345678", "12/25", "123");
                await checkoutPage.SubmitOrderAsync();

                var errorMessage = checkoutPage.ErrorMessage;
                await errorMessage.IsVisibleAsync();
                (await errorMessage.TextContentAsync()).Should().Contain(expectedError);
            }
            catch (System.Exception)
            {
                await _fixture.TakeScreenshotOnFailure(nameof(SubmitFormWithInvalidData_ShouldShowSpecificErrors));
                throw;
            }
        }
    }
}
