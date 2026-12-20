# ServiceDesk.Api — сервис управления заявками техподдержки (HelpDesk)

ASP.NET Core Web API (.NET 10) для учёта обращений в службу технической поддержки.  
Проект выполнен в рамках производственной практики по ПМ.06 «Сопровождение информационных систем».

## Стек

- **.NET 10** (ASP.NET Core Web API, контроллеры)
- **Entity Framework Core 10** + **Npgsql** (PostgreSQL 17)
- **Swashbuckle.AspNetCore 10** (Swagger UI / OpenAPI)
- **AspNetCore.HealthChecks.NpgSql 9** (health-check БД)
- **Docker** (multi-stage) + **docker-compose**

## Структура проекта
ServiceDesk/
├── ServiceDesk.Api/
│ ├── Controllers/
│ │   ├── EquipmentController.cs
│ │   └── ServiceRequestsController.cs
│ ├── Data/
│ │   └── AppDbContext.cs
│ ├── Models/
│ │   ├── Equipment.cs
│ │   └── ServiceRequest.cs
│ ├── Migrations/
│ ├── Dockerfile
│ ├── Program.cs
│ ├── appsettings.json
│ └── ServiceDesk.Api.csproj
├── docker-compose.yml
├── .gitignore
└── README.md

## Модель данных

**Equipment (Оборудование)**
- `Id` — идентификатор
- `InventoryNumber` — инвентарный номер (уникальный)
- `Type` — тип
- `Room` — помещение
- `Status` — состояние

**ServiceRequest (Заявка)**
- `Id` — идентификатор
- `Title` — тема
- `Description` — описание
- `Priority` — приоритет
- `Status` — статус (`Open` / `Closed`)
- `CreatedAt` — дата создания (UTC)
- `EquipmentId` — ссылка на оборудование (nullable, `OnDelete(SetNull)`)

## API

### Equipment

| Метод | Эндпоинт | Описание |
|---|---|---|
| GET | `/api/Equipment` | Список всего оборудования |
| GET | `/api/Equipment/{id}` | Оборудование по Id |
| POST | `/api/Equipment` | Создать запись |
| PUT | `/api/Equipment/{id}` | Обновить запись |
| DELETE | `/api/Equipment/{id}` | Удалить запись |

### ServiceRequests

| Метод | Эндпоинт | Описание |
|---|---|---|
| GET | `/api/ServiceRequests` | Список всех заявок (с оборудованием) |
| GET | `/api/ServiceRequests/open` | Только открытые заявки (`Status != "Closed"`) |
| GET | `/api/ServiceRequests/{id}` | Заявка по Id |
| POST | `/api/ServiceRequests` | Создать заявку |
| PUT | `/api/ServiceRequests/{id}` | Обновить заявку |
| DELETE | `/api/ServiceRequests/{id}` | Удалить заявку |

### Health-check

| Метод | Эндпоинт | Описание |
|---|---|---|
| GET | `/api/health` | Проверка приложения и доступности PostgreSQL |

Пример ответа:

```json
{"status":"Healthy","db":"Healthy","timestamp":"2026-12-20T08:55:12.5369428Z"}
```

## Запуск
### Требования
.NET SDK 10

Docker Desktop (с docker compose)

###Через Docker (рекомендуется)
```poweshell
   docker compose up -d --build
```

### Сервисы:

API: http://localhost:8080

Swagger: http://localhost:8080/swagger/index.html

Health-check: http://localhost:8080/api/health

PostgreSQL: localhost:5432 (postgres / postgres, БД servicedesk)

## Локально (без контейнера API)
```shell
    # Поднять только БД
docker compose up -d db

# Запустить API
dotnet run --project ServiceDesk.Api
```

Swagger: http://localhost:5274/swagger/index.html (порт из launchSettings.json).

## Миграции
При старте API миграции применяются автоматически (db.Database.Migrate()).

Ручное применение:
```shell
dotnet ef database update --project ServiceDesk.Api
```

## Создание новой миграции:
```
    dotnet ef migrations add <Name> --project ServiceDesk.Api
```

## Логи
```shell
    docker compose logs api --tail 50
    docker compose logs -f api
    docker compose logs db --tail 30
```

