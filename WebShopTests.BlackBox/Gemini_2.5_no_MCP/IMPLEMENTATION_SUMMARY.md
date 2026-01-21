# Implementation Summary

This document provides a high-level summary of the technical implementation of the test suite.

## Core Design Principles

-   **Maintainability:** The Page Object Model (POM) is used to decouple test logic from UI specifics. This makes the tests more robust against UI changes and easier to read and maintain.
-   **Reusability:** A shared `PlaywrightFixture` (using Xunit's `IClassFixture`) manages the lifecycle of the Playwright browser instance, ensuring that resources are set up once per test class and properly disposed of.
-   **Clarity:** Tests are named descriptively to reflect their intent. Assertions are made using `FluentAssertions` to create readable and expressive checks.
-   **Debugging:** On test failure, screenshots and Playwright traces are automatically captured, providing rich context for diagnosing issues.

## Key Components

### 1. PlaywrightFixture (`Helpers/PlaywrightFixture.cs`)

-   **Purpose:** Manages the setup and teardown of `IPlaywright`, `IBrowser`, `IBrowserContext`, and `IPage` objects.
-   **Lifecycle:** `InitializeAsync` is called once before any tests in a class run, and `DisposeAsync` is called after all tests in the class have completed.
-   **Features:**
    -   Launches a Chromium browser instance.
    -   Creates a new browser context and page for test isolation.
    -   Enables tracing to capture detailed execution data.
    -   Includes a `TakeScreenshotOnFailure` method, which is called in the `catch` block of test methods.

### 2. Page Object Models (`PageObjects/`)

-   **`BasePage.cs`:** An abstract base class that provides the `IPage` instance and a common `NavigateAsync` method.
-   **`HomePageModel.cs`:** Encapsulates locators and actions for the home page, such as finding products and adding them to the cart.
-   **`CartPageModel.cs`:** Models the shopping cart page, providing methods to check item counts and proceed to checkout.
-   **`CheckoutPageModel.cs`:** Represents the checkout page, with methods for filling out shipping/payment forms and submitting the order.

### 3. Test Classes (`Tests/`)

-   **`ExploratoryTests.cs`:** Contains tests that dynamically discover and interact with page elements, simulating an unstructured exploration of the site.
-   **`ShoppingFlowTests.cs`:** An end-to-end test that validates the primary user journey of purchasing a product.
-   **`FormValidationTests.cs`:** Focuses on the checkout form, testing both negative (empty/invalid data) and positive scenarios.
-   **`AccessibilityTests.cs`:** Performs basic checks to ensure the site adheres to accessibility best practices (e.g., alt text for images).
-   **`ResponsiveTests.cs`:** Verifies that the page layout is rendered correctly across different viewport sizes, simulating various devices.

### 4. Test Categories

-   All tests are categorized using Xunit's `[Trait]` attribute: `[Trait("Model", TestCategories.Gemini25)]`.
-   This allows for targeted test execution based on the model that generated the code, as defined in `TestCategories.cs`.
