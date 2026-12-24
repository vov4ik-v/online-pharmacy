# Online Pharmacy

Coursework for the course "Software Documentation and Design Patterns", Lviv Polytechnic National University. Variant 5 — "Online Pharmacy".

A web application that simulates a network of pharmacies. Customers browse the catalog, order medicines with courier delivery or pickup from the nearest pharmacy, manage orders, prescriptions and bonuses in their account and receive notifications. The administrator manages orders and their statuses, the catalog, pharmacies and stock, promotions and customer categories.

## Features

### Storefront

- Catalog of medicines, vitamins and medical devices with a category tree, search by name or active ingredient, filters by category, manufacturer, price, prescription and availability, sorting.
- Product page with availability in every pharmacy and the distance from the selected district.
- Cart with prices after promotions and the customer's category discount, delivery cost and bonuses to be earned.
- Checkout with courier delivery (address) or pickup (pharmacy). Pickup reserves the stock in the chosen pharmacy. Prescription medicines require a valid prescription and pickup.
- Loyalty program: bonus card, three customer categories (regular, social, premium) with their own discounts, bonus rates and delivery fees. Bonuses are accrued when an order is completed.
- Account: order history with status history, cancellation, repeat order in one click, saved prescriptions, bonus card and bonus history, back-in-stock subscriptions, reminders for regular medicines.
- Notifications: order status changes, accrued bonuses, new promotions, product back in stock, medication reminders.
- Registration and sign-in.

### Admin panel (`/admin`)

- Orders with search and filters by status, delivery method and pharmacy.
- Order actions: confirm, hand over to courier, mark ready for pickup, complete, cancel. Only the actions allowed in the current status are available.
- Products (medicines, vitamins, medical devices) and the category tree.
- Pharmacies and stock in each pharmacy.
- Promotions on a product or a whole category with a validity period.
- Customers and their loyalty category.

## Tech stack

- **Backend:** C#, .NET 10, ASP.NET Core Web API, Entity Framework Core 10, Npgsql.
- **Database:** PostgreSQL 17 (code-first migrations, check constraints, snake_case naming).
- **Frontend:** React 19, TypeScript, React Router, Vite.
- **Auth:** JWT bearer tokens; passwords are hashed with PBKDF2 (ASP.NET Core Identity password hasher).
- **API docs:** OpenAPI generated from the code, interactive reference in Scalar.
- **Deployment:** Docker Compose (PostgreSQL, API, nginx serving the frontend).
- **Docs:** diagrams in Mermaid.

## Getting started

### With Docker

```
git clone https://github.com/vov4ik-v/online-pharmacy.git
cd online-pharmacy
docker compose up -d --build
```

On the first start the API applies the migrations and seeds the demo data.

| Address | What is there |
|---|---|
| http://localhost:8080 | storefront |
| http://localhost:8080/admin | admin panel |
| http://localhost:5066/scalar | REST API reference (Scalar) |

To start from a clean database (the demo promotions are dated from the moment the database is created):

```
docker compose down -v
docker compose up -d --build
```

### For development

Requirements: .NET 10 SDK, Node.js 20+, Docker.

```
docker compose up -d db
dotnet run --project backend/Pharmacy.Api
```

In another terminal:

```
cd frontend
npm install
npm run dev
```

The API runs on http://localhost:5066 (reference at `/scalar`), the frontend on http://localhost:5173 and proxies `/api` to the API.

## Demo accounts

| Role | Email | Password |
|---|---|---|
| Administrator | admin@pharmacy.ua | Admin12345 |
| Customer (regular) | customer@pharmacy.ua | Customer123 |
| Customer (social) | social@pharmacy.ua | Customer123 |
| Customer (premium) | premium@pharmacy.ua | Customer123 |

The demo data contains 8 pharmacies in Lviv with coordinates, 17 categories (3 root categories and 14 subcategories), 18 manufacturers, 49 products of all three types, stock records for every pharmacy and 2 active promotions.

## Loyalty categories

| Category | Discount | Bonuses | Courier delivery |
|---|---|---|---|
| Regular | none | 3% of the order | 70 UAH, free from 1000 UAH |
| Social | 20% on social programme medicines | 3% of the order | 40 UAH, free from 500 UAH |
| Premium | 5% on everything | 7% of the order | free |

Other rules: courier orders start at 150 UAH, one promotion (the largest) applies to an item, the category discount is applied after the promotion.

## Project structure

```
online-pharmacy/
├── backend/
│   ├── Pharmacy.Domain/           # entities with behaviour: Order and its states, Category, Product, Cart, LoyaltyCard
│   │   ├── Catalog/               # Composite: ICatalogComponent, Category, Product (Medicine, Vitamin, MedicalDevice)
│   │   ├── Orders/                # Order, OrderItem, DeliveryInfo (Prototype); States/ (State)
│   │   └── ...
│   ├── Pharmacy.Application/      # use cases and ports
│   │   ├── Pricing/               # Decorator: price calculators
│   │   ├── Orders/Delivery/       # Strategy: courier and pickup
│   │   ├── Orders/Checkout/       # CheckoutService, CheckoutValidator
│   │   ├── Events/                # Observer: domain event publisher
│   │   ├── Loyalty/               # LoyaltyRules, bonus accrual
│   │   └── Notifications/, Subscriptions/, Reminders/, Admin/, ...
│   ├── Pharmacy.Infrastructure/   # EF Core DbContext, repositories, unit of work, JWT, seeding, background reminders
│   └── Pharmacy.Api/              # controllers, authorization policies, error handling, Program.cs
├── frontend/src/
│   ├── api/                       # API client and types
│   ├── pages/                     # storefront, account and admin pages
│   ├── components/
│   └── auth/, cart/, notifications/, location/
├── docs/                          # requirements and UML diagrams
└── docker-compose.yml
```

