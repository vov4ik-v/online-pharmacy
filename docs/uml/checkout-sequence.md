# Sequence: placing an order

`POST /api/orders` from the checkout page. The whole order is created in one transaction: if any step fails, nothing is saved. The event is published only after the commit, so no notification is sent for an order that was not saved.

```mermaid
sequenceDiagram
  autonumber
  actor C as Customer
  participant UI as React SPA
  participant API as OrdersController
  participant S as CheckoutService
  participant UoW as IUnitOfWork
  participant D as DeliveryStrategyResolver
  participant P as PricingService
  participant V as CheckoutValidator
  participant INV as InventoryService
  participant R as IOrderRepository
  participant E as IDomainEventPublisher
  participant H as Event handlers

  C->>UI: Confirm order
  UI->>API: POST /api/orders (delivery, payment, prescription)
  API->>S: PlaceOrderAsync(userId, command)
  S->>UoW: BeginTransactionAsync()
  S->>S: load cart and loyalty card
  S->>D: Resolve(method)
  D-->>S: courier or pickup strategy
  S->>P: CalculateAsync(lines, category)
  Note over P: Base → Promotion → Loyalty decorators
  P-->>S: PriceBreakdown
  S->>V: ValidateAsync(context)
  V-->>S: issues
  alt there are issues
    S-->>API: CheckoutValidationException
    API-->>UI: 422 Problem Details with issues
  else no issues
    S->>S: Order.Create(...), ApplyCharges(fee, bonuses), AttachPayment()
    S->>INV: ReserveForPickupAsync(order)
    S->>R: AddAsync(order)
    S->>UoW: SaveChangesAsync()
    S->>S: cart.Clear()
    S->>UoW: SaveChangesAsync(), CommitAsync()
    S->>E: PublishAsync(OrderStatusChangedEvent: New)
    E->>H: HandleAsync(event)
    H-->>E: notification saved
    S-->>API: OrderDto
    API-->>UI: 201 Created + Location
    UI-->>C: order page
  end
```
