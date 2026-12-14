# Architecture

The backend is a modular monolith built with clean architecture. The code of every layer is split into feature modules (Catalog, Carts, Orders, Pricing, Loyalty, Notifications, Reminders, Subscriptions, Prescriptions, Pharmacies, Inventory, Admin, Auth).

## Components

The arrows point from the caller to the callee. The pattern used in a module is written next to it.

```mermaid
flowchart LR
  spa[React SPA: storefront and admin panel] --> api

  subgraph apiLayer[Pharmacy.Api]
    api[Controllers]
    errors[AppExceptionHandler: Problem Details]
    root[Program.cs: composition root]
  end

  subgraph app[Pharmacy.Application]
    checkout[CheckoutService]
    lifecycle[OrderLifecycleService]
    repeat[RepeatOrderService]
    pricing[PricingService — Decorator]
    delivery[DeliveryStrategyResolver — Strategy]
    validator[CheckoutValidator]
    events[InProcessDomainEventPublisher — Observer]
    handlers[Event handlers: notifications, bonuses, back in stock, promotions]
    ports[[Ports: repositories, IUnitOfWork, IPasswordHasher, ITokenService]]
  end

  subgraph domain[Pharmacy.Domain]
    order[Order — State, Prototype]
    catalog[Category / Product — Composite]
    other[Cart, LoyaltyCard, Stock, Prescription, Notification]
  end

  subgraph infra[Pharmacy.Infrastructure]
    db[PharmacyDbContext, repositories, UnitOfWork]
    auth[JwtTokenService, IdentityPasswordHasher]
    worker[ReminderWorker]
  end

  api --> checkout & lifecycle & repeat
  checkout --> pricing & delivery & validator & events & ports
  lifecycle --> events & ports
  repeat --> ports
  events --> handlers
  pricing --> catalog
  checkout --> order
  lifecycle --> order
  repeat --> order
  db -. implements .-> ports
  auth -. implements .-> ports
  db --> pg[(PostgreSQL)]
  worker --> reminders[ReminderProcessor → NotificationSender]
```

- **Pharmacy.Domain** depends on nothing. Entities have behaviour: `Order` changes its status only through its states and copies itself for a repeat order, `Category` works with its subtree.
- **Pharmacy.Application** depends only on the domain. It holds the use cases and declares the ports (interfaces) to the outside world.
- **Pharmacy.Infrastructure** implements the ports: EF Core and PostgreSQL, JWT, password hashing, the background reminder worker.
- **Pharmacy.Api** receives HTTP requests, checks the authorization policies (`Customer`, `Admin`), turns exceptions into Problem Details and wires the dependencies in `Program.cs`.

## Deployment

```mermaid
flowchart LR
  browser[Customer / administrator browser]

  subgraph docker[Docker Compose]
    web[web: nginx<br/>static React build<br/>port 8080]
    api[api: ASP.NET Core<br/>port 5066 → 8080]
    db[(db: PostgreSQL 17<br/>port 5432<br/>volume pgdata)]
  end

  browser -- "HTTP: pages" --> web
  web -- "/api/* proxy" --> api
  browser -. "Scalar /scalar" .-> api
  api -- "Npgsql / EF Core" --> db
```

- `web` serves the built frontend and proxies `/api/` to the API container.
- `api` applies the migrations and seeds the demo data on start (`Database__InitializeOnStartup`).
- `db` keeps the data in the `pgdata` volume. `docker compose down -v` removes it.