## Резервное копирование и восстановление
Создание дампа (через cmd /c, чтобы избежать перекодировки UTF-8 в PowerShell):
```shell
cmd /c "docker exec -i servicedesk-db psql -U postgres -d servicedesk < backup.sql"
```

Не используйте PowerShell-конвейер (pg_dump | Out-File) — происходит двойная перекодировка UTF-8 → CP866 → UTF-8, кириллица повреждается.

## Обновление версии
Изменить <Version> в ServiceDesk.Api.csproj и OpenApiInfo.Version в Program.cs.

Пересобрать: docker compose up -d --build.

Проверить версию в Swagger.

## Особенности сопровождения
JSON-циклы: ReferenceHandler.IgnoreCycles в AddJsonOptions разрывает циклические ссылки Equipment ↔ ServiceRequests.

Health-check: AspNetCore.HealthChecks.NpgSql проверяет доступность PostgreSQL.

Автомиграции: db.Database.Migrate() при старте контейнера.

Кодировка: дампы создаются через cmd /c для сохранения UTF-8.

Уязвимости зависимостей: System.Security.Cryptography.Pkcs обновлён до 10.0.16 (устранены NU1902/NU1903).

## Примеры curl-запросов
### Equipment
Создать оборудование:
```shell
    curl -X POST http://localhost:8080/api/Equipment \
  -H "Content-Type: application/json" \
  -d '{"inventoryNumber":"INV-001","type":"Ноутбук","room":"101","status":"Рабочее"}'
```

Получить список:
```shell
    curl http://localhost:8080/api/Equipment
```

Получить по Id:
```bash
    curl http://localhost:8080/api/Equipment/1
```

Обновить:
```bash
    curl -X PUT http://localhost:8080/api/Equipment/1 \
  -H "Content-Type: application/json" \
  -d '{"id":1,"inventoryNumber":"INV-001","type":"Ноутбук","room":"102","status":"В ремонте"}'
```

Удалить:
```bash
    curl -X DELETE http://localhost:8080/api/Equipment/1
```

### ServiceRequests
Создать заявку:
```bash
    curl -X POST http://localhost:8080/api/ServiceRequests \
  -H "Content-Type: application/json" \
  -d '{"title":"Не включается ноутбук","description":"При нажатии кнопки питания не загорается индикатор","priority":"High","status":"Open","equipmentId":1}'
```

Получить все заявки:
```bash
    curl http://localhost:8080/api/ServiceRequests
```

Получить только открытые:
```bash
    curl http://localhost:8080/api/ServiceRequests/open
```

Закрыть заявку:
```bash
    curl -X PUT http://localhost:8080/api/ServiceRequests/1 \
  -H "Content-Type: application/json" \
  -d '{"id":1,"title":"Не включается ноутбук","description":"...","priority":"High","status":"Closed","equipmentId":1}'
```

### Health-check
```bash
    curl http://localhost:8080/api/health
```
В PowerShell используйте curl.exe вместо curl (алиас Invoke-WebRequest).

### Схема docker-compose
```yaml
    services:
  db:
    image: postgres:17
    container_name: servicedesk-db
    environment:
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: postgres
      POSTGRES_DB: servicedesk
    ports:
      - "5432:5432"
    volumes:
      - pgdata:/var/lib/postgresql/data
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres -d servicedesk"]
      interval: 5s
      timeout: 5s
      retries: 5

  api:
    build:
      context: .
      dockerfile: ServiceDesk.Api/Dockerfile
    container_name: servicedesk-api
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Host=db;Port=5432;Database=servicedesk;Username=postgres;Password=postgres
    ports:
      - "8080:8080"
    depends_on:
      db:
        condition: service_healthy

volumes:
  pgdata:
```

### Схема взаимодействия
```text
┌─────────────────┐         ┌─────────────────┐
│   api (8080)    │ ──────▶ │   db (5432)     │
│  ServiceDesk    │  Host=db│   PostgreSQL 17 │
│  ASP.NET Core   │         │   volume: pgdata│
└─────────────────┘         └─────────────────┘
        │
        ▼
  Swagger UI /api/health
```
  Ключевое:

api обращается к db по имени сервиса (Host=db), а не localhost.

depends_on: condition: service_healthy — API стартует после готовности PostgreSQL.

pgdata — volume для сохранения данных между пересборками.