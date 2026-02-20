# Clothing Store Web API

A portfolio-ready ASP.NET Core Web API for a small clothing shop: products (with category and stock), a shared cart with stock validation, and orders created from the cart with atomic stock deduction. No authentication; single shared cart.

---

## Features

- **Products**: CRUD-style (list + create). Each product has name, price, category, optional description, and stock quantity.
- **Cart**: Add items by product ID and quantity. Validates product exists and available stock (cart + new quantity ≤ stock). Same product added twice increases quantity.
- **Orders**: Create order from current cart. Validates stock at checkout; deducts stock, creates order, and clears cart in a **single transaction**. If any item has insufficient stock, nothing is changed (400 with clear message).
- **API quality**: RFC 7807 ProblemDetails for errors, DataAnnotations validation, global exception handling (no stack traces in production), Swagger/OpenAPI.
- **Data**: EF Core + SQLite, migrations, optional idempotent seed (8–12 sample products when DB is empty).

---

## Tech stack

| Area | Technology |
|------|------------|
| Runtime | .NET 8 (LTS) |
| API | ASP.NET Core Web API (controllers) |
| Data | Entity Framework Core 8 + SQLite |
| Docs | Swagger/OpenAPI |
| Tests | xUnit, FluentAssertions, EF Core SQLite in-memory |

---

## Solution structure

```
ClothingStore.sln
src/ClothingStore.Api/
  Controllers/    Product, Cart, Order (HTTP only, call services)
  Data/           StoreDbContext, SeedData
  Dtos/           Request/response contracts (ProductCreateRequest, ProductResponse, etc.)
  Infrastructure/ ProblemDetailsHelper, ExceptionHandlingMiddleware
  Migrations/     EF Core migrations
  Models/         Product, CartItem, Order (entities)
  Services/       IProductService, ICartService, IOrderService + implementations
tests/ClothingStore.Tests/
  Service and validation tests (SQLite in-memory)
```

---

## Setup

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- (Optional) [EF Core CLI](https://learn.microsoft.com/ef/core/cli/dotnet) for migrations

### Restore and build

```bash
cd c:\Users\savov\Desktop\NewClothingStore
dotnet restore
dotnet build
```

### Database and migrations

Migrations are applied automatically on startup (`Program.cs`). To run migrations manually (e.g. from CI):

Install the EF Core global tool (once):

```bash
dotnet tool install --global dotnet-ef
```

Apply migrations from the API project:

```bash
cd src/ClothingStore.Api
dotnet ef database update
```

To add a new migration after model changes:

```bash
cd src/ClothingStore.Api
dotnet ef migrations add YourMigrationName
dotnet ef database update
```

To start from a clean database (delete `clothingstore.db` if present, then):

```bash
cd src/ClothingStore.Api
dotnet ef database update
```

---

## How to run

```bash
cd src/ClothingStore.Api
dotnet run
```

Then open **Swagger UI** at `https://localhost:7xxx/swagger` or `http://localhost:5131/swagger` (see console for the exact URL).

---

## Swagger usage and sample workflow

1. **Add product** – `POST /api/products` with body e.g. `{ "name": "Blue T-Shirt", "price": 19.99, "category": "Men", "description": "Cotton", "stockQuantity": 10 }`.
2. **List products** – `GET /api/products`.
3. **Add to cart** – `POST /api/cart/items` with `{ "productId": 1, "quantity": 2 }`.
4. **View cart** – `GET /api/cart`.
5. **Create order** – `POST /api/orders` (no body). Stock is deducted and cart cleared.
6. **List orders** – `GET /api/orders`.

If the cart is empty or any item has insufficient stock at checkout, `POST /api/orders` returns **400** with a ProblemDetails message and no changes are made.

---

## Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | List all products |
| POST | `/api/products` | Create product (body: name, price, category, description?, stockQuantity) |
| POST | `/api/cart/items` | Add item to cart (body: productId, quantity). Validates stock. |
| GET | `/api/cart` | Get cart (items with productId, productName, unitPrice, quantity, lineTotal, cartTotal) |
| POST | `/api/orders` | Create order from cart (transaction: deduct stock, create order, clear cart) |
| GET | `/api/orders` | List all orders (newest first) |

### Example payloads

**POST /api/products**

```json
{
  "name": "Classic White T-Shirt",
  "price": 24.99,
  "category": "Men",
  "description": "Comfortable cotton tee.",
  "stockQuantity": 50
}
```

**POST /api/cart/items**

```json
{ "productId": 1, "quantity": 2 }
```

**GET /api/cart** (response)

```json
{
  "items": [
    {
      "productId": 1,
      "productName": "Classic White T-Shirt",
      "unitPrice": 24.99,
      "quantity": 2,
      "lineTotal": 49.98
    }
  ],
  "cartTotal": 49.98
}
```

**POST /api/orders** (response 201)

```json
{ "id": 1, "totalPrice": 49.98, "date": "2025-02-19T20:00:00Z" }
```

Errors return **application/problem+json** (RFC 7807) with `title`, `detail`, and `status`.

---

## Design notes

- **Services**: Business logic (validation, stock checks, transactions) lives in services; controllers only handle HTTP and delegate. This keeps the API testable and easy to extend.
- **DTOs**: Controllers never expose EF entities. Request/response DTOs (e.g. `ProductCreateRequest`, `ProductResponse`, `OrderResponse`) keep the API contract stable and avoid over-posting or serialization issues.
- **ProblemDetails**: All validation and business errors use RFC 7807 ProblemDetails so clients get a consistent structure and status codes (400, 404, etc.).
- **Transactions**: Order creation runs in a single database transaction: stock deduction, order insert, and cart clear succeed or fail together. If any cart line has insufficient stock at checkout, the transaction is rolled back and no data is changed.

---

## How to test

```bash
cd c:\Users\savov\Desktop\NewClothingStore
dotnet test
```

Tests use **EF Core SQLite in-memory** for realistic transaction behavior. They cover:

- Product validation (name, category, price, stock).
- Cart: add item (including merging quantity for same product), reject invalid product ID, reject when quantity would exceed stock.
- Orders: empty cart → 400; insufficient stock at checkout → 400 and no stock/order/cart changes; successful order → correct total, stock deducted, cart cleared; transaction rollback when one item has insufficient stock.

---

## Badges (placeholders)

You can add badges to the top of the README, for example:

```markdown
![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet)
![License](https://img.shields.io/badge/license-MIT-blue)
```

---

## License

MIT (or your chosen license).
