# Diagrams

The coursework report needs the diagrams below. Each one has a draft in Mermaid in `docs/uml/`. The drafts follow the code, but every diagram still needs a final review and should be redrawn in the chosen tool for the report.

| # | Diagram | Why the report needs it | Draft | Status |
|---|---|---|---|---|
| 1 | Use cases: guest and customer | Required item 3 of the report: functional requirements from the user's side. | [uml/use-cases.md](uml/use-cases.md#1-guest-and-customer) | draft |
| 2 | Use cases: administrator | Same, for the admin panel. | [uml/use-cases.md](uml/use-cases.md#2-administrator) | draft |
| 3 | Use cases: notifications | Same, for actions the system does on its own. | [uml/use-cases.md](uml/use-cases.md#3-notifications) | draft |
| 4 | Components and dependencies | "Other structures that explain the architecture": the layers and the direction of dependencies. | [uml/architecture.md](uml/architecture.md#components) | draft |
| 5 | Deployment | How the system runs: browser, nginx, API, PostgreSQL in Docker. | [uml/architecture.md](uml/architecture.md#deployment) | draft |
| 6 | Sequence: placing an order | Shows how the patterns work together in one request. | [uml/checkout-sequence.md](uml/checkout-sequence.md) | draft |
| 7 | Order state machine | The life cycle of an order; maps one to one to the State pattern. | [uml/order-states.md](uml/order-states.md) | draft |
| 8 | Overall class diagram with patterns | Required item 4: the main entities and the pattern classes marked with colours. | [uml/classes.md](uml/classes.md#overall-diagram) | draft |
| 9 | ER diagram of the database | Database design: tables, keys, relations. | [uml/database.md](uml/database.md) | draft |
| 10–15 | One class diagram per pattern (optional) | Close-ups of diagram 8 for the pattern sections of the report. | [uml/classes.md](uml/classes.md#patterns-in-detail) | draft |

## Rules for the final diagrams

- **Use cases:**
  - actor names: Guest, Customer, Administrator, System;
  - every use case is a verb phrase;
  - `«include»` points from the base use case to the included one, `«extend»` from the extension to the base.
- **Class diagram:**
  - colours by pattern, the same as in the report (table "Pattern colours");
  - stereotypes for roles: `«interface»`, `«abstract»`, `«Decorator»`, `«ConcreteState»`;
  - relations follow UML: realisation for interfaces, generalisation for inheritance, composition for `Order ◆— OrderItem`.
- **ER diagram:** crow's foot notation; the table and column names as in the database (snake_case).

## Pattern colours

| Pattern | Colour | Fill | Border |
|---|---|---|---|
| Composite | turquoise | `#c5f0ec` | `#0b7285` |
| Decorator | violet | `#e0d4f7` | `#5f3dc4` |
| Strategy | olive | `#e6edcf` | `#5c7a1f` |
| State | blue-green | `#cde8f0` | `#0c6e8a` |
| Observer | green | `#c3e6c3` | `#2b8a3e` |
| Prototype | yellow | `#fff1b8` | `#b08900` |

Domain classes without a pattern have no fill. Repositories and services are white with a grey border.