The backend follows clean architecture: `Domain` depends on nothing, `Application` depends only on `Domain`, `Infrastructure` and `Api` depend on `Application`. Repository interfaces, the unit of work, the password hasher and the token service are declared in `Application` and implemented in `Infrastructure`.

## Design patterns

Each pattern solves a concrete task of the domain. Class diagrams for every pattern are in [docs/uml/classes.md](docs/uml/classes.md).

| Pattern | Type | Where | Why |
|---|---|---|---|
| Composite | structural | `Domain/Catalog/Category.cs` | Categories form a tree. A parent category shows the products of all its subcategories, and a promotion on a category applies to all nested categories. |
| Decorator | structural | `Application/Pricing/` | The price is a chain: base price → promotion → customer category discount. A new kind of discount is a new decorator. |
| Strategy | behavioural | `Application/Orders/Delivery/` | Courier and pickup differ in fee, delivery time, where the stock comes from and what is stored in the order. |
| State | behavioural | `Domain/Orders/States/` | The allowed actions depend on the order status and delivery method. A forbidden transition is rejected with code 422. |
| Observer | behavioural | `Application/Events/` | After an order changes, independent handlers send notifications and accrue bonuses. Stock and promotion events notify subscribers. |
| Prototype | creational | `Domain/Orders/Order.cs` (`Clone`) | "Repeat order" makes a deep copy of a past order with a new status and puts its items into the cart. |

Other patterns used in the code: Repository and Unit of Work for data access, dependency injection with a single composition root, domain events, DTOs and mappers. The application also follows SOLID and GRASP; examples are in the coursework report.

## REST API

63 endpoints. Public catalog endpoints work without signing in, cart, orders, prescriptions and reminders require the customer role, everything under `/api/admin` requires the administrator role. Errors are returned as Problem Details: 404 for missing resources, 409 for conflicts, 422 for broken business rules.

| Method | Path | Purpose |
|---|---|---|
| POST | `/api/auth/login` | sign in, returns a JWT |
| GET | `/api/products` | search and filter the catalog |
| GET | `/api/products/{id}/availability` | availability in pharmacies |
| GET | `/api/categories` | category tree |
| POST | `/api/cart/items` | add a product to the cart |
| POST | `/api/orders/preview` | price the order before placing it |
| POST | `/api/orders` | place an order |
| POST | `/api/orders/{id}/cancel` | cancel an order |
| POST | `/api/orders/{id}/repeat` | repeat an order |
| GET | `/api/loyalty/me` | bonus card and history |
| POST | `/api/subscriptions` | subscribe to a product coming back in stock |
| GET | `/api/notifications` | notifications |
| GET | `/api/admin/orders` | search orders |
| POST | `/api/admin/orders/{id}/actions` | apply a status action |
| PUT | `/api/admin/pharmacies/{id}/stocks/{productId}` | set stock in a pharmacy |
| POST | `/api/admin/promotions` | create a promotion |

The full list is in the Scalar reference.

## Database

PostgreSQL with 20 tables created by 15 EF Core migrations (`backend/Pharmacy.Infrastructure/Persistence/Migrations`). Products of all three types live in one table with a `product_type` discriminator (TPH). Delivery details are an owned type stored in the `orders` table. Order items keep the product name and price at the moment of purchase. Integrity is enforced by foreign keys, unique indexes and 15 check constraints (non-negative stock, reserve not above stock, valid promotion period, and others).

New migration:

```
dotnet tool restore
dotnet ef migrations add <Name> --project backend/Pharmacy.Infrastructure --startup-project backend/Pharmacy.Api
```

## Documentation

- [docs/specifications/requirements.md](docs/specifications/requirements.md) — technical requirements and domain analysis (variant 5).
- [docs/uml/use-cases.md](docs/uml/use-cases.md) — use case diagram, actors, the list of use cases and the main scenarios.
- [docs/uml/architecture.md](docs/uml/architecture.md) — modules of the system and their dependencies.
- [docs/uml/classes.md](docs/uml/classes.md) — the overall class diagram with patterns and a diagram for every pattern.
- [docs/uml/sequence.md](docs/uml/sequence.md) — sequence diagram of placing an order.
- [docs/uml/states.md](docs/uml/states.md) — order state machine and the side effects of transitions.
- [docs/uml/deployment.md](docs/uml/deployment.md) — deployment with Docker Compose.
- [docs/uml/database.md](docs/uml/database.md) — ER diagram of the database, design decisions and constraints.

Diagrams are written in Mermaid: GitHub renders them on the page, the sources are in the `.mmd` files next to them. In VS Code or Rider use a Mermaid preview extension.
