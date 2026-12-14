# Database

PostgreSQL 17, 20 tables, created by EF Core migrations (`backend/Pharmacy.Infrastructure/Persistence/Migrations`). Names are snake_case. The diagram shows the keys and the main columns.

```mermaid
erDiagram
  users ||--o| carts : has
  users ||--o| loyalty_cards : has
  users ||--o| customer_profiles : has
  users ||--o{ orders : places
  users ||--o{ prescriptions : owns
  users ||--o{ notifications : receives
  users ||--o{ availability_subscriptions : subscribes
  users ||--o{ medication_reminders : sets
  loyalty_cards ||--o{ bonus_transactions : records
  orders |o--o{ bonus_transactions : "accrued for"
  carts ||--o{ cart_items : contains
  products ||--o{ cart_items : "in"
  categories |o--o{ categories : parent
  categories ||--o{ products : groups
  manufacturers ||--o{ products : makes
  pharmacies ||--o{ stocks : holds
  products ||--o{ stocks : "stocked as"
  products |o--o{ promotions : "discounted by"
  categories |o--o{ promotions : "discounted by"
  orders ||--|{ order_items : contains
  products ||--o{ order_items : "sold as"
  orders ||--o{ order_status_changes : history
  users |o--o{ order_status_changes : "changed by"
  orders ||--o| payments : "paid by"
  pharmacies |o--o{ orders : "pickup at"
  prescriptions |o--o{ orders : "required for"
  products ||--o{ availability_subscriptions : watched
  pharmacies |o--o{ availability_subscriptions : "watched in"
  products ||--o{ medication_reminders : "reminds about"

  users {
    int id PK
    string email UK
    string password_hash
    string full_name
    string phone
    string role
  }
  loyalty_cards {
    int id PK
    int user_id FK
    string card_number UK
    string category
    decimal bonus_balance
  }
  bonus_transactions {
    int id PK
    int loyalty_card_id FK
    int order_id FK
    decimal amount
    decimal balance_after
  }
  categories {
    int id PK
    int parent_id FK
    string name
    string slug UK
  }
  products {
    int id PK
    int category_id FK
    int manufacturer_id FK
    string product_type "TPH discriminator"
    string name
    decimal price
    bool requires_prescription
    bool is_social
  }
  manufacturers {
    int id PK
    string name UK
    string country
  }
  pharmacies {
    int id PK
    string name
    string address
    float latitude
    float longitude
  }
  stocks {
    int pharmacy_id PK,FK
    int product_id PK,FK
    int quantity
    int reserved
  }
  promotions {
    int id PK
    int product_id FK
    int category_id FK
    decimal discount_percent
    datetime starts_at
    datetime ends_at
  }
  carts {
    int id PK
    int user_id FK,UK
  }
  cart_items {
    int id PK
    int cart_id FK
    int product_id FK
    int quantity
  }
  orders {
    int id PK
    string number UK
    int user_id FK
    string status
    string customer_category
    string delivery_method
    string delivery_address
    int pickup_pharmacy_id FK
    int prescription_id FK
    decimal subtotal
    decimal discount
    decimal delivery_fee
    decimal total
    decimal bonuses_to_accrue
  }
  order_items {
    int id PK
    int order_id FK
    int product_id FK
    string product_name
    decimal unit_price
    int quantity
    decimal discount
  }
  order_status_changes {
    int id PK
    int order_id FK
    string from_status
    string to_status
    int changed_by_user_id FK
    datetime changed_at
  }
  payments {
    int id PK
    int order_id FK,UK
    string method
    string status
    decimal amount
  }
  prescriptions {
    int id PK
    int user_id FK
    string number
    string doctor_name
    date issued_on
    date valid_until
  }
  notifications {
    int id PK
    int user_id FK
    string type
    string title
    bool is_read
  }
  availability_subscriptions {
    int id PK
    int user_id FK
    int product_id FK
    int pharmacy_id FK
    datetime notified_at
  }
  medication_reminders {
    int id PK
    int user_id FK
    int product_id FK
    int interval_days
    datetime next_remind_at
  }
  customer_profiles {
    int user_id PK,FK
    string delivery_city
    string delivery_address
  }
```

## Design decisions

- **Product hierarchy:** `Medicine`, `Vitamin` and `MedicalDevice` share one table `products` with the `product_type` discriminator (Table per Hierarchy). The type-specific columns (`active_ingredient`, `dosage_form`, `strength`, `composition`, `warranty_months`, `purpose`) are filled only for their type.
- **Delivery data:** `DeliveryInfo` is a value object stored as an owned type in the columns of `orders`.
- **Order items** keep the product name and price at the moment of purchase: this is receipt history and must not change with the catalog.
- **Stocks** link pharmacies and products (many to many) and also keep the quantity and the reserve.
- **Category tree:** the recursive foreign key `categories.parent_id`.

## Integrity

Unique indexes:
- `users.email`, `orders.number`, `loyalty_cards.card_number`, `categories.slug`, `manufacturers.name`;
- one cart per user, one row per product in a cart;
- one loyalty card per user, one prescription number per user, one subscription per user, product and pharmacy, one reminder per user and product;
- one payment per order.

15 check constraints:

| Table | Constraint |
|---|---|
| stocks | `quantity >= 0`; `reserved >= 0 and reserved <= quantity` |
| cart_items | `quantity between 1 and 10` |
| loyalty_cards | `bonus_balance >= 0` |
| bonus_transactions | `amount > 0`; `balance_after >= 0` |
| prescriptions | `valid_until >= issued_on` |
| orders | courier needs `delivery_address`, pickup needs `pickup_pharmacy_id`; all amounts `>= 0` |
| order_items | `quantity > 0`; `0 <= discount <= unit_price * quantity` |
| promotions | `0 < discount_percent <= 90`; `ends_at > starts_at`; product or category, not both |
| medication_reminders | `interval_days between 1 and 180` |
