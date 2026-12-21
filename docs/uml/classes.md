# Class diagrams

The overall diagram shows the main domain classes, the classes of the GoF patterns and the services that use them. Pattern colours (the same as in the report):

| Colour | Pattern |
|---|---|
| turquoise `#c5f0ec` | Composite |
| violet `#e0d4f7` | Decorator |
| olive `#e6edcf` | Strategy |
| blue-green `#cde8f0` | State |
| green `#c3e6c3` | Observer |
| yellow `#fff1b8` | Prototype |

Classes without a pattern (domain entities, services, repository interfaces) are light grey.

## Overall diagram

```mermaid
classDiagram
  direction LR
  class User
  class Cart
  class CartItem
  class LoyaltyCard
  class BonusTransaction
  class PharmacyStore
  class Stock
  class Manufacturer
  class Promotion
  class Prescription
  class Payment
  class OrderStatusChange
  class Notification
  class Medicine
  class Vitamin
  class MedicalDevice

  User "1" --> "1" Cart
  User "1" --> "1" LoyaltyCard
  LoyaltyCard "1" *-- "*" BonusTransaction
  Cart "1" *-- "*" CartItem
  CartItem --> Product
  User "1" --> "*" Prescription
  User "1" --> "*" Notification
  PharmacyStore "1" *-- "*" Stock
  Stock --> Product
  Product --> Manufacturer
  Promotion ..> Product : on product
  Promotion ..> Category : or category

  class ICatalogComponent { <<interface>> }
  ICatalogComponent <|.. Category
  ICatalogComponent <|.. Product
  Category "1" o-- "*" Category : children
  Category "1" o-- "*" Product
  Product <|-- Medicine
  Product <|-- Vitamin
  Product <|-- MedicalDevice

  class IPrototype~T~ { <<interface>> }
  IPrototype <|.. Order
  IPrototype <|.. OrderItem
  IPrototype <|.. DeliveryInfo
  Order --> User : customer
  Order "1" *-- "1..*" OrderItem
  Order "1" *-- "1" DeliveryInfo
  Order "1" *-- "0..1" Payment
  Order "1" *-- "*" OrderStatusChange : history
  Order --> Prescription
  OrderItem --> Product
  RepeatOrderService ..> Order : Clone()

  class OrderState { <<abstract>> }
  Order ..> OrderState : State
  OrderStates o-- OrderState
  OrderState <|-- NewState
  OrderState <|-- ConfirmedState
  OrderState <|-- ShippedState
  OrderState <|-- ReadyForPickupState
  OrderState <|-- CompletedState
  OrderState <|-- CancelledState

  class IPriceCalculator { <<interface>> }
  class PriceCalculatorDecorator { <<abstract>> }
  IPriceCalculator <|.. BasePriceCalculator
  IPriceCalculator <|.. PriceCalculatorDecorator
  PriceCalculatorDecorator o-- IPriceCalculator : inner
  PriceCalculatorDecorator <|-- PromotionPriceDecorator
  PriceCalculatorDecorator <|-- LoyaltyDiscountDecorator
  PricingService ..> IPriceCalculator : builds chain
  PricingService ..> Category : GetSubtreeIds()

  class IDeliveryStrategy { <<interface>> }
  IDeliveryStrategy <|.. CourierDeliveryStrategy
  IDeliveryStrategy <|.. PickupDeliveryStrategy
  DeliveryStrategyResolver o-- IDeliveryStrategy

  class IDomainEventPublisher { <<interface>> }
  class IDomainEventHandler~T~ { <<interface>> }
  IDomainEventPublisher <|.. InProcessDomainEventPublisher
  InProcessDomainEventPublisher ..> IDomainEventHandler : notifies
  IDomainEventHandler <|.. OrderStatusNotificationHandler
  IDomainEventHandler <|.. BonusAccrualHandler
  IDomainEventHandler <|.. BonusAccruedNotificationHandler
  IDomainEventHandler <|.. BackInStockNotificationHandler
  IDomainEventHandler <|.. PromotionStartedNotificationHandler
  BonusAccrualHandler ..> LoyaltyCard : Accrue()

  class IOrderRepository { <<interface>> }
  class IUnitOfWork { <<interface>> }
  CheckoutService --> PricingService
  CheckoutService --> DeliveryStrategyResolver
  CheckoutService --> IDomainEventPublisher
  CheckoutService --> IOrderRepository
  CheckoutService --> IUnitOfWork
  CheckoutService ..> Order : Create()
  OrderLifecycleService --> IOrderRepository
  OrderLifecycleService --> IDomainEventPublisher
  OrderLifecycleService ..> Order : Apply(action)
  style ICatalogComponent fill:#c5f0ec,stroke:#0b7285,stroke-width:1.5px,color:#1b1b1b
  style Category fill:#c5f0ec,stroke:#0b7285,stroke-width:1.5px,color:#1b1b1b
  style Product fill:#c5f0ec,stroke:#0b7285,stroke-width:1.5px,color:#1b1b1b
  style IPriceCalculator fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b
  style BasePriceCalculator fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b
  style PriceCalculatorDecorator fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b
  style PromotionPriceDecorator fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b
  style LoyaltyDiscountDecorator fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b
  style PricingService fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b
  style IDeliveryStrategy fill:#e6edcf,stroke:#5c7a1f,stroke-width:1.5px,color:#1b1b1b
  style CourierDeliveryStrategy fill:#e6edcf,stroke:#5c7a1f,stroke-width:1.5px,color:#1b1b1b
  style PickupDeliveryStrategy fill:#e6edcf,stroke:#5c7a1f,stroke-width:1.5px,color:#1b1b1b
  style DeliveryStrategyResolver fill:#e6edcf,stroke:#5c7a1f,stroke-width:1.5px,color:#1b1b1b
  style OrderState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style NewState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style ConfirmedState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style ShippedState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style ReadyForPickupState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style CompletedState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style CancelledState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style OrderStates fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style IDomainEventPublisher fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style InProcessDomainEventPublisher fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style IDomainEventHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style OrderStatusNotificationHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style BonusAccrualHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style BonusAccruedNotificationHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style BackInStockNotificationHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style PromotionStartedNotificationHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style IPrototype fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b
  style Order fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b
  style OrderItem fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b
  style DeliveryInfo fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b
  style RepeatOrderService fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b
  style CheckoutService fill:#ffffff,stroke:#868e96,stroke-width:1.5px,color:#1b1b1b
  style OrderLifecycleService fill:#ffffff,stroke:#868e96,stroke-width:1.5px,color:#1b1b1b
  style IOrderRepository fill:#ffffff,stroke:#868e96,stroke-width:1.5px,color:#1b1b1b
  style IUnitOfWork fill:#ffffff,stroke:#868e96,stroke-width:1.5px,color:#1b1b1b
  style BonusTransaction fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style Cart fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style CartItem fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style LoyaltyCard fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style Manufacturer fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style MedicalDevice fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style Medicine fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style Notification fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style OrderStatusChange fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style Payment fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style PharmacyStore fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style Prescription fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style Promotion fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style Stock fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style User fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style Vitamin fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
```

The patterns meet in placing and processing an order: Decorator prices the cart (a category promotion covers subcategories thanks to Composite), Strategy adds the delivery, State controls the status transitions, Observer sends notifications and accrues bonuses after each transition, Prototype creates a new order from a past one.

## Patterns in detail

### Composite

`backend/Pharmacy.Domain/Catalog/`. Categories form a tree. `Category` is the container and `Product` is the leaf; both implement `ICatalogComponent`. `GetSubtreeIds()` gives the category and all its descendants: the catalog filter and the promotions use it, so a parent category shows and discounts the products of all subcategories. The safe variant is used: `AddChild` exists only in `Category`.

```mermaid
classDiagram
  direction TB
  class ICatalogComponent {
    <<interface>>
    +Name string
    +CountProducts() int
    +GetProducts() IEnumerable~Product~
  }
  class Category {
    +Name string
    +ParentId int?
    +Children List~Category~
    +Products List~Product~
    +AddChild(child Category)
    +CountProducts() int
    +GetProducts() IEnumerable~Product~
    +GetSubtreeIds() IEnumerable~int~
  }
  class Product {
    <<abstract>>
    +Name string
    +Price decimal
    +RequiresPrescription bool
    +IsSocial bool
    +CountProducts() int
    +GetProducts() IEnumerable~Product~
  }
  ICatalogComponent <|.. Category
  ICatalogComponent <|.. Product
  Category "1" o-- "*" Category : children
  Category "1" o-- "*" Product
  Product <|-- Medicine
  Product <|-- Vitamin
  Product <|-- MedicalDevice
  style ICatalogComponent fill:#c5f0ec,stroke:#0b7285,stroke-width:1.5px,color:#1b1b1b
  style Category fill:#c5f0ec,stroke:#0b7285,stroke-width:1.5px,color:#1b1b1b
  style Product fill:#c5f0ec,stroke:#0b7285,stroke-width:1.5px,color:#1b1b1b
  style MedicalDevice fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style Medicine fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
  style Vitamin fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
```

### Decorator

`backend/Pharmacy.Application/Pricing/`. The price of the cart lines is calculated by a chain: `BasePriceCalculator` (price × quantity) → `PromotionPriceDecorator` (the largest active promotion on the product or its category) → `LoyaltyDiscountDecorator` (the customer category discount from `LoyaltyRules`). `PricingService.CalculateAsync` builds the chain. Example: Nurofen 98.00 → 88.20 after a 10% promotion → 83.79 for a premium customer.

```mermaid
classDiagram
  direction TB
  class IPriceCalculator {
    <<interface>>
    +Calculate(lines) PriceBreakdown
  }
  class BasePriceCalculator {
    +Calculate(lines) PriceBreakdown
  }
  class PriceCalculatorDecorator {
    <<abstract>>
    -inner IPriceCalculator
    +Calculate(lines) PriceBreakdown
  }
  class PromotionPriceDecorator {
    -promotions IReadOnlyList~ActivePromotion~
    +Calculate(lines) PriceBreakdown
  }
  class LoyaltyDiscountDecorator {
    -rule LoyaltyRule
    +Calculate(lines) PriceBreakdown
  }
  class PricingService {
    +CalculateAsync(request) PriceBreakdown
    +GetActivePromotionsAsync() IReadOnlyList~ActivePromotion~
  }
  IPriceCalculator <|.. BasePriceCalculator
  IPriceCalculator <|.. PriceCalculatorDecorator
  PriceCalculatorDecorator o-- IPriceCalculator : inner
  PriceCalculatorDecorator <|-- PromotionPriceDecorator
  PriceCalculatorDecorator <|-- LoyaltyDiscountDecorator
  PricingService ..> IPriceCalculator : builds chain
  style IPriceCalculator fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b
  style BasePriceCalculator fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b
  style PriceCalculatorDecorator fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b
  style PromotionPriceDecorator fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b
  style LoyaltyDiscountDecorator fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b
  style PricingService fill:#e0d4f7,stroke:#5f3dc4,stroke-width:1.5px,color:#1b1b1b

```

### Strategy

`backend/Pharmacy.Application/Orders/Delivery/`. The delivery method decides the fee, the expected time, the available quantity (courier: the whole network, pickup: the chosen pharmacy) and the delivery data stored in the order. Both strategies are registered in the DI container, `DeliveryStrategyResolver` receives them as a list and returns the one for the `DeliveryMethod`. A new method (for example, post) is a new class and one registration line.

