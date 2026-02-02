# GPT-5 Prompt C - Playwright .NET Black-Box Tests

This suite provides black-box, explorative end-to-end UI tests for the webshop at `http://localhost:5253/webshop.html` using Playwright for .NET (xUnit), organized via Page Object Model.

- Test framework: xUnit + `Microsoft.Playwright.Xunit`
- Language: C# (net9.0)
- Category tag: `[Trait("Model", TestCategories.GPT5)]`
- Artifacts: `test-results/gpt5_promptc/` (traces, screenshots)

## Structure
- Pages/: Page Objects (Home, Product List, Product, Cart, Checkout)
- Utils/:
  - Exploration/: `UiExplorer` (clickable discovery + BFS navigation), `FormHelper` (valid/invalid form fill)
  - Data/: `Faker` (synthetic inputs)
  - Assertions/: helper assertions
- Tests/:
  - BaseUiTest.cs: Sets up tracing, screenshots, helpers
  - Exploratory/: clickable and form exploration
  - Accessibility/: ARIA/alt and keyboard checks
  - Responsive/: multi-viewport checks
  - Flows/: typical e-commerce flow

## Running
Ensure Playwright is installed for .NET and the app is running locally.

```powershell
# From solution root
cd .\WebShopTests.BlackBox

# Install/ensure browsers
pwsh bin\Debug\net9.0\playwright.ps1 install

# Run tests
dotnet test -c Debug --filter "Model=GPT-5"
```

## Notes
- Tests are black-box: they rely on common selectors and heuristics to discover interactive elements, handle navigation, and fill forms.
- Traces and full-page screenshots are saved for each test under `test-results/gpt5_promptc/`.
- The exploratory crawler limits breadth to avoid infinite loops and stays within the same origin.
- Accessibility checks validate basic accessible naming and `alt` attributes, plus keyboard tab navigation.
- Responsive checks ensure no horizontal overflow for common viewport sizes.
