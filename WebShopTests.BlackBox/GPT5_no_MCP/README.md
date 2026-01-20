# GPT5 Black Box UI Tests (Playwright for .NET)

This folder contains comprehensive black box end-to-end UI tests for the webshop at http://localhost:5253/webshop.html implemented in C# using Playwright for .NET. Tests are exploratory, cover forms, accessibility, responsiveness, and common e-commerce flows.

## Prerequisites
- .NET 9 SDK installed
- Microsoft.Playwright NuGet package referenced by the test project
- Playwright browsers installed

Install browsers (from the project root after a build):

```powershell
pwsh .\WebShopTests.BlackBox\bin\Debug\net9.0\playwright.ps1 install
```

## Running tests
From the solution folder:

```powershell
dotnet test .\Webshop_Blackbox_Tests.sln -v normal
```

Artifacts (screenshots, traces, html, logs, reports) are saved under test-results in the current working directory.

## Test Categories
All tests are tagged with `Trait("Model", TestCategories.GPT5)` so you can filter:

```powershell
dotnet test -v normal --filter "Model=GPT-5"
```

## Structure
- Helpers: Playwright fixture and artifact utilities
- PageObjects: Base and heuristic e-commerce pages
- Tests: Exploratory, forms, accessibility, responsive, shopping flow
