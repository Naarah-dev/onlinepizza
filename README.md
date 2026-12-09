# OnlinePizza – Online Pizza Ordering System (S289)

ASP.NET Web Forms (.NET Framework 4.8) + C# class library + MySQL, as defined in the project charter.
Customer side: register, login, homepage with pizza images, menu (veg / non-veg, ingredients, prices),
pizza details, extra toppings and quantity with live price, cart, Buy Now, checkout, cash on delivery or
simulated online payment, Order ID, order tracking, feedback, change password.
Admin side: login, add / edit / delete pizzas (with image and toppings), view and update orders,
sales report between two dates, customer feedback.

> Online payment is **simulated** (no payment gateway); GPS tracking is out of scope (status tracking by Order ID).

## 1. Requirements (Windows)

| Tool | Notes |
|---|---|
| XAMPP (MySQL/MariaDB) | Start **MySQL** in the XAMPP Control Panel |
| .NET Framework 4.8 | Already part of Windows 10/11 |
| Visual Studio 2022 Community (recommended) **or** .NET SDK + IIS Express | VS Code users: install the .NET SDK and IIS Express |

## 2. Set up the database

PowerShell in the project folder:

```powershell
.\setup-db.ps1
```

Or in phpMyAdmin: *Import* `database/01_schema.sql`, then `database/02_seed.sql`.
If your MySQL `root` has a password, edit the connection string in `src/OnlinePizza.Web/Web.config`.

## 3. Run

**Option A – Visual Studio 2022:** open `OnlinePizza.sln`, right-click *OnlinePizza.Web* → *Set as Startup Project*, press **F5**.
(If asked, restore NuGet packages. Build the solution once so `OnlinePizza.Data.dll` and `MySql.Data.dll` are copied into `src/OnlinePizza.Web/Bin`.)

**Option B – VS Code / command line:**

```powershell
.\run.ps1          # builds the class library, then starts IIS Express on http://localhost:8080/
```

## 4. Demo accounts (from the seed script – change them before real use)

| Role | Username | Password |
|---|---|---|
| Customer | `customer1` | `Customer@123` |
| Administrator | `admin` | `Admin@123` (admin login: `/Admin/Login.aspx`) |

The seed also contains 4 **sample** orders in November 2026 so the sales report can be demonstrated.

## 5. Project structure

```
database/            01_schema.sql (tables, keys, constraints), 02_seed.sql (demo data)
src/OnlinePizza.Data C# class library: models, repositories (parameterized SQL), PBKDF2 password hashing, price rules
src/OnlinePizza.Web  ASP.NET Web Forms site (Web Site model, compiled by IIS on first request)
  App_Code/          session helper, base pages (customer/admin access control), UI formatting
  Admin/             admin pages
  Images/pizzas/     sample pizza illustrations; Images/uploads/ = images uploaded by the admin
  (WebRules.cs in the class library holds Order-ID parsing, safe return URL, cart merge and admin price/image rules)
tests/OnlinePizza.Tests  MSTest project: 49 unit + 26 integration white-box tests (see its README)
docs/                SMOKE_TEST.md – quick end-to-end check
                     08_Test_Case_Design_BlackBox_WhiteBox.xlsx – 178 test cases (102 black box, 76 white box)
```

### Automated tests
1. XAMPP MySQL running (integration tests create and reset their own database `onlinepizza_test`; the demo DB is not touched).
2. Visual Studio: **Build ▸ Build Solution**, then **Test ▸ Test Explorer ▸ Run All Tests**.
3. Record Pass/Fail per test ID in `docs/08_Test_Case_Design_BlackBox_WhiteBox.xlsx` and keep a screenshot or the exported `.trx` as evidence.

## 6. Requirements traceability

| User story | Page(s) |
|---|---|
| US-01 Register | `Register.aspx` |
| US-02 Login / logout | `Login.aspx`, `Logout.aspx` |
| US-03 Homepage with images | `Default.aspx` |
| US-04 Menu by category, ingredients, prices | `Menu.aspx` |
| US-05 Pizza details | `PizzaDetail.aspx` |
| US-06 Extra toppings & quantity | `PizzaDetail.aspx` (live price) |
| US-07 Cart | `PizzaDetail.aspx` (Add to cart), `Cart.aspx` |
| US-08 Buy Now | `PizzaDetail.aspx` → `Checkout.aspx?mode=buynow` |
| US-09 Checkout | `Checkout.aspx` |
| US-10 Payment COD / simulated online | `Checkout.aspx` |
| US-11 Order ID & confirmation | `OrderConfirmation.aspx` |
| US-12 Track order | `TrackOrder.aspx`, `MyOrders.aspx` |
| US-13 Admin login & access control | `Admin/Login.aspx`, `App_Code/PageBases.cs` |
| US-14 Add pizza | `Admin/PizzaEdit.aspx` |
| US-15 View / edit / delete pizza | `Admin/Pizzas.aspx`, `Admin/PizzaEdit.aspx` |
| US-16 View / update orders | `Admin/Orders.aspx`, `Admin/OrderEdit.aspx` |
| US-17 Sales report between two dates | `Admin/SalesReport.aspx` |
| US-18 Write feedback | `Feedback.aspx` |
| US-19 Admin feedback view | `Admin/Feedback.aspx` |
| US-20 Change password | `ChangePassword.aspx` |

## 7. Security notes

- All SQL uses parameters (no string-built SQL).
- Passwords are stored as PBKDF2-SHA256 hashes with a random salt.
- Customer pages require a customer session; `/Admin` pages require an admin session.
- Customers can only view their own orders. Prices are recalculated from the database when an order is placed.
- Output is HTML-encoded; ASP.NET request validation is on.

## 8. Troubleshooting

| Problem | Fix |
|---|---|
| “Unable to connect to any of the specified MySQL hosts” | Start MySQL in XAMPP; check port 3306 and the connection string |
| “Authentication method 'caching_sha2_password' not supported” (MySQL 8) | Use XAMPP MariaDB, or create a user with `mysql_native_password` and put it in Web.config |
| “Could not load file or assembly OnlinePizza.Data” | Build `OnlinePizza.Data` first (`run.ps1` or Build in VS) so the DLLs are copied to `src/OnlinePizza.Web/Bin` |
| Test Explorer shows no tests | Build the solution once (NuGet restores MSTest), then click Run All |
| Integration tests fail with “Unable to connect” | Start MySQL in XAMPP; the tests use `Server=localhost;Uid=root;Pwd=;` from `tests/OnlinePizza.Tests/App.config` |
| Uploaded images do not save | Make sure `src/OnlinePizza.Web/Images/uploads` exists and is writable |

## 9. Authorship

Source code drafted with the help of an AI assistant (Claude, Anthropic) and reviewed, built and tested by the team –
see the Declaration of AI Assistance in the final report.
