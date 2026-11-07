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
  Pharmacy.Tests/           unit-тести
frontend/                   клієнтська частина та адмін-панель
docs/diagrams/              UML-діаграми (PlantUML)
```

## Запуск (dev)
Потрібно: .NET 10 SDK, Node.js 20+, Docker.

```bash
# 1. База даних
docker compose up -d db

# 2. API (http://localhost:5066)
cd backend
dotnet run --project Pharmacy.Api

# 3. Frontend (http://localhost:5173)
cd frontend
npm install
npm run dev
```

## Діаграми
- [Use Case: гість і клієнт](docs/diagrams/uc1-client.png)
- [Use Case: фармацевт і адміністратор](docs/diagrams/uc2-staff.png)
- [Use Case: сповіщення](docs/diagrams/uc3-notifications.png)
