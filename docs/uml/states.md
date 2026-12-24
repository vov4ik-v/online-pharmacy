# Діаграма станів замовлення

Кожен стан — окремий клас патерну State (`backend/Pharmacy.Domain/Orders/States/`). Дія, недозволена в поточному стані, відхиляється винятком `DomainException` (HTTP 422).

```mermaid
stateDiagram-v2
  direction LR
  New: Нове
  Confirmed: Підтверджене
  Shipped: Передане кур'єру
  ReadyForPickup: Готове до видачі
  Completed: Виконане
  Cancelled: Скасоване
  [*] --> New : оформлено
  New --> Confirmed : Confirm
  New --> Cancelled : Cancel
  Confirmed --> Shipped : Ship [кур'єр]
  Confirmed --> ReadyForPickup : MarkReadyForPickup [самовивіз]
  Confirmed --> Cancelled : Cancel
  Shipped --> Completed : Complete
  ReadyForPickup --> Completed : Complete
  ReadyForPickup --> Cancelled : Cancel
  Completed --> [*]
  Cancelled --> [*]
```

| Стан | Клас | Дозволені дії | Клієнт може скасувати |
|---|---|---|---|
| Нове | `NewState` | Confirm, Cancel | так |
| Підтверджене | `ConfirmedState` | Ship (кур'єр) або MarkReadyForPickup (самовивіз), Cancel | так |
| Передане кур'єру | `ShippedState` | Complete | ні |
| Готове до видачі | `ReadyForPickupState` | Complete, Cancel | ні |
| Виконане | `CompletedState` | — (фінальний) | ні |
| Скасоване | `CancelledState` | — (фінальний) | ні |

Наслідки переходів:
- кожен перехід записується в `order_status_changes` разом з автором і коментарем;
- кожен перехід публікує `OrderStatusChangedEvent`, клієнт отримує сповіщення;
- перехід у «Виконане» нараховує бонуси (`BonusAccrualHandler`);
- залишки (`InventoryService.ApplyTransitionAsync`): замовлення на самовивіз резервує товар під час оформлення, «Виконане» списує резерв, «Скасоване» знімає його; для кур'єрського замовлення товар списується з аптек з найбільшими залишками під час передачі кур'єру.

Джерело схеми — [`states.mmd`](states.mmd); GitHub показує її прямо на цій сторінці.
