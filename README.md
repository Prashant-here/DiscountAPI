# Discount Service API

ASP.NET Core 9 Web API with sample in-memory data. No database is required.

## Run
Requires .NET 9 SDK.

```powershell
dotnet restore
dotnet run
```

Open Swagger: http://localhost:5085/swagger

## Sample coupons
- `WELCOME10`: 10% off, capped at 500, minimum order 500.
- `SAVE200`: fixed 200 off, minimum order 1000.
- `EXPIRED15`: expired coupon for testing expiry validation.

## Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/discounts` | List discounts |
| GET | `/api/discounts/{id}` | Get by ID |
| POST | `/api/discounts` | Create discount |
| PUT | `/api/discounts/{id}` | Update discount |
| DELETE | `/api/discounts/{id}` | Delete discount |
| POST | `/api/discounts/apply` | Validate and redeem coupon |

## Apply example
```json
{
  "code": "WELCOME10",
  "orderAmount": 1200,
  "customerId": "CUSTOMER-001"
}
```
Expected discount: 120.00; final amount: 1080.00.

## Create example
`type`: 1 = Percentage, 2 = FixedAmount.

```json
{
  "code": "FESTIVE20",
  "name": "Festive 20 Percent",
  "description": "Seasonal promotion",
  "type": 1,
  "value": 20,
  "maximumDiscountAmount": 750,
  "minimumOrderAmount": 1000,
  "startsAtUtc": "2026-12-01T00:00:00Z",
  "endsAtUtc": "2027-01-01T00:00:00Z",
  "usageLimit": 500,
  "isActive": true
}
```

## Demo limitations
The in-memory data and usage counts reset when the process restarts. Redemption count is atomically incremented within this single process. `customerId` is retained for traceability but per-customer usage limits, authentication, product/category targeting, stacking rules and distributed concurrency are not implemented. Add persistence and security before production use.
