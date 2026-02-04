# Workflow Coverage (GPT-5 Tests)

Scope: Only test files under WebShopTests.BlackBox/GPT-5_PromptC/Tests.
Note: The folder WebShopTests.BlackBox/ClaudeHaiku4.5_no_MCP was not found.

## Summary
- Authentication Login: Not found
- Authentication Logout: Not found
- Registration: Not found
- Product Search: Not found
- Open Shopping Cart: Covered
- Add to Cart: Covered
- Remove from Cart: Not found
- Checkout/Purchase Process: Covered
- Positive Journeys: Covered
- Negative Journeys: Covered

## Evidence
- Open Shopping Cart: Typical flow navigates to cart and instantiates `CartPage`.
  - File: WebShopTests.BlackBox/GPT-5_PromptC/Tests/Flows/TypicalEcommerceFlowTests.cs
- Add to Cart: Adds first product to cart and adds from product page.
  - File: WebShopTests.BlackBox/GPT-5_PromptC/Tests/Flows/TypicalEcommerceFlowTests.cs
- Checkout/Purchase Process: Uses `CheckoutPage`, fills forms, submits.
  - File: WebShopTests.BlackBox/GPT-5_PromptC/Tests/Flows/TypicalEcommerceFlowTests.cs
- Positive Journeys: Valid form submission in typical flow; forms filled with valid data.
  - Files:
    - WebShopTests.BlackBox/GPT-5_PromptC/Tests/Flows/TypicalEcommerceFlowTests.cs
    - WebShopTests.BlackBox/GPT-5_PromptC/Tests/Exploratory/FormTests.cs
- Negative Journeys: Invalid form submission in typical flow; forms filled with invalid data.
  - Files:
    - WebShopTests.BlackBox/GPT-5_PromptC/Tests/Flows/TypicalEcommerceFlowTests.cs
    - WebShopTests.BlackBox/GPT-5_PromptC/Tests/Exploratory/FormTests.cs

## Notes
- No explicit tests for authentication (login/logout) or registration were found.
- No explicit product search test was found.
- No test covering removal from cart was found.
