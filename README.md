# Kora PC

Конфигуратор сборки ПК на ASP.NET Core MVC: каталог комплектующих, выбор комплектующих по категориям, прогресс сборки, итоговая сумма и админ-панель управления товарами.

## Стек

- **ASP.NET Core MVC** (`.NET 10`) + Razor
- **Entity Framework Core 10** + **PostgreSQL** (провайдер Npgsql)
- **Bootstrap 5.3** — основа интерфейса
- Хранение фотографий товаров — `bytea` в PostgreSQL

## Возможности

- Лендинг с описанием сервиса
- Конфигуратор `/builder`: 10 категорий, выбор одного товара в категории, замена и снятие выбора, прогресс «N из 10», общая сумма, сводка выбранных моделей, очистка сборки
- Админ-панель `/Admin`:
  - список товаров по категориям
  - поиск по названию, бренду и описанию
  - добавление, редактирование и удаление товаров
  - загрузка фото товара (JPEG/PNG до 2 МБ)
- Каталог из 10 категорий и 50 товаров заполняется автоматически при первом старте

## Скриншоты

### Лендинг

![Лендинг Kora PC](docs/screenshots/home.png)

### Конфигуратор

Выбранные товары подсвечиваются, прогресс и сумма обновляются на лету; слева — список категорий со статусом выбора.

![Конфигуратор Kora PC](docs/screenshots/builder.png)

### Админ-панель

Список товаров по категориям, поиск и действия редактирования и удаления.

![Админ-панель Kora PC](docs/screenshots/admin.png)

## Запуск

Требования: `.NET SDK 10`, работающий PostgreSQL.

1. Создайте базу и пользователя (пример):

```sql
CREATE ROLE kora LOGIN PASSWORD 'ваш_пароль';
CREATE DATABASE kora_pc OWNER kora;
```

2. Строка подключения находится в `src/KoraPc.Web/appsettings.Development.json` (ключ `KoraDb`). Реальный пароль указывайте локально: создайте рядом `appsettings.Development.local.json` (этот файл в `.gitignore`) и переопределите в нём `ConnectionStrings:KoraDb`. Пример ниже задаёт такое же подключение, как в шаблоне.

```json
{
  "ConnectionStrings": {
    "KoraDb": "Host=localhost;Port=5432;Database=kora_pc;Username=kora;Password=ваш_пароль"
  }
}
```

3. Примените миграцию:

```bash
dotnet ef database update --project src/KoraPc.Web
```

4. Запустите приложение:

```bash
dotnet run --project src/KoraPc.Web
```

По умолчанию приложение слушает адрес из `Properties/launchSettings.json`. Каталог заполнится сидером из `Data/Seed/Catalog.json` при первом запуске.

## Разделы

| Адрес | Назначение |
|---|---|
| `/` | Лендинг |
| `/builder` | Конфигуратор сборки |
| `/Admin` | Панель управления каталогом |

## Структура проекта

- `src/KoraPc.Web/Models` — доменные модели и модели форм
- `src/KoraPc.Web/Data` — `DbContext`, repository, JSON-сид
- `src/KoraPc.Web/Controllers` — MVC-контроллеры
- `src/KoraPc.Web/Views` — Razor-представления и View Components
- `docs/MIGRATION-PLAN.md` — план переноса и журнал изменений

> API и OpenAPI в проекте не используются: интерфейс полностью серверный на MVC + Razor.
