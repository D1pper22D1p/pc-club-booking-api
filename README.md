# PC Club Booking API

Backend REST API для системы бронирования игровых мест и биллинга компьютерного клуба (упрощённый аналог ядра LANGAME / SmartShell)

## Стек технологий
* **Платформа:** C# / .NET, ASP.NET Core Web API
* **База данных:** PostgreSQL, Entity Framework Core (Code First + Migrations)
* **Безопасность и валидация:** JWT Bearer Authentication, RBAC (роли `User` / `Admin`), BCrypt, FluentValidation
* **Фоновые задачи:** `BackgroundService` + `PeriodicTimer` для автозавершения истёкших сессий
* **Тестирование:** xUnit, FluentAssertions, EF Core InMemory
* **Ифраструктура:** Docker, Docker Compose (multi-stage build), Swagger (OpenAPI)

## Архитектура
Проект построен по принципам **Clean Architecture** (слоистая архитектура):
* `Domain` - сущности (`User`, `Computer`, `Booking`), `enum`s и доменные исключения
* `Application` - бизнес-логика, DTO, валидаторы и абстракции доступа к данным (`IAppDbContext`)
* `Infrastructure` - реализация `AppDbContext`, конфигурации Fluent API, миграции и фоновый воркер
* `Api` - REST-контроллеры, глобальный `ExceptionHandlingMiddleware` и конфигурация DI
* `Tests` - модульные тесты безнес-логики (паттерн AAA - Arrange -> Act -> Assert)

## Ключевые особенности
* **Атомарность и защита от двойного бронирования:** списание средств с баланса и создание брони выполняются в единой транзакции БД с уровнем изоляции `Serializable`
* **Шибкая отмена брони:** при отмене более чем за 1 час до начала сеанса возвращается 100% стоимости, менее чем за 1 час — 50%
* **Фоновая обработка:** воркер каждую минуту переводит завершённые сеансы в статус `Completed` через прямой SQL-запрос `ExecuteUpdateAsync`

## Быстрый запуск через Docker

```bash
docker compose up --build -d
```

После запуска, документация Swagger UI будет доступна по адресу:
`http://localhost:8080/swagger`