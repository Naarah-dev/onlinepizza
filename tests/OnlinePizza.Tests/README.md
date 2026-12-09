# OnlinePizza.Tests – automated white-box tests (MSTest)

Each test method starts with its test-case ID from `docs/08_Test_Case_Design_BlackBox_WhiteBox.xlsx` (e.g. `WB_PO_09_…` = WB-PO-09).

| Category | What | Needs |
|---|---|---|
| `Unit` | PriceCalculator, Validators, PasswordHasher, WebRules (Order ID, return URL, cart merge, image/price rules), SalesReport | nothing |
| `Integration` | OrderRepository.PlaceOrder / UpdateOrder / GetSales, CatalogRepository.DeleteOrDeactivatePizza | XAMPP MySQL running |

Integration tests use the separate database **`onlinepizza_test`** (App.config). It is dropped and rebuilt from
`database/01_schema.sql` + `02_seed.sql` before every test, so the demo database `onlinepizza` is never changed.

## Run
Visual Studio: **Test ▸ Test Explorer ▸ Run All** (filter by trait `Unit` / `Integration`).
Command line (Developer PowerShell): `dotnet test tests\OnlinePizza.Tests` or `vstest.console OnlinePizza.Tests.dll`.

Record results in the test-case workbook (Status, Executed by, Date, Evidence = Test Explorer screenshot or exported .trx).
Not automated (manual): WB-IM-01 (page keeps the current image when no file is uploaded) and all black-box cases.
