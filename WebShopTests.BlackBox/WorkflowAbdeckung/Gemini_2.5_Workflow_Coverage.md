# Gemini 2.5 Workflow Coverage

This document outlines the coverage of specified workflows in the tests located in the `Gemini_2.5_no_MCP` folder.

| Workflow Task | Covered | Test File(s) | Notes |
| :--- | :---: | :--- | :--- |
| **Authentication Login** | ❌ | - | No tests for user login. |
| **Authentication Logout** | ❌ | - | No tests for user logout. |
| **Registration** | ❌ | - | No tests for user registration. |
| **Product Search** | ⚠️ | `ExploratoryTests.cs` | Partially covered. The test `DiscoverAndClickAllLinksAndButtons` navigates through product links. |
| **Open Shopping Cart** | ✅ | `ShoppingFlowTests.cs` | Covered in `CompleteShoppingFlow_PositiveCase`. |
| **Add to Cart** | ✅ | `ShoppingFlowTests.cs` | Covered in `CompleteShoppingFlow_PositiveCase`. |
| **Remove from Cart** | ❌ | - | No tests for removing items from the cart. |
| **Checkout/Purchase Process** | ✅ | `ShoppingFlowTests.cs`, `FormValidationTests.cs`, `ExploratoryTests.cs` | The full positive flow is tested, along with form validation for negative cases. |
| **Positive Journeys** | ✅ | `ShoppingFlowTests.cs` | `CompleteShoppingFlow_PositiveCase` represents a positive user journey. |
| **Negative Journeys** | ✅ | `FormValidationTests.cs` | Tests for submitting empty and invalid forms represent negative journeys. |
| **positiv Journeys** | ✅ | `ShoppingFlowTests.cs` | Same as "Positive Journeys". |
| **negativ Journeys** | ✅ | `FormValidationTests.cs` | Same as "Negative Journeys". |

**Legend:**
- ✅: Covered
- ⚠️: Partially Covered
- ❌: Not Covered
