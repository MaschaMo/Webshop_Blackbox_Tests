# TypicalEcommerceFlowTests

- User Story: As a shopper, I want to search for a product, add it to my cart, and proceed to checkout so I can purchase it quickly.
- Preconditions: Webshop is running at http://localhost:5253/webshop.html. At least one product is available. Cart/checkout UI is accessible.
- Test Steps:
  1. Load homepage and capture initial screenshot.
  2. Use search field (semantic selectors) to filter for "Laptop".
  3. Click the first visible "In den Warenkorb" button.
  4. Open the cart and verify at least one item is present.
  5. Attempt checkout via common labels ("Zur Kasse"/"Checkout").
- Expected Results: Cart displays the added items. If the checkout button exists, a confirmation or order summary appears.
- Usability Criterion: Effectiveness (task completion), Efficiency (steps/time), Satisfaction (feedback/screenshots).
- Metrics: Initial page load time (ms), time between add-to-cart and cart visibility.

## Visualizations
- User Journey Map: Home → Search → Product List → Add to Cart → Cart → Checkout
- Screenshot Documentation: home_loaded, search_laptop_results, added_to_cart, cart_open_with_items, checkout_page_loaded
