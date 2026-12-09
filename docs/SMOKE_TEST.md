# Smoke test (≈ 15 minutes) – run after setup, record results in the test log

| # | Story | Steps | Expected result |
|---|---|---|---|
| 1 | US-01 | Register a new user with a phone like `0905000000` | Success message, redirected to Login |
| 2 | US-01 | Register again with the same username | “This username is already taken.” |
| 3 | US-02 | Log in with a wrong password | “Invalid username or password.” |
| 4 | US-02/03 | Log in as `customer1` | Homepage lists 8 pizzas with images |
| 5 | US-04 | Menu → choose *Veg* | Only veg pizzas; toppings price table shown |
| 6 | US-05/06 | Open *Pepperoni*, tick *Extra cheese* + *Bacon*, quantity 2 | Price each 194,000 đ, total 388,000 đ |
| 7 | US-06 | Quantity 0 or 21 → Add to cart | Validation message “Quantity must be 1–20.” |
| 8 | US-07 | Add to cart, open Cart, change quantity to 3, Update; remove a line | Line total and subtotal update; empty-cart message when last line removed |
| 9 | US-08 | On a pizza click *Buy now* | Checkout shows only that pizza; cart unchanged |
| 10 | US-09 | Checkout with empty address / phone `123` | Field validation messages |
| 11 | US-10/11 | Place order with *E-wallet (simulated)* | Confirmation with Order ID `#0000xx`, payment “Paid (simulated)” |
| 12 | US-12 | Track order with that ID; then with `#999999` | Status steps shown; unknown ID message |
| 13 | US-13 | Open `/Admin/Pizzas.aspx` while logged out of admin | Redirected to admin login |
| 14 | US-14 | Admin: add pizza with PNG image, Veg, price 99000 | Pizza appears on the menu |
| 15 | US-15 | Admin: edit price; delete *Pepperoni* (has orders) | Price updated; Pepperoni deactivated, not deleted |
| 16 | US-16 | Admin: set the new order to *Out for delivery* | Customer Track page shows the new status |
| 17 | US-17 | Sales report 01/11/2026 – 30/11/2026; then From > To | 3 orders, cancelled order excluded; range error message |
| 18 | US-18/19 | Customer sends feedback; admin opens Feedback | Message listed newest first |
| 19 | US-20 | Change password with wrong current password; then correctly | Error; then success and new password works |
