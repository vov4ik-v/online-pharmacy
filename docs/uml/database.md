# Діаграма бази даних (ER)

PostgreSQL 17, 20 таблиць, створених міграціями EF Core (`backend/Pharmacy.Infrastructure/Persistence/Migrations`). Імена у стилі snake_case. На діаграмі показано ключі й основні стовпці.

```mermaid
erDiagram
  users ||--o| carts : "має"
  users ||--o| loyalty_cards : "має"
  users ||--o| customer_profiles : "має"
  users ||--o{ orders : "оформлює"
  users ||--o{ prescriptions : "зберігає"
  users ||--o{ notifications : "отримує"
  users ||--o{ availability_subscriptions : "підписується"
  users ||--o{ medication_reminders : "налаштовує"
  loyalty_cards ||--o{ bonus_transactions : "записує"
  orders |o--o{ bonus_transactions : "нараховано за"
  carts ||--o{ cart_items : "містить"
  products ||--o{ cart_items : "у кошику"
  categories |o--o{ categories : "батьківська"
  categories ||--o{ products : "групує"
  manufacturers ||--o{ products : "виробляє"
  pharmacies ||--o{ stocks : "має"
  products ||--o{ stocks : "залишок"
  products |o--o{ promotions : "акція"
  categories |o--o{ promotions : "акція"
  orders ||--|{ order_items : "містить"
  products ||--o{ order_items : "продано як"
  orders ||--o{ order_status_changes : "історія"
  users |o--o{ order_status_changes : "змінив"
  orders ||--o| payments : "оплата"
  pharmacies |o--o{ orders : "самовивіз з"
  prescriptions |o--o{ orders : "потрібен для"
  products ||--o{ availability_subscriptions : "відстежується"
  pharmacies |o--o{ availability_subscriptions : "відстежується в"
  products ||--o{ medication_reminders : "нагадує про"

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

## Проєктні рішення

- **Ієрархія товарів:** `Medicine`, `Vitamin` і `MedicalDevice` зберігаються в одній таблиці `products` з дискримінатором `product_type` (Table per Hierarchy). Стовпці конкретного типу (`active_ingredient`, `dosage_form`, `strength`, `composition`, `warranty_months`, `purpose`) заповнюються лише для свого типу.
- **Дані доставки:** `DeliveryInfo` — об'єкт-значення, що зберігається як owned type у стовпцях таблиці `orders`.
- **Рядки замовлення** зберігають назву й ціну товару на момент покупки: це історія чека, яка не має змінюватися разом з каталогом.
- **Залишки** (`stocks`) пов'язують аптеки й товари (багато до багатьох) і зберігають кількість та резерв.
- **Дерево категорій** — рекурсивний зовнішній ключ `categories.parent_id`.

## Цілісність даних

Унікальні індекси:
- `users.email`, `orders.number`, `loyalty_cards.card_number`, `categories.slug`, `manufacturers.name`;
- один кошик на користувача, один рядок на товар у кошику;
- одна бонусна картка на користувача, один номер рецепта на користувача, одна підписка на користувача, товар і аптеку, одне нагадування на користувача й товар;
- одна оплата на замовлення.

15 обмежень CHECK:

| Таблиця | Обмеження |
|---|---|
| stocks | `quantity >= 0`; `reserved >= 0 and reserved <= quantity` |
| cart_items | `quantity between 1 and 10` |
| loyalty_cards | `bonus_balance >= 0` |
| bonus_transactions | `amount > 0`; `balance_after >= 0` |
| prescriptions | `valid_until >= issued_on` |
| orders | кур'єру потрібна `delivery_address`, самовивозу — `pickup_pharmacy_id`; усі суми `>= 0` |
| order_items | `quantity > 0`; `0 <= discount <= unit_price * quantity` |
| promotions | `0 < discount_percent <= 90`; `ends_at > starts_at`; або товар, або категорія, не обидва |
| medication_reminders | `interval_days between 1 and 180` |

Джерело схеми — [`database.mmd`](database.mmd); GitHub показує її прямо на цій сторінці.
