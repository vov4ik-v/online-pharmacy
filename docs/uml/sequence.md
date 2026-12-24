# Діаграма послідовності: оформлення замовлення

Шлях запиту `POST /api/orders` від клієнта до бази даних і підписників подій. Діаграма показує, як під час оформлення взаємодіють патерни Strategy, Decorator і Observer.

```mermaid
sequenceDiagram
  autonumber
  actor C as Клієнт
  participant API as OrdersController
  participant S as CheckoutService
  participant D as DeliveryStrategyResolver
  participant P as PricingService
  participant V as CheckoutValidator
  participant R as Repositories / UnitOfWork
  participant E as IDomainEventPublisher
  C->>API: POST /api/orders
  API->>S: PlaceOrderAsync(userId, command)
  S->>R: BeginTransaction, кошик, картка
  S->>D: Resolve(method)
  D-->>S: стратегія доставки
  S->>P: CalculateAsync(lines, category)
  Note over P: Base → Promotion → Loyalty
  P-->>S: PriceBreakdown
  S->>V: ValidateAsync(context)
  V-->>S: проблеми
  alt є проблеми
    S-->>API: CheckoutValidationException
    API-->>C: 422 Problem Details
  else перевірку пройдено
    S->>S: Order.Create, ApplyCharges, AttachPayment
    S->>R: резерв залишків, Add(order), очистити кошик, Commit
    S->>E: OrderStatusChangedEvent (New)
    E-->>C: сповіщення
    S-->>API: OrderDto
    API-->>C: 201 Created
  end
```

- **OrdersController** (`backend/Pharmacy.Api/Controllers`) лише приймає HTTP-запит і передає команду в `CheckoutService`.
- **CheckoutService** (`backend/Pharmacy.Application/Orders/Checkout`) відкриває транзакцію, отримує кошик і бонусну картку клієнта.
- **DeliveryStrategyResolver** повертає стратегію доставки для обраного способу: кур'єр або самовивіз (Strategy).
- **PricingService** рахує ціну ланцюжком декораторів: базова ціна → акція → знижка категорії клієнта (Decorator).
- **CheckoutValidator** перевіряє залишки, ліміти (до 10 одиниць товару, мінімум 150 грн для кур'єра, максимум 50 000 грн) і рецепти. Якщо є проблеми, клієнт отримує відповідь 422 з переліком причин.
- Якщо перевірку пройдено, сервіс створює `Order`, для самовивозу резервує залишки, очищує кошик і підтверджує транзакцію.
- Після підтвердження транзакції публікується `OrderStatusChangedEvent`, і обробник створює сповіщення клієнту (Observer).

Джерело схеми — [`sequence.mmd`](sequence.mmd); GitHub показує її прямо на цій сторінці.
