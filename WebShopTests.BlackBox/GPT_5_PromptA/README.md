# GPT-5 Prompt A: Usability Test Suite (Playwright C# + xUnit)

This folder contains GPT-5-labeled blackbox usability tests for the Webshop at http://localhost:5253/webshop.html. Tests are tagged with `[Trait("Model", TestCategories.GPT5)]` to enable model-based filtering.

## Coverage Overview
- Positive Journeys: Search → Add to Cart → Cart → (Checkout if available)
- Negative Scenarios: Invalid email, missing required fields on registration
- Exploratory Scenarios: Back navigation after cart operations, refresh-resilience

## Heuristics
- Effectiveness: End-to-end task completion checks
- Efficiency: Lightweight timing measurements for load and interactions
- Error Tolerance: Validation messages and recovery behaviors
- Consistency: Stable controls across navigation flows
- Satisfaction: Screenshots captured at key moments

## Files
- `Gpt5BaseTest.cs`: Playwright lifecycle + helpers
- `TypicalEcommerceFlowTests.cs`: Positive journeys
- `FormValidationTests.cs`: Validation and error handling
- `ExploratoryNavigationTests.cs`: Back/refresh behaviors
- `docs/*.md`: Per-test documentation

## Running
Use dotnet + Playwright:

```
dotnet build
pwsh bin/Debug/net9.0/playwright.ps1 install
dotnet test -l "trx;LogFileName=test-results.trx"
```

Artifacts (screenshots) are stored under `bin/Debug/net9.0/test-results/screenshots/GPT_5_PromptA/`.
