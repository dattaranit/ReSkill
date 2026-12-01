# ReSkillAPI

A small .NET 10 controller-based product API backed by SQLite and EF Core.

The Angular 18 and Bootstrap storefront is in [Frontend](Frontend/README.md).

## Run

```powershell
dotnet run --project Api
```

Swagger UI is available at `/swagger`. On first start, the app runs `Api/Data/database.sql` and creates `Api/Data/store.db` from scratch with 5 categories and 100 products.

## Run with Docker Compose

From the repository root, start the API and Angular frontend together:

```powershell
docker compose up --build
```

Open the frontend at `http://localhost:4200` and Swagger at `http://localhost:5022/swagger`. The SQLite database is stored in the named `store-data` volume and is initialized from `Api/Data/database.sql` the first time it starts. The local Admin account is `admin` / `Admin@12345`.

## Endpoints

- `GET /products?page=1&pageSize=10&sortBy=name&sortOrder=asc` — list products with pagination and sorting
- Optional `categoryId` filters the paged results. `page` defaults to 1, `pageSize` to 10 (maximum 100), `sortBy` to `productId`, and `sortOrder` to `asc`. Sort fields: `productId`, `name`, `price`, `stock`, `categoryId`; order: `asc` or `desc`.
- `GET /products/{id}` — get one product
- `POST /products` — create a product
- `PUT /products/{id}` — update a product (include `ProductId` in the JSON body)
- `DELETE /products/{id}` — delete a product
- `GET /inventory` — list stock for all products (public)
- `GET /inventory/{productId}` — get stock for one product (public)
- `PUT /inventory/{productId}` — set available stock (Admin; body: `{ "availableStock": 12 }`)
- `GET /categories` — list categories with their products
- `GET /categories/{id}` — get one category
- `POST /categories` — create a category
- `PUT /categories/{id}` — update a category (include `CategoryId` in the JSON body)
- `DELETE /categories/{id}` — delete a category

Products have `ProductId`, `Name`, `Description`, `Price` (decimal), `Stock`, and `CategoryId` fields. Categories have `CategoryId`, `Name`, and a product collection.

Public product and inventory reads use a 15-second in-memory output cache. Product and stock changes evict the related cache entries.

Inventory quantities are stored in `Product.Stock` and managed through `IInventoryRepository`, which can read or set a product's available stock. Setting stock below zero is rejected. Sale processing and out-of-stock purchase prevention are not implemented.

## Authentication and authorization

`POST /auth/login` accepts an Admin username and password and returns a one-hour JWT. Local Development has a demo account configured in `appsettings.Development.json`:

```json
{ "username": "admin", "password": "Admin@12345" }
```

Product GET endpoints are public. Product POST/PUT/DELETE and all category endpoints require the Admin role. Send the token as `Authorization: Bearer <accessToken>`; Swagger has an **Authorize** button for protected operations.

The Development credentials and signing key are for local use only. Outside Development, configure these environment variables before starting the API:

```powershell
$env:Authentication__AdminUsername = "your-admin-name"
$env:Authentication__AdminPassword = "your-strong-password"
$env:Authentication__SigningKey = "a-random-secret-at-least-32-characters-long"
```

Keep production credentials out of source control and serve the API over HTTPS.

## Database-first workflow

The SQLite schema and sample rows are defined in `Api/Data/database.sql`; `StoreDbContext` and the entity classes were scaffolded from that existing schema. To regenerate the EF Core mappings after changing the schema, run these commands from the repository root:

```powershell
dotnet tool restore
dotnet tool run dotnet-ef dbcontext scaffold "Data Source=Data/store.db" Microsoft.EntityFrameworkCore.Sqlite --project Api/Api.csproj --startup-project Api/Api.csproj --output-dir Models --context-dir Data --context StoreDbContext --no-onconfiguring --force
```

The database file is seeded only when it does not exist. To recreate it from the SQL source, stop the API, remove `Api/Data/store.db`, and run the API again.