```mermaid
classDiagram
  direction TB
  class IDeliveryStrategy {
    <<interface>>
    +Method DeliveryMethod
    +DisplayName string
    +CalculateFee(goodsTotal, loyalty) decimal
    +Estimate(now) DeliveryEstimate
    +GetAvailableQuantity(product, pharmacyId) int
    +CreateDeliveryInfoAsync(request) DeliveryInfo
  }
  class CourierDeliveryStrategy
  class PickupDeliveryStrategy
  class DeliveryStrategyResolver {
    -strategies Dictionary~DeliveryMethod, IDeliveryStrategy~
    +All IReadOnlyCollection~IDeliveryStrategy~
    +Resolve(method) IDeliveryStrategy
  }
  IDeliveryStrategy <|.. CourierDeliveryStrategy
  IDeliveryStrategy <|.. PickupDeliveryStrategy
  DeliveryStrategyResolver o-- IDeliveryStrategy
  CheckoutService --> DeliveryStrategyResolver
  CheckoutValidator ..> IDeliveryStrategy
  style IDeliveryStrategy fill:#e6edcf,stroke:#5c7a1f,stroke-width:1.5px,color:#1b1b1b
  style CourierDeliveryStrategy fill:#e6edcf,stroke:#5c7a1f,stroke-width:1.5px,color:#1b1b1b
  style PickupDeliveryStrategy fill:#e6edcf,stroke:#5c7a1f,stroke-width:1.5px,color:#1b1b1b
  style DeliveryStrategyResolver fill:#e6edcf,stroke:#5c7a1f,stroke-width:1.5px,color:#1b1b1b
  style DeliveryInfo fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b
  style CheckoutService fill:#ffffff,stroke:#868e96,stroke-width:1.5px,color:#1b1b1b
  style CheckoutValidator fill:#f8f9fa,stroke:#495057,stroke-width:1.2px,color:#1b1b1b
```

### State

`backend/Pharmacy.Domain/Orders/States/`. `OrderState` declares every action and by default rejects it with `DomainException`. Each concrete state overrides only the allowed actions and moves the order on through the internal `Order.MoveTo`, which writes the status history. `AvailableActions` gives the admin panel the list of buttons. The order changes status only through its methods, so a forbidden transition is impossible.

```mermaid
classDiagram
  direction TB
  class Order {
    +Status OrderStatus
    +State OrderState
    +AvailableActions IReadOnlyList~OrderAction~
    +Confirm(actorUserId)
    +Ship(actorUserId)
    +MarkReadyForPickup(actorUserId)
    +Complete(actorUserId)
    +Cancel(actorUserId, reason, byCustomer)
    +Apply(action, actorUserId, comment)
    ~MoveTo(status)
  }
  class OrderState {
    <<abstract>>
    +Status OrderStatus
    +IsFinal bool
    +CustomerCanCancel bool
    +AvailableActions(order) IReadOnlyList~OrderAction~
    +Confirm(order)
    +Ship(order)
    +MarkReadyForPickup(order)
    +Complete(order)
    +Cancel(order)
    #Deny(order, action)
  }
  class OrderStates {
    +For(status) OrderState
    +DisplayName(status) string
  }
  Order ..> OrderState : delegates
  OrderStates o-- OrderState
  OrderState <|-- NewState
  OrderState <|-- ConfirmedState
  OrderState <|-- ShippedState
  OrderState <|-- ReadyForPickupState
  OrderState <|-- CompletedState
  OrderState <|-- CancelledState
  style OrderState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style NewState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style ConfirmedState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style ShippedState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style ReadyForPickupState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style CompletedState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style CancelledState fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style OrderStates fill:#cde8f0,stroke:#0c6e8a,stroke-width:1.5px,color:#1b1b1b
  style Order fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b

```

### Observer

`backend/Pharmacy.Application/Events/`. Domain events record facts: `OrderStatusChangedEvent`, `BonusAccruedEvent`, `ProductBackInStockEvent`, `PromotionStartedEvent`. `InProcessDomainEventPublisher` asks the DI container for all handlers of an event and calls them one by one; a failing handler is logged and does not stop the others. A handler subscribes by being registered in the container. When an order becomes Completed, `BonusAccrualHandler` accrues bonuses and publishes `BonusAccruedEvent`, which `BonusAccruedNotificationHandler` turns into a notification.

