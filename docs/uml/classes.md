# Діаграма класів

Загальна діаграма показує доменні класи, класи патернів GoF і сервіси, які їх використовують, та зв'язки між ними. Для Observer використано колір з Додатку В методички; для Composite, Decorator, Strategy, State і Prototype методичка кольорів не задає, тому вибрано власні (ті самі, що у звіті). Класи без патерну (доменні сутності, сервіси, інтерфейси репозиторіїв) — світло-сірі.

Джерело — [`classes.mmd`](classes.mmd).

| Колір | Патерн |
|---|---|
| бірюзовий `#c5f0ec` | Composite |
| фіолетовий `#e0d4f7` | Decorator |
| оливковий `#e6edcf` | Strategy |
| блакитний `#cde8f0` | State |
| зелений (Додаток В) `#c3e6c3` | Observer |
| жовтий `#fff1b8` | Prototype |

## Загальна діаграма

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

Патерни зустрічаються під час оформлення та обробки замовлення: Decorator рахує ціну кошика (акція на категорію діє й на підкатегорії завдяки Composite), Strategy додає доставку, State керує переходами статусів, Observer після кожного переходу надсилає сповіщення й нараховує бонуси, Prototype створює нове замовлення з минулого.

## Патерни детально

### Composite

Файл: `backend/Pharmacy.Domain/Catalog/`. Категорії утворюють дерево: `Category` — контейнер, `Product` — лист, обидва реалізують `ICatalogComponent`. `GetSubtreeIds()` повертає категорію і всіх її нащадків; цим користуються фільтр каталогу та акції, тож батьківська категорія показує й знижує товари всіх підкатегорій. Використано безпечний варіант: `AddChild` є лише в `Category`.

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

Файл: `backend/Pharmacy.Application/Pricing/`. Ціна рядків кошика рахується ланцюжком: `BasePriceCalculator` (ціна × кількість) → `PromotionPriceDecorator` (найбільша активна акція на товар або його категорію) → `LoyaltyDiscountDecorator` (знижка категорії клієнта з `LoyaltyRules`). Ланцюжок будує `PricingService.CalculateAsync`. Приклад: Нурофен 98,00 → 88,20 після акції −10% → 83,79 для клієнта категорії «Преміум».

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

Файл: `backend/Pharmacy.Application/Orders/Delivery/`. Спосіб доставки визначає вартість, очікуваний час, доступну кількість (кур'єр — уся мережа, самовивіз — обрана аптека) і дані доставки, що зберігаються в замовленні. Обидві стратегії зареєстровані в DI-контейнері, `DeliveryStrategyResolver` отримує їх списком і повертає потрібну за `DeliveryMethod`. Новий спосіб (наприклад, пошта) — новий клас і один рядок реєстрації.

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

Файл: `backend/Pharmacy.Domain/Orders/States/`. `OrderState` оголошує всі дії й за замовчуванням відхиляє їх винятком `DomainException`. Кожен конкретний стан перевизначає лише дозволені дії й переводить замовлення далі через внутрішній `Order.MoveTo`, який записує історію статусів. `AvailableActions` дає адмін-панелі перелік кнопок. Замовлення змінює статус лише через свої методи, тож недопустимий перехід неможливий (API повертає 422).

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

Файл: `backend/Pharmacy.Application/Events/`. Доменні події фіксують факти: `OrderStatusChangedEvent`, `BonusAccruedEvent`, `ProductBackInStockEvent`, `PromotionStartedEvent`. `InProcessDomainEventPublisher` бере з DI-контейнера всі обробники події й викликає їх по черзі; помилка одного обробника записується в журнал і не зупиняє інших. Обробник підписується реєстрацією в контейнері. Коли замовлення стає «Виконаним», `BonusAccrualHandler` нараховує бонуси й публікує `BonusAccruedEvent`, а `BonusAccruedNotificationHandler` перетворює її на сповіщення.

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

Файл: `backend/Pharmacy.Domain/Orders/`. `Order.Clone()` робить глибоку копію: клонує дані доставки й кожен рядок і навмисно не копіює ідентифікатор, номер, історію статусів та оплату; статус знову стає «Нове». `RepeatOrderService` бере копію й кладе її товари в кошик, перевіряючи поточні залишки й ліміти та відзначаючи зміни цін. Замість `ICloneable`, який повертає `object` і не каже, наскільки глибока копія, використано типізований `IPrototype<T>`.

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

## Таблиця патернів

| Патерн | Тип | Класи | Файл | Навіщо |
|---|---|---|---|---|
| Composite | структурний | ICatalogComponent, Category, Product | `Domain/Catalog/` | Дерево категорій: фільтри й акції на категорію охоплюють підкатегорії. |
| Decorator | структурний | IPriceCalculator, BasePriceCalculator, PriceCalculatorDecorator, PromotionPriceDecorator, LoyaltyDiscountDecorator | `Application/Pricing/` | Ціна з незалежними знижками, які додаються й комбінуються без змін в інших класах. |
| Strategy | поведінковий | IDeliveryStrategy, CourierDeliveryStrategy, PickupDeliveryStrategy, DeliveryStrategyResolver | `Application/Orders/Delivery/` | Різні правила для кур'єра й самовивозу: вартість, терміни, звідки брати залишки. |
| State | поведінковий | OrderState, NewState, ConfirmedState, ShippedState, ReadyForPickupState, CompletedState, CancelledState, OrderStates | `Domain/Orders/States/` | Що можна робити із замовленням, залежить від статусу; адмінка показує лише дозволені дії. |
| Observer | поведінковий | IDomainEventPublisher, InProcessDomainEventPublisher, IDomainEventHandler&lt;T&gt;, 5 обробників | `Application/Events/` | Після зміни замовлення, залишку чи акції обробники незалежно надсилають сповіщення й нараховують бонуси. |
| Prototype | породжувальний | IPrototype&lt;T&gt;, Order, OrderItem, DeliveryInfo | `Domain/Orders/` | Повторення минулого замовлення без ручного копіювання полів. |
