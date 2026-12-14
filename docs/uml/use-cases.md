# Use cases

The use cases are split into three diagrams by actor. Every use case of the Customer and the Administrator requires signing in (UC-4). The Customer inherits everything the Guest can do.

## Actors

| Actor | Description |
|---|---|
| **Guest** | Anyone who has not signed in. Browses and searches the catalog, checks availability in pharmacies, registers or signs in. |
| **Customer** | A signed-in buyer. Uses the cart and checkout, manages orders, prescriptions, bonuses, subscriptions and reminders. |
| **Administrator** | A pharmacy network employee. Processes orders, manages the catalog, pharmacies and stock, promotions and customer categories. Works in `/admin`. |
| **System** | Actions done automatically: notifications on events, bonus accrual, scheduled reminders. |

## 1. Guest and customer

```mermaid
flowchart LR
  guest((Guest))
  customer((Customer))
  customer -. "inherits" .-> guest

  subgraph system[Online Pharmacy]
    uc1([UC-1 Browse and filter the catalog])
    uc2([UC-2 Search by name, category, manufacturer])
    uc3([UC-3 Check availability in pharmacies])
    uc4([UC-4 Register / sign in])
    uc5([UC-5 Manage the cart])
    uc6([UC-6 Place an order])
    uc6a([Check stock and limits])
    uc6b([Calculate the price])
    uc7([UC-7 Add a prescription])
    uc8([UC-8 View order history])
    uc9([UC-9 Cancel an order])
    uc10([UC-10 Repeat an order])
    uc11([UC-11 Manage prescriptions])
    uc12([UC-12 View the bonus card])
    uc13([UC-13 Subscribe to back in stock])
    uc14([UC-14 Set up a medication reminder])
  end

  guest --- uc1 & uc2 & uc3 & uc4
  customer --- uc5 & uc6 & uc8 & uc9 & uc10 & uc11 & uc12 & uc13 & uc14
  uc2 -. "«extend»" .-> uc1
  uc6 -. "«include»" .-> uc6a
  uc6 -. "«include»" .-> uc6b
  uc7 -. "«extend»" .-> uc6
```

## 2. Administrator

```mermaid
flowchart LR
  admin((Administrator))

  subgraph system[Online Pharmacy — admin panel]
    uc15([UC-15 View and filter orders])
    uc16([UC-16 Change order status])
    uc16a([Check the allowed transition])
    uc17([UC-17 Manage products])
    uc18([UC-18 Manage categories])
    uc19([UC-19 Manage pharmacies and stock])
    uc20([UC-20 Manage promotions])
    uc21([UC-21 Change customer category])
  end

  admin --- uc15 & uc16 & uc17 & uc18 & uc19 & uc20 & uc21
  uc16 -. "«include»" .-> uc16a
```

## 3. Notifications

```mermaid
flowchart LR
  sys((System))
  customer((Customer))

  subgraph system[Online Pharmacy — notifications]
    uc22([UC-22 Notify about an order status change])
    uc23([UC-23 Accrue bonuses and notify])
    uc24([UC-24 Notify that a product is back in stock])
    uc25([UC-25 Notify about a new promotion])
    uc26([UC-26 Send a medication reminder])
  end

  sys --- uc22 & uc23 & uc24 & uc25 & uc26
  uc22 & uc23 & uc24 & uc25 & uc26 --- customer
```

## List of use cases

| # | Use case | Actor | Where in the system |
|---|---|---|---|
| UC-1 | Browse and filter the catalog | Guest | catalog page, `GET /api/products` |
| UC-2 | Search by name, category, manufacturer (extends UC-1) | Guest | `search`, `categoryId`, `manufacturerId` |
| UC-3 | Check availability in pharmacies | Guest | product page, `GET /api/products/{id}/availability` |
| UC-4 | Register / sign in | Guest | `POST /api/auth/register`, `POST /api/auth/login` |
| UC-5 | Manage the cart | Customer | cart page, `/api/cart` |
| UC-6 | Place an order (courier or pickup) | Customer | checkout page, `POST /api/orders/preview`, `POST /api/orders` |
| UC-7 | Add a prescription (extends UC-6) | Customer | `prescriptionId` or `newPrescription` in the checkout request |
| UC-8 | View order history | Customer | account, `GET /api/orders`, `GET /api/orders/{id}` |
| UC-9 | Cancel an order | Customer, Administrator | `POST /api/orders/{id}/cancel`, admin action `Cancel` |
| UC-10 | Repeat an order | Customer | `POST /api/orders/{id}/repeat` |
| UC-11 | Manage prescriptions | Customer | `/api/prescriptions` |
| UC-12 | View the bonus card and bonus history | Customer | `GET /api/loyalty/me` |
| UC-13 | Subscribe to a product coming back in stock | Customer | `/api/subscriptions` |
| UC-14 | Set up a medication reminder | Customer | `/api/reminders` |
| UC-15 | View and filter orders | Administrator | `/admin/orders`, `GET /api/admin/orders` |
| UC-16 | Change order status | Administrator | `POST /api/admin/orders/{id}/actions` |
| UC-17 | Manage products | Administrator | `/api/admin/products` |
| UC-18 | Manage categories | Administrator | `/api/admin/categories` |
| UC-19 | Manage pharmacies and stock | Administrator | `/api/admin/pharmacies`, `.../stocks/{productId}` |
| UC-20 | Manage promotions | Administrator | `/api/admin/promotions` |
| UC-21 | Change customer category | Administrator | `PUT /api/admin/customers/{id}/category` |
| UC-22 | Notify about an order status change | System | `OrderStatusNotificationHandler` |
| UC-23 | Accrue bonuses and notify | System | `BonusAccrualHandler`, `BonusAccruedNotificationHandler` |
| UC-24 | Notify that a product is back in stock | System | `BackInStockNotificationHandler` |
| UC-25 | Notify about a new promotion | System | `PromotionStartedNotificationHandler` |
| UC-26 | Send a medication reminder | System | `ReminderWorker`, `ReminderProcessor` |

## Main scenarios

### UC-6 Place an order

**Precondition:** the customer is signed in, the cart is not empty.

1. The customer opens the checkout.
2. The system shows the items with prices after promotions and the category discount.
3. The customer chooses courier delivery (city and address) or pickup (pharmacy).
4. The system calculates the delivery fee, the expected time and the bonuses, and checks the stock, the limits and the prescriptions.
5. The customer chooses the payment method and confirms.
6. In one transaction the system creates the order with status New, reserves the stock for pickup and empties the cart, then sends a notification.

**Alternatives:**
- 4a. A product is not available in the chosen pharmacy or the total is below the courier minimum: the system shows the reason and the order cannot be placed.
- 3a. The cart contains a prescription medicine: the customer picks a saved prescription or enters a new one (UC-7). Courier delivery is not available for such an order.

### UC-16 Change order status

1. The administrator opens an order.
2. The system shows only the actions allowed in the current status for this delivery method (for example, Confirm and Cancel for a new order).
3. The administrator applies an action.
4. The system writes the transition into the status history and notifies the customer (UC-22). When the order becomes Completed, bonuses are accrued (UC-23).

A forbidden action (for example, completing a cancelled order through the API) is rejected with code 422.
