# Інтернет-аптека

Курсова робота з дисципліни «Документування програмного забезпечення та шаблони проектування».
Варіант 5: веб-додаток мережі інтернет-аптек: каталог медикаментів, кошик, замовлення з доставкою
кур'єром або самовивозом, особистий кабінет, система лояльності та сповіщення.

## Стек
- **Backend:** ASP.NET Core (.NET 10), EF Core, PostgreSQL
- **Frontend:** React + TypeScript (Vite)
- **Інфраструктура:** Docker Compose

## Структура
```
backend/
  Pharmacy.Api/             REST API (контролери, DTO)
  Pharmacy.Application/     бізнес-логіка, сервіси
  Pharmacy.Domain/          доменні сутності
  Pharmacy.Infrastructure/  доступ до БД, зовнішні сервіси
frontend/                   клієнтська частина та адмін-панель
docs/diagrams/              UML-діаграми (PlantUML)
```

## Запуск (dev)
Потрібно: .NET 10 SDK, Node.js 20+, Docker.

```bash
# 1. База даних
docker compose up -d db

# 2. API (http://localhost:5066)
#    у режимі Development при старті застосовуються міграції
#    і порожня БД заповнюється тестовими даними
cd backend
dotnet run --project Pharmacy.Api

# 3. Frontend (http://localhost:5173)
cd frontend
npm install
npm run dev
```

## API
Документація API (Development): http://localhost:5066/scalar/v1

| Метод | Адреса | Опис |
|---|---|---|
| GET | `/api/products` | каталог: `search`, `categoryId`, `manufacturerId`, `minPrice`, `maxPrice`, `prescription`, `inStock`, `sort` (`Name`, `PriceAsc`, `PriceDesc`), `page`, `pageSize` |
| GET | `/api/products/{id}` | картка товару |
| GET | `/api/products/{id}/availability?lat=&lng=` | аптеки, де товар є в наявності, від найближчої |
| GET | `/api/categories` | дерево категорій з кількістю товарів |
| GET | `/api/manufacturers` | виробники |
| GET | `/api/pharmacies?lat=&lng=` | аптеки, від найближчої |

## База даних
- Міграції EF Core: `backend/Pharmacy.Infrastructure/Persistence/Migrations`
- Тестові дані: `backend/Pharmacy.Infrastructure/Persistence/Seed/CatalogSeeder.cs`
  (17 категорій, 18 виробників, 49 товарів, 8 аптек Львова із залишками)
- Нова міграція:
  ```bash
  dotnet tool restore
  cd backend
  dotnet ef migrations add <Назва> --project Pharmacy.Infrastructure --startup-project Pharmacy.Api --output-dir Persistence/Migrations
  ```
- Скинути БД до початкового стану: `docker compose down -v && docker compose up -d db`

## Діаграми
- [Use Case: гість і клієнт](docs/diagrams/uc1-client.png)
- [Use Case: фармацевт і адміністратор](docs/diagrams/uc2-staff.png)
- [Use Case: сповіщення](docs/diagrams/uc3-notifications.png)
- [ER-діаграма БД](docs/diagrams/er-database.png)
- [Діаграма класів каталогу](docs/diagrams/class-catalog.png)
- [Діаграма класів API каталогу](docs/diagrams/class-catalog-api.png)
