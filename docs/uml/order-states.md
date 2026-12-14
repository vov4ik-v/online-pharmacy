# Order state machine

Every state is a class of the State pattern (`backend/Pharmacy.Domain/Orders/States/`). An action that is not allowed in the current state is rejected with `DomainException` (HTTP 422).

```mermaid
stateDiagram-v2
  direction LR
  [*] --> New : order placed
  New --> Confirmed : Confirm
  New --> Cancelled : Cancel
  Confirmed --> Shipped : Ship [courier]
  Confirmed --> ReadyForPickup : MarkReadyForPickup [pickup]
  Confirmed --> Cancelled : Cancel
  Shipped --> Completed : Complete
  ReadyForPickup --> Completed : Complete
  ReadyForPickup --> Cancelled : Cancel
  Completed --> [*]
  Cancelled --> [*]
```

| State | Class | Allowed actions | Customer can cancel |
|---|---|---|---|
| New | `NewState` | Confirm, Cancel | yes |
| Confirmed | `ConfirmedState` | Ship (courier) or MarkReadyForPickup (pickup), Cancel | yes |
| Shipped | `ShippedState` | Complete | no |
| ReadyForPickup | `ReadyForPickupState` | Complete, Cancel | no |
| Completed | `CompletedState` | — (final) | no |
| Cancelled | `CancelledState` | — (final) | no |

Side effects of the transitions:
- every transition is written to `order_status_changes` with the actor and an optional comment;
- every transition publishes `OrderStatusChangedEvent`, the customer gets a notification;
- Completed accrues bonuses (`BonusAccrualHandler`);
- stock (`InventoryService.ApplyTransitionAsync`): a pickup order reserves stock when placed, Completed consumes the reserve, Cancelled releases it; a courier order writes the stock off from the pharmacies with the most stock when it is Shipped.
