# Діаграма розгортання

Система запускається трьома контейнерами Docker Compose (`docker-compose.yml`).

```mermaid
flowchart LR
  browser[Браузер клієнта / адміністратора]
  subgraph docker[Docker Compose]
    web[web: nginx<br/>зібраний React<br/>порт 8080]
    api[api: ASP.NET Core<br/>порт 5066 → 8080]
    db[(db: PostgreSQL 17<br/>порт 5432<br/>том pgdata)]
  end
  browser -- "HTTP: сторінки" --> web
  web -- "проксі /api/*" --> api
  browser -. "документація /scalar" .-> api
  api -- "Npgsql / EF Core" --> db
```

- **web** — nginx віддає зібраний React-застосунок і проксує запити `/api/*` до контейнера `api`. Сайт доступний на http://localhost:8080.
- **api** — ASP.NET Core на порту 5066. Під час старту застосовує міграції й заповнює демо-дані (`Database__InitializeOnStartup`). Документація REST API — http://localhost:5066/scalar.
- **db** — PostgreSQL 17 на порту 5432. Дані зберігаються в томі `pgdata`; `docker compose down -v` видаляє його разом з даними.

Джерело схеми — [`deployment.mmd`](deployment.mmd); GitHub показує її прямо на цій сторінці.
