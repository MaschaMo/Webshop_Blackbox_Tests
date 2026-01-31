# GPT-5 Workflow Coverage

This document outlines the coverage of specified user workflows by the tests in the `GPT5_no_MCP` folder.

## Covered Workflows

| Workflow | Covered in Test File |
| :--- | :--- |
| **Add to Cart** | `ShoppingFlowTests.cs` |
| **Open Shopping Cart** | `ShoppingFlowTests.cs` |
| **Checkout/Purchase Process** | `ShoppingFlowTests.cs` |
| **Positive Journeys** | `ShoppingFlowTests.cs` |
| **Negative Journeys** | `FormValidationTests.cs` |
| **positiv Journeys** | `ShoppingFlowTests.cs` |
| **negativ Journeys** | `FormValidationTests.cs` |

## Uncovered Workflows

The following workflows are not explicitly covered by the existing tests:

*   **Authentication Login**
*   **Authentication Logout**
*   **Registration**
*   **Product Search**
*   **Remove from Cart**
