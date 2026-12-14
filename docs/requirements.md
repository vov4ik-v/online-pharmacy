# Requirements

Source: the coursework instructions "Building information systems based on modern software design and development methods" for the course "Software Documentation and Design Patterns" (Lviv Polytechnic, 2025), project 5.

## 1. General requirements for all variants

| # | Requirement | How it is met |
|---|---|---|
| 1 | Analyse the domain and build a use case diagram. | [uml/use-cases.md](uml/use-cases.md): actors, 26 use cases, main scenarios. |
| 2 | Design the architecture, identify the main entities and build a UML class diagram of the whole system. | [uml/architecture.md](uml/architecture.md), [uml/classes.md](uml/classes.md). |
| 3 | Apply GoF design patterns where the domain needs them and make them work together. | Composite, Decorator, Strategy, State, Observer, Prototype. They meet in placing and processing an order (see [uml/classes.md](uml/classes.md)). |
| 4 | Modern architectural styles, GRASP and SOLID are welcome. | Clean architecture (Domain → Application → Infrastructure / Api), dependency inversion through interfaces, GRASP roles (Information Expert, Creator, Controller, Pure Fabrication, Indirection, Protected Variations). |
| 5 | Store the data in a database. | PostgreSQL 17, 20 tables, EF Core migrations, check constraints ([uml/database.md](uml/database.md)). |
| 6 | Use the REST approach and provide a web user interface. | ASP.NET Core Web API (63 endpoints, OpenAPI / Scalar) and a React single-page application. |
| 7 | Provide an admin part to manage the main entities and settings. | `/admin`: orders and statuses, products, categories, pharmacies and stock, promotions, customer categories. |
| 8 | Publish the project on GitHub with your own commit history. | This repository. |
| 9 | Any technologies may be used. | .NET 10, PostgreSQL, React + TypeScript, Docker. |

## 2. Variant 5 — Online Pharmacy

Original task (in Ukrainian):

> Розробити інформаційну систему (веб-додаток), що імітує роботу мережі інтернет-аптек. Користувачі зможуть переглядати каталог медикаментів, оформляти замовлення, бронювати ліки у найближчій аптеці або замовляти доставку додому.

Develop an information system (web application) that simulates a network of online pharmacies. Users can browse the catalog of medicines, place orders, reserve medicines in the nearest pharmacy or order home delivery.

### Required functions and their implementation

| Group | Requirement | Implementation |
|---|---|---|
| **1. Catalog** | Browse available products: medicines, vitamins, medical devices. | `Product` hierarchy (`Medicine`, `Vitamin`, `MedicalDevice`), catalog page, `GET /api/products`. |
| | Search by name, category or manufacturer. | `search`, `categoryId` (includes subcategories via Composite), `manufacturerId`. |
| | Filters by price, prescription, availability. | `minPrice`, `maxPrice`, `prescription`, `inStock`; availability per pharmacy `GET /api/products/{id}/availability`. |
| **2. Cart and orders** | Add products to the cart. | `Cart`, `POST /api/cart/items`, limits: 10 per item. |
| | Checkout with courier delivery or pickup. | Strategy `CourierDeliveryStrategy` / `PickupDeliveryStrategy`; pickup reserves stock in the chosen pharmacy ("reserve in the nearest pharmacy"). |
| **3. Personal account** | Order history. | `GET /api/orders`, order page with status history. |
| | Saved prescriptions. | `Prescription`, `/api/prescriptions`; a prescription is required for prescription medicines. |
| | Repeat order. | Prototype `Order.Clone()`, `POST /api/orders/{id}/repeat`. |
| **4. Loyalty** | Bonus card (a percentage of the purchase is accrued). | `LoyaltyCard`, `BonusTransaction`; bonuses are accrued when an order is completed (Observer `BonusAccrualHandler`). |
| | Customer categories: regular, social (discount on certain medicines), premium. | `LoyaltyRules`: regular 0% / 3% bonuses; social 20% on social programme medicines / 3%; premium 5% on everything / 7% and free delivery. Applied by Decorator `LoyaltyDiscountDecorator`. |
| **5. Notifications** | Availability of medicines in the nearest pharmacy. | Back-in-stock subscriptions (`AvailabilitySubscription`, `ProductBackInStockEvent`), availability sorted by distance from the selected district. |
| | Reminders to reorder regular medicines. | `MedicationReminder`, background `ReminderWorker`. |
| | Promotions and seasonal discounts. | `Promotion` on a product or category, `PromotionStartedEvent` notifies customers. |

## 3. Requirements for the report

From section 3 of the instructions. The teacher's report template has priority over the instructions where they differ (structure: introduction, three chapters, conclusions, references, appendices).

1. Title page.
2. The task.
3. Use case diagram with explanations.
4. Class diagram of the system with an explanation of how it works. The GoF patterns used in the system are marked on the diagram (with colours, as in Appendix B of the instructions), with an explanation of why and how each one is used.
5. Any other structures that explain the architecture and design are welcome.
6. Description of the technology stack (frontend, backend).
7. Project code with an explanation of the main modules, components and classes.
8. Results: good screenshots of the user interface, the main functions, the database, etc.
9. A link to the project on GitHub with a file that explains in detail how to deploy and run the project ([README](../README.md)).

Report formatting (teacher's template): Times New Roman 14 pt, line spacing 1.5, paragraph indent 1.25 cm, margins left 30 mm, right 10 mm, top and bottom 20 mm, every chapter on a new page, styles "Heading 1" for chapters, "Heading 2" for sections, "Figure" for figures and their captions.
