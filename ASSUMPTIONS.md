# Assumptions

- **Single shared cart**: No user/session; one cart for the whole app.
- **Order snapshot**: Orders store only `TotalPrice` and `Date` (no `OrderItems` table).
- **Stock**: Validated when adding to cart (requested + existing cart ≤ available). Deducted only when an order is created, inside the same transaction as order creation and cart clear.
- **Migrations**: Applied on startup; to run manually use `dotnet ef database update` from `src/ClothingStore.Api`.
- **Seed data**: Idempotent; runs on startup only when the Products table is empty (8–12 sample products).
- **Tests**: Use SQLite in-memory (unique DB per test) for deterministic tests and realistic transaction behavior.
- **Error responses**: RFC 7807 ProblemDetails; no stack traces in production.
