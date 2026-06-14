# ModernShop Ecommerce

ModernShop is a complete ASP.NET Core MVC ecommerce demo with a customer storefront, cart, checkout, orders, and a role-protected admin panel. It uses SQLite and automatically creates/seeds the database on first run.

## Stack

- ASP.NET Core MVC / .NET 9
- Entity Framework Core
- SQLite
- ASP.NET Core Identity
- Custom responsive CSS

## Demo Login

Admin:

```text
Email: admin@modernshop.com
Password: Admin@123
```

Customer:

```text
Email: user@modernshop.com
Password: User@123
```

## Run

```bash
dotnet restore
dotnet run
```

Open the local URL printed by the terminal. The SQLite file `modernshop.db` will be created automatically.

## Runtime Note

This project is pinned to .NET 9 runtime patch `9.0.1`. If your machine shows a missing runtime error, either install the missing .NET 9 runtime shown in the terminal or update this value in `ModernShop.csproj` to match your installed runtime:

```xml
<RuntimeFrameworkVersion>9.0.1</RuntimeFrameworkVersion>
```

## Included Features

- User registration and login
- Product catalog with search, category filter, and sorting
- Product details page
- Cart add/update/remove
- Checkout with Cash on Delivery / Demo Payment
- Order confirmation and order history
- Admin dashboard with metrics
- Product CRUD with image URL or uploaded image
- Category CRUD
- Order list, filtering, details, and status update
- Customer list
