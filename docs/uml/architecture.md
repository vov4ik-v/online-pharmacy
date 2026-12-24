# Архітектура системи

Схема модулів мережі інтернет-аптек і залежностей між ними: стрілка веде від того, хто викликає, до того, кого викликають.
Біля модулів, де застосовано патерн GoF, вказано його назву.

```mermaid
flowchart LR
  ui[Веб-інтерфейс: сайт і адмін-панель, React] --> api[REST API / ASP.NET Core controllers]
  api --> auth[AuthService: JWT і ролі]
  api --> checkout[CheckoutService: оформлення]
  api --> lifecycle[OrderLifecycleService: статуси]
  api --> repeat[RepeatOrderService: повтор замовлення]
  api --> catalog[CatalogService: каталог і фільтри]
  api --> admin[Адмін-сервіси: товари, аптеки, акції, клієнти]

  checkout --> validator[CheckoutValidator: залишки, ліміти, рецепти]
  checkout --> pricing[Ціна товарів — Decorator]
  checkout --> delivery[Спосіб доставки — Strategy]
  checkout --> order[Order]
  lifecycle --> order
  order --> states[Життєвий цикл — State]
  repeat --> clone[Order.Clone — Prototype]
  catalog --> tree[Category / Product — Composite]
  pricing --> tree
  checkout --> events[DomainEventPublisher — Observer]
  lifecycle --> events
  admin --> events

  events --> notifications[Сповіщення: статус, бонуси, акції]
  events --> loyalty[BonusAccrualHandler: бонуси]
  events --> backinstock[BackInStockNotificationHandler: поява товару]
  checkout --> inventory[InventoryService: резерв і списання залишків]
  lifecycle --> inventory

  worker[ReminderWorker: нагадування] --> notifications

  auth --> repos[Repositories / UnitOfWork]
  checkout --> repos
  lifecycle --> repos
  repeat --> repos
  catalog --> repos
  admin --> repos
  notifications --> repos
  loyalty --> repos
  backinstock --> repos
  inventory --> repos
  repos --> db[(PostgreSQL)]
```

- **Веб-інтерфейс** (`frontend/src`) звертається лише до REST API; адмін-панель доступна за маршрутом `/admin` тільки ролі «Адміністратор».
- **REST API** (`backend/Pharmacy.Api/Controllers`) перевіряє JWT-токен і політики доступу (`Customer`, `Admin`), передає запити сервісам і перетворює винятки на відповіді Problem Details (`AppExceptionHandler`). Залежності з'єднуються в `Program.cs`.
- **CheckoutService** (`backend/Pharmacy.Application/Orders`) — одна точка входу для оформлення: перевіряє замовлення (`CheckoutValidator`), рахує ціну ланцюжком декораторів (Decorator), додає доставку (Strategy), створює `Order` і публікує подію.
- **OrderLifecycleService** змінює статус замовлення лише через його стани (State), записує історію переходів, резервує або списує залишки через `InventoryService` і публікує подію про зміну статусу.
- **RepeatOrderService** робить копію минулого замовлення (`Order.Clone()`, Prototype) і кладе її товари в кошик.
- **Каталог** (`backend/Pharmacy.Domain/Catalog`) — дерево категорій (Composite): фільтр за категорією й акції на категорію охоплюють усі підкатегорії.
- **DomainEventPublisher** (`backend/Pharmacy.Application/Events`) розсилає події обробникам: сповіщення, нарахування бонусів, поява товару в наявності. Обробник підписується реєстрацією в DI-контейнері, тож новий обробник додається без змін у логіці замовлення.
- **ReminderWorker** (`backend/Pharmacy.Infrastructure`) — фонова служба, яка за розкладом створює нагадування про регулярні препарати.
- **Repositories / UnitOfWork** (`backend/Pharmacy.Infrastructure/Persistence`) — єдине місце роботи з базою через EF Core. Шар Application знає лише їхні інтерфейси (порти), тож домен і сервіси не залежать від PostgreSQL.

Шари бекенду за Clean Architecture: `Pharmacy.Domain` ні від чого не залежить → `Pharmacy.Application` залежить лише від домену → `Pharmacy.Infrastructure` і `Pharmacy.Api` реалізують і використовують порти.

Джерело схеми — [`architecture.mmd`](architecture.mmd); GitHub показує її прямо на цій сторінці.