```mermaid
classDiagram
  direction TB
  class IDomainEventPublisher {
    <<interface>>
    +PublishAsync(event)
  }
  class InProcessDomainEventPublisher {
    -services IServiceProvider
    +PublishAsync(event)
  }
  class IDomainEventHandler~T~ {
    <<interface>>
    +HandleAsync(event)
  }
  class OrderStatusChangedEvent
  IDomainEventPublisher <|.. InProcessDomainEventPublisher
  InProcessDomainEventPublisher ..> IDomainEventHandler : notifies all
  IDomainEventHandler <|.. OrderStatusNotificationHandler
  IDomainEventHandler <|.. BonusAccrualHandler
  IDomainEventHandler <|.. BonusAccruedNotificationHandler
  IDomainEventHandler <|.. BackInStockNotificationHandler
  IDomainEventHandler <|.. PromotionStartedNotificationHandler
  OrderLifecycleService --> IDomainEventPublisher : publishes
  CheckoutService --> IDomainEventPublisher : publishes
  OrderStatusNotificationHandler ..> OrderStatusChangedEvent
  BonusAccrualHandler ..> OrderStatusChangedEvent
  style IDomainEventPublisher fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style InProcessDomainEventPublisher fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style IDomainEventHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style OrderStatusNotificationHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style BonusAccrualHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style BonusAccruedNotificationHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style BackInStockNotificationHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style PromotionStartedNotificationHandler fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style OrderStatusChangedEvent fill:#c3e6c3,stroke:#2b8a3e,stroke-width:1.5px,color:#1b1b1b
  style CheckoutService fill:#ffffff,stroke:#868e96,stroke-width:1.5px,color:#1b1b1b
  style OrderLifecycleService fill:#ffffff,stroke:#868e96,stroke-width:1.5px,color:#1b1b1b

```

### Prototype

`backend/Pharmacy.Domain/Orders/`. `Order.Clone()` makes a deep copy: it clones the delivery data and every item and deliberately does not copy the id, number, status history or payment; the status becomes New again. `RepeatOrderService` takes the copy and puts its items into the cart, checking the current stock and limits and noting price changes. A typed `IPrototype<T>` is used instead of `ICloneable`, which returns `object` and does not say how deep the copy is.

```mermaid
classDiagram
  direction TB
  class IPrototype~T~ {
    <<interface>>
    +Clone() T
  }
  class Order {
    +Clone() Order
  }
  class OrderItem {
    +Clone() OrderItem
  }
  class DeliveryInfo {
    +Clone() DeliveryInfo
  }
  class RepeatOrderService {
    +RepeatAsync(userId, orderId) RepeatOrderResultDto
  }
  IPrototype <|.. Order
  IPrototype <|.. OrderItem
  IPrototype <|.. DeliveryInfo
  Order "1" *-- "1..*" OrderItem
  Order "1" *-- "1" DeliveryInfo
  RepeatOrderService ..> Order : Clone()
  style IPrototype fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b
  style Order fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b
  style OrderItem fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b
  style DeliveryInfo fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b
  style RepeatOrderService fill:#fff1b8,stroke:#b08900,stroke-width:1.5px,color:#1b1b1b

```

## Pattern table

| Pattern | Type | Classes | Task |
|---|---|---|---|
| Composite | structural | `ICatalogComponent`, `Category`, `Product` | category tree, filters and promotions cover subcategories |
| Decorator | structural | `IPriceCalculator`, `BasePriceCalculator`, `PriceCalculatorDecorator`, `PromotionPriceDecorator`, `LoyaltyDiscountDecorator` | price with independent discounts |
| Strategy | behavioural | `IDeliveryStrategy`, `CourierDeliveryStrategy`, `PickupDeliveryStrategy`, `DeliveryStrategyResolver` | courier vs pickup rules |
| State | behavioural | `OrderState` and 6 states, `OrderStates` | order life cycle |
| Observer | behavioural | `IDomainEventPublisher`, `InProcessDomainEventPublisher`, `IDomainEventHandler<T>`, 5 handlers | notifications and bonuses on events |
| Prototype | creational | `IPrototype<T>`, `Order`, `OrderItem`, `DeliveryInfo` | repeat order |
