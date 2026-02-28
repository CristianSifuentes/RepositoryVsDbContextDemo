
# Repository Pattern vs Direct DbContext — .NET 8 Demo

## Run Instructions

1. Install .NET 8 SDK
2. Navigate to src/Api
3. Run:

dotnet restore
dotnet run

SQLite DB will be created automatically.

## Endpoints

POST /products?name=Phone&price=500
GET /products/active
GET /products/expensive
POST /products/bulk-increase

## Concepts Demonstrated

- Clean Architecture boundaries
- Meaningful repository (not generic)
- EF Core compiled queries
- Direct DbContext usage
- Bulk operations (ExecuteUpdateAsync)
- Projection optimization
- Domain invariants
