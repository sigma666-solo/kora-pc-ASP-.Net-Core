# План переноса kora-pc на ASP.NET Core

| Параметр                        | Значение                                                                                               |
| ------------------------------- | ------------------------------------------------------------------------------------------------------ |
| **Проект**                      | kora-pc — конфигуратор сборки ПК                                                                       |
| **Исходник (эталон поведения)** | [`sigma666-solo/kora-pc`](https://github.com/sigma666-solo/kora-pc) — HTML + CSS + JavaScript + jQuery |
| **Референс (рамки технологий)** | [`thebrokenblow/P422_ASP.NET`](https://github.com/thebrokenblow/P422_ASP.NET) — учебный курс Lesson1–7 |
| **Целевой проект**              | `kora-pc-ASP-.Net-Core` / сборка **`KoraPc.Web`**                                                      |
| **Целевой стек**                | ASP.NET Core MVC (.NET 10) + Razor + Bootstrap 5.3.3 + EF Core + PostgreSQL                            |
| **Статус плана**                | 🟡 Версия v0.3 — этап 0 выполняется                                                                    |
| **Последнее обновление**        | 2026-11-17                                                                                             |

***

## Содержание

0. [Как пользоваться этим файлом](#0-как-пользоваться-этим-файлом)
1. [Цель и границы](#1-цель-и-границы)
2. [Исходная версия: что переносим](#2-исходная-версия-что-переносим)
3. [Целевая архитектура](#3-целевая-архитектура)
4. [Карта переноса: JS-модуль → C#](#4-карта-переноса-js-модуль--c)
5. [Модель данных](#5-модель-данных)
6. [Маршруты и контракты](#6-маршруты-и-контракты)
7. [Движок совместимости](#7-движок-совместимости-спецификация)
8. [Фронтенд: стратегия переноса](#8-фронтенд-стратегия-переноса)
9. [Этапы работ](#9-этапы-работ)
10. [Чек-лист паритета](#10-чек-лист-паритета)
11. [Риски и подводные камни](#11-риски-и-подводные-камни)
12. [Открытые вопросы](#12-открытые-вопросы)
13. [Журнал изменений](#13-журнал-изменений)

- [Приложение A. Что потребуется от исходника](#приложение-a-что-потребуется-от-исходника-при-переносе)

---

## 0. Как пользоваться этим файлом

Это «живой» документ: он задаёт направление работ и обновляется по ходу проекта.

**Правила ведения:**

1. Не меняйте **номера этапов** — на них будут ссылаться коммиты и задачи (`[Этап 4] ...`). Устаревший этап помечайте `⛔ Отменён`, а не удаляйте.
2. Отмечайте выполненное галочкой `- [x]`, а не удалением строки — история работ сохраняется.
3. Статус этапа ведётся в [§9. Сводка этапов](#9-этапы-работ) и в заголовке самого этапа.
4. Любое изменение объёма работ фиксируйте в [журнале изменений](#13-журнал-изменений) с датой.
5. Спорные моменты не решайте «по ходу кода» — добавляйте в [§12. Открытые вопросы](#12-открытые-вопросы) и решайте явно.
6. **Перед началом каждого этапа перечитывайте референс-репозиторий** ([§1.4](#14-референс-репозиторий-p422-рамки-технологий)): он живой, преподаватель дописывает уроки. Если появился урок с темой, которая закрывает нашу задачу проще — используем его.

**Легенда:** ✅ Готово · 🟡 В работе · ⬜ Не начато · ⛔ Отменено · ❓ Требует решения

---

## 1. Цель и границы

### 1.1 Цель

Перенести работающий сайт-конфигуратор ПК с клиентского стека (HTML/CSS/JS/jQuery + `localStorage`) на серверный ASP.NET Core. Учебная цель — пройти на реальном проекте технологии, которые даёт ASP.NET Core, не выходя за рамки курса P422.

**Главный критерий успеха:** пользователь проходит тот же сценарий — «зашёл → выбрал комплектующие → увидел прогресс → получил сводку с итоговой ценой», а данные переживают перезапуск сервера и смену устройства.

### 1.2 Что входит в объём

- Лендинг (страница «почему собирать самому»).
- Каталог комплектующих: 10 категорий, 50 товаров.
- Поиск, 2+ фильтра, 2+ сортировки.
- Добавление / изменение / удаление товаров с серверной валидацией.
- Сборка ПК: выбор по одному товару в категорию, снятие выбора, сброс.
- Проверка совместимости комплектующих.
- Прогресс сборки, счётчики, сводка с итоговой ценой.
- Загрузка изображений товаров.
- Персистентность в PostgreSQL.

### 1.3 Что НЕ входит (по крайней мере, на первом круге)

- Регистрация и авторизация пользователей (сборка привязана к анонимному посетителю).
- Корзина, оформление и оплата заказа.
- Web API / OpenAPI (в референсе есть `WebApplication1`, но это отдельная тема).
- Поиск вне активной категории.
- Публичный каталог с отдельными страницами товаров.

### 1.4 Референс-репозиторий P422: рамки технологий

Старое учебное ТЗ (`TZ.txt` исходника) **больше не является требованием** — оно осталось историей. Новые рамки задаёт курс [`thebrokenblow/P422_ASP.NET`](https://github.com/thebrokenblow/P422_ASP.NET): **стараемся не выходить за технологии, которые в нём показаны**.

| Урок | Тема | Что даёт проекту |
|---|---|---|
| **Lesson1** | MVC: контроллеры, экшены, `Views`, модель | Базовая структура приложения |
| **Lesson2** | Dependency Injection, Repository, `AddTransient` | `IRepository` → `DbRepository`, регистрация сервисов |
| **Lesson3** | Несколько `_Layout`, навигация, общие partial | Два лейаута: лендинг и конфигуратор |
| **Lesson4** | **EF Core + PostgreSQL**, `DbContext`, миграции, пагинация, поиск, Repository + Service, `async` | Домен, миграции, поиск/фильтры, счётчики |
| **Lesson5** | **FluentValidation** | Валидация формы товара и бизнес-правил |
| **Lesson6** | **CRUD**, `IFormFile` → `byte[]` → БД, картинка как base64 | CRUD товара, фото в PostgreSQL |
| **Lesson7** | **View Components** | Карточка товара, sidebar, строка сводки |
| **UnitTests** | xUnit + coverlet | Тесты совместимости и выборок |
| DiContainer, ConsoleApp1 | Консоль, самодельный DI | Не используем (фон) |
| WebApplication1 | Web API + OpenAPI | Вне объёма |

**Правило:** если задача требует технологии, которой в курсе нет — не тащим её молча. Выносим в [§12](#12-открытые-вопросы), решаем и, если нужно, используем минимально возможное решение.

**Версии пакетов берём как в референсе:** EF Core `10.0.14`, `Npgsql.EntityFrameworkCore.PostgreSQL` `10.0.3`, FluentValidation `12.2.0`, xunit `2.9.3`, Bootstrap `5.3.3`.

---

## 2. Исходная версия: что переносим

### 2.1 Состав исходника

| Файл | Строк | Роль | Судьба |
|---|---:|---|---|
| `index.html` | 67 | Лендинг: шапка, hero, 4 карточки преимуществ, футер | Razor + Bootstrap |
| `configurator.html` | 190 | Экран конфигуратора: sidebar + workspace + 2 модальных окна | Razor + Bootstrap |
| `css/style.css` | 1504 | Вёрстка и дизайн-система | **Переписывается на Bootstrap** ([§8.1](#81-css-тема-поверх-bootstrap)) |
| `js/config.js` | 222 | Справочники, сид-каталог, профили совместимости, `KB.state` | C# + `catalog.json` |
| `js/store.js` | 155 | `localStorage` | EF Core |
| `js/utils.js` | 85 | Утилиты | C#-расширения |
| `js/render.js` | 253 | Отрисовка DOM | Razor + View Components |
| `js/catalog.js` | 553 | **Ядро логики**: поиск, фильтры, CRUD, сборка, совместимость | Services |
| `js/form.js` | 255 | Форма товара, поля совместимости, валидация | ViewModel + FluentValidation |
| `js/ui.js` | 100 | Тосты, модалки, меню | Bootstrap-компоненты + `TempData` |
| `js/app.js` | 171 | События и инициализация | Razor-формы + минимум JS |
| `TZ.txt` | 57 | Старое учебное ТЗ | ⛔ Устарело, не требование |
| `product_cards/` | 50 img | Фото комплектующих | `byte[]` в БД |
| `icons/` | 6 img | Логотип и иконки преимуществ | Статика `wwwroot` |

**Дизайн-система** (сохранить как тему): тёмная графитовая база (`#1b1b1d`), медный акцент (`#b87333`), шрифт Inter, радиусы 8/12 px.

### 2.2 Данные

**Категории — 10 фиксированных, порядок важен:**

1. CPU → 2. CPU Cooler → 3. Motherboard → 4. Memory → 5. Storage → 6. Video card → 7. Case → 8. Power supply → 9. Operating System → 10. Monitor

**Товар:** `name`, `categoryId`, `price`, `brand`, `description`, `inStock`, `image`, плюс поля совместимости (`socket`, `supportedSockets[]`, `memoryType`, `formFactor`, `supportedFormFactors[]`, `wattage`, `recommendedPsuWattage`, `storageType`, `powerRequirement`).

**Сид-каталог:** ровно по 5 товаров в категории, id с 101.

### 2.3 Функциональность, которую надо воспроизвести

- **Поиск** по названию, бренду и описанию; регистронезависимый; совпадения подсвечиваются.
- **Фильтры:** наличие (все / есть / нет) и диапазон цены. Плюс неявный третий — **совместимость** с уже выбранным.
- **Сортировки:** название А-Я / Я-А, цена по возрастанию / убыванию.
- **CRUD товаров:** форма с валидацией, динамические поля совместимости по категории, загрузка картинки, подсказки-плейсхолдеры по категории.
- **Сборка:** выбрать товар → слот заполняется; повторный клик по слоту — убрать; «Очистить сборку»; прогресс в % и «Заполнено категорий: N из 10».
- **Сводка:** построчно по категориям + «Итого (N шт.)» с суммой; открывается только при 10/10, иначе — сообщение об ошибке.
- **Побочные эффекты:** товар убрали из наличия → он вылетает из сборки; перенесли в другую категорию → освобождается старый слот.
- **UX:** тосты, модалки, гамбургер-меню, закрытие по Esc, счётчики «Всего / В категории / Найдено».

### 2.4 Найденные особенности и дефекты исходника

| # | Наблюдение | Решение в новой версии |
|---|---|---|
| 1 | `configurator.html:42` — лишний символ `>` в разметке | Не переносится |
| 2 | Профили совместимости привязаны **к имени** товара — переименование молча ломает совместимость | Поля совместимости лежат **на строке товара** |
| 3 | `storageType` и `powerRequirement` есть в данных, но отсутствуют в форме → не редактируются | Решение в [Q5](#12-открытые-вопросы) |
| 4 | `updateProgress()` вызывает `saveData()` — запись на каждое обновление UI | Прогресс вычисляется, ничего не сохраняет |
| 5 | Картинки как data URL в `localStorage` → потолок ~5 МБ | `byte[]` в PostgreSQL |
| 6 | Имена файлов с пробелами и кириллицей | Уходят в БД, имена становятся неважны |
| 7 | `state.nextProductId` пересчитывается в `repairData` | `identity` в PostgreSQL |
| 8 | Лендинг на английском, конфигуратор на русском | Решение в [Q6](#12-открытые-вопросы) |
| 9 | `KB.state` — глобальный мутабельный объект | Состояние в query string + БД |

---

## 3. Целевая архитектура

### 3.1 Стек (согласовано)

| Слой | Решение | Версия |
|---|---|---|
| Платформа | .NET | 10.0 (SDK 10.0.113) |
| Веб-фреймворк | ASP.NET Core **MVC + Razor Views** | 10.0 |
| UI-фреймворк | **Bootstrap** (из шаблона, не удаляем) | 5.3.3 |
| ORM | EF Core | 10.0.14 |
| БД | PostgreSQL | 18.6 |
| Драйвер | `Npgsql.EntityFrameworkCore.PostgreSQL` | 10.0.3 |
| Валидация | DataAnnotations + **FluentValidation** | 12.2.0 |
| Клиентские библиотеки | jQuery + jquery-validation-unobtrusive (из шаблона) | 3.7.1 |
| Тесты | xUnit + coverlet | 2.9.3 |
| CSS | Тема поверх Bootstrap в `site.css` | — |

> **Bootstrap остаётся.** Вёрстка переносится **на Bootstrap-компоненты**, а фирменный вид kora-pc (графит + медь) сохраняется через переопределение CSS-переменных Bootstrap. Это принципиальное решение: учимся на штатном стеке ASP.NET-шаблона, а не тащим ручной CSS.

### 3.2 Структура решения

```ini
kora-pc-ASP-.Net-Core/
├─ docs/
│  └─ MIGRATION-PLAN.md          ← этот файл
├─ KoraPc.slnx
├─ src/
│  └─ KoraPc.Web/
│     ├─ Controllers/
│     │  ├─ HomeController.cs        — лендинг
│     │  ├─ BuilderController.cs     — конфигуратор, сборка, сводка
│     │  └─ ProductsController.cs    — CRUD товаров
│     ├─ Models/                     — доменные сущности
│     │  ├─ Category.cs
│     │  ├─ Product.cs
│     │  ├─ Build.cs
│     │  └─ BuildItem.cs
│     ├─ Pages/                      — view-модели (стиль Lesson4: XxxPage / RequestXxx / ResponseXxx)
│     │  ├─ BuilderIndexPage.cs
│     │  ├─ RequestBuilderIndex.cs
│     │  ├─ ProductCard.cs
│     │  ├─ ProductFormPage.cs
│     │  └─ BuildSummaryPage.cs
│     ├─ Validation/                 — FluentValidation-валидаторы
│     │  ├─ ProductFormValidator.cs
│     │  └─ BuildValidator.cs
│     ├─ Data/
│     │  ├─ KoraDbContext.cs
│     │  ├─ IKoraRepository.cs
│     │  ├─ KoraRepository.cs
│     │  ├─ Migrations/
│     │  └─ Seed/catalog.json
│     ├─ Services/
│     │  ├─ CatalogService.cs        — поиск/фильтр/сортировка/пагинация
│     │  ├─ BuildService.cs          — сборка, прогресс, сводка
│     │  └─ CompatibilityService.cs  — правила совместимости
│     ├─ ViewComponents/             — Lesson7
│     │  ├─ ProductCardViewComponent.cs
│     │  ├─ CategoryListViewComponent.cs
│     │  └─ BuildProgressViewComponent.cs
│     ├─ Views/
│     │  ├─ Home/Index.cshtml
│     │  ├─ Builder/Index.cshtml
│     │  ├─ Products/Create.cshtml · Edit.cshtml · Delete.cshtml
│     │  ├─ Shared/_Layout.cshtml · _LayoutBuilder.cshtml
│     │  ├─ Shared/Components/ProductCard/Default.cshtml
│     │  └─ Shared/Components/CategoryList/Default.cshtml
│     ├─ wwwroot/
│     │  ├─ lib/                     — Bootstrap, jQuery (не трогаем)
│     │  ├─ css/site.css             — тема kora поверх Bootstrap
│     │  ├─ js/builder.js            — тонкий слой UX
│     │  └─ images/                  — логотип, иконки, исходники сид-фото
│     ├─ appsettings.json
│     ├─ appsettings.Development.json
│     └─ Program.cs
└─ tests/
   └─ KoraPc.Tests/                  — xUnit
```

**Почему не слои в отдельных сборках:** для переноса достаточно **одного веб-проекта** с папками по слоям — как в Lesson4/Lesson6. Разделение на `KoraPc.Domain` + `KoraPc.Infrastructure` — опция на будущее.

### 3.3 Поток запроса (вместо `KB.state`)

```ini
Браузер ──GET /builder?category=3&q=asus&stock=in&min=0&max=20000&sort=price-asc
   │                        │
   │                        └─ query string = единственный источник UI-состояния
   ▼
BuilderController.Index(RequestBuilderIndex request)
   ├─ CatalogService.GetPageAsync(request)   ── Repository ── EF Core ── PostgreSQL
   ├─ BuildService.GetOrCreateAsync(cookie)  ─ Build + BuildItem
   ├─ CompatibilityService.FilterCompatible(...)
   └─ BuilderIndexPage ── Razor + View Components ── HTML
```

Состояние интерфейса не хранится в памяти сервера — оно в URL: ссылку можно переслать, страница переживает F5 и кнопку «Назад».

---

## 4. Карта переноса: JS-модуль → C#

| Исходник (`js/`) | Что делает | Куда переезжает |
|---|---|---|
| `config.js` | Справочники, сид, `KB.state` | `Category` + `Data/Seed/catalog.json`; состояние → query string |
| `store.js` | `localStorage`: save / load / repair | `KoraDbContext`, `KoraRepository`; целостность держат FK |
| `utils.js` | Поиск по id, цена, экранирование, подсветка | EF-запросы; `formatPrice` → C#-расширение; `highlightMatch` → `IHtmlHelper`-расширение; экранирование — Razor |
| `render.js` | Отрисовка DOM | Razor + **View Components** |
| `catalog.js` | Поиск, фильтры, сортировки, CRUD, сборка, совместимость | `CatalogService`, `CompatibilityService`, `BuildService`, `ProductsController` |
| `form.js` | Форма, поля совместимости, валидация, картинка | `ProductFormPage` + `ProductFormValidator` (FluentValidation) + `IFormFile` |
| `ui.js` | Тосты, модалки, меню | Bootstrap `modal` / `toast` / `dropdown` + `TempData` |
| `app.js` | События, инициализация | Razor-формы + `wwwroot/js/builder.js` |

**Что исчезает:** `KB.*`, `localStorage`, `JSON.stringify/parse`, ручная сборка HTML-строк, `escapeHtml`.

---

## 5. Модель данных

### 5.1 Сущности

```ini
Category 1 ─────< N Product 1 ─────< N BuildItem >───── N Build
                                                          ▲
                                   cookie kora.build ──────┘
        Ограничение: UNIQUE (BuildId, CategoryId)
```

**Category** — `Id`, `Name`, `SortOrder`, `Icon` (эмодзи-заглушка карточки)

**Product** — `Id`, `Name`, `CategoryId`, `Price` (`numeric(12,2)`), `Brand`, `Description`,
`InStock`, `PhotoBytes` (`byte[]?`), `PhotoContentType` (`string?`), `CreatedAt`, `UpdatedAt`,
поля совместимости:

| Поле | Тип | Категории |
|---|---|---|
| `Socket` | `string?` | 1 (CPU), 3 (MB) |
| `SupportedSockets` | `text[]` | 2 (Cooler) |
| `MemoryType` | `string?` | 3 (MB), 4 (Memory) |
| `FormFactor` | `string?` | 3 (MB) |
| `SupportedFormFactors` | `text[]` | 7 (Case) |
| `Wattage` | `int?` | 8 (PSU) |
| `RecommendedPsuWattage` | `int?` | 6 (GPU) |
| `StorageType` | `string?` | 5 (Storage) |
| `PowerRequirement` | `int?` | 6 (GPU) |

**Build** — `Id` (Guid), `CreatedAt`, `UpdatedAt`

**BuildItem** — `Id`, `BuildId` (FK), `CategoryId` (FK), `ProductId` (FK); `UNIQUE (BuildId, CategoryId)`

### 5.2 Совместимость: обычные колонки, а не JSONB

Первая версия плана предполагала `jsonb` + owned-сущность. **Отказались:** owned-JSON — технология вне курса P422, а полей всего девять. Простые nullable-колонки читаются в любой момент, фильтруются LINQ и не требуют специальной конфигурации EF.

Для двух «списочных» полей (`SupportedSockets`, `SupportedFormFactors`) используем `List<string>` — Npgsql штатно отображает его в PostgreSQL-массив `text[]`.

> **Альтернатива** (если массивы окажутся неудобны): дочерние таблицы `ProductSupportedSocket` / `ProductSupportedFormFactor`. Держим в уме, но не вводим без причины.

### 5.3 Активная сборка (согласовано)

- В cookie `kora.build` — Guid сборки (`HttpOnly`, `SameSite=Lax`, 1 год).
- Нет cookie или записи в БД → создаём новую `Build` при первом визите.
- Каждый посетитель получает свою сборку без авторизации.
- Переход на аккаунты ([Q1](#12-открытые-вопросы)) позже заменит cookie на `UserId` — структура БД готова.

### 5.4 Изображения (согласовано)

Ровно как в **Lesson6**: `IFormFile` → `byte[]` → колонка в PostgreSQL → `data:image/...;base64,...` в разметке.

- Сид-фото 50 товаров на старте читаются из `wwwroot/images/products/` и кладутся в БД (`DatabaseSeeder`).
- Статические копии остаются в репозитории как **источник сида**, а не как способ отображения.
- `PhotoContentType` хранит MIME — иначе base64 нельзя корректно отдать.
- Плюс: одно хранилище, ничего не теряется при переносе, нет работы с файловой системой.

### 5.5 Сид-данные

`Data/Seed/catalog.json` — 10 категорий + 50 товаров с полями совместимости. Загружается `DatabaseSeeder` при пустой таблице. JSON, а не `HasData`: контент правится без пересборки миграций.

---

## 6. Маршруты и контракты

| Метод | URL | Назначение | Ответ |
|---|---|---|---|
| GET | `/` | Лендинг | `Home/Index` |
| GET | `/builder?category={id}&q=&stock={all\|in\|out}&min=&max=&sort={...}` | Конфигуратор | `Builder/Index` |
| POST | `/builder/select` | Выбрать товар в сборку | 302 → `returnUrl` |
| POST | `/builder/remove` | Снять выбор с категории | 302 → `returnUrl` |
| POST | `/builder/reset` | Очистить всю сборку | 302 → `returnUrl` |
| GET | `/builder/summary` | Сводка сборки | `Builder/Summary` |
| GET | `/products/create` | Форма добавления | `Products/Create` |
| POST | `/products/create` | Создать товар | 302 / форма с ошибками |
| GET | `/products/{id}/edit` | Форма редактирования | `Products/Edit` |
| POST | `/products/{id}/edit` | Сохранить | 302 / форма с ошибками |
| GET | `/products/{id}/delete` | Подтверждение удаления | `Products/Delete` |
| POST | `/products/{id}/delete` | Удалить | 302 → `/builder` |

**Правила:**

- Все POST — через `<form method="post">` с antiforgery-токеном (в Razor включено по умолчанию).
- Каждый POST возвращает **Post/Redirect/Get**; параметры фильтра едут в `returnUrl`.
- Никакой мутации данных на GET.

---

## 7. Движок совместимости (спецификация)

Порт `KB.isProductCompatibleWithCurrentBuild`.

**Правило-исключение:** товар, уже выбранный в своей категории, всегда совместим сам с собой.

| Категория кандидата | Проверка | Условие несовместимости |
|---|---|---|
| 1. CPU | сокет с материнской платой | `cpu.Socket != mb.Socket` |
| 1. CPU | сокет с кулером | `!cooler.SupportedSockets.Contains(cpu.Socket)` |
| 2. Cooler | поддержка сокета CPU | `!cooler.SupportedSockets.Contains(cpu.Socket)` |
| 2. Cooler | поддержка сокета материнской платы | `!cooler.SupportedSockets.Contains(mb.Socket)` |
| 3. Motherboard | сокет с CPU | `mb.Socket != cpu.Socket` |
| 3. Motherboard | тип памяти | `mb.MemoryType != memory.MemoryType` |
| 3. Motherboard | кулер под сокет платы | `!cooler.SupportedSockets.Contains(mb.Socket)` |
| 3. Motherboard | форм-фактор в корпусе | `!case.SupportedFormFactors.Contains(mb.FormFactor)` |
| 4. Memory | тип памяти | `memory.MemoryType != mb.MemoryType` |
| 6. Video card | мощность БП | `psu.Wattage < gpu.RecommendedPsuWattage` |
| 7. Case | форм-фактор платы | `!case.SupportedFormFactors.Contains(mb.FormFactor)` |
| 8. Power supply | мощность БП | `psu.Wattage < gpu.RecommendedPsuWattage` |
| 5, 9, 10 | правил нет | — |

**Требования к реализации:**

- Чистая функция без БД и HTTP: `bool IsCompatible(Product candidate, BuildSelection selection)` — покрывается юнит-тестами.
- Плюс `IReadOnlyList<string> Explain(...)` с причинами несовместимости — для подсказок в UI.

---

## 8. Фронтенд: стратегия переноса

### 8.1 CSS: тема поверх Bootstrap

`style.css` **не переносится как есть**. Вместо 1504 строк ручного CSS собираем страницы из компонентов Bootstrap 5.3.3, а фирменный вид задаём через переопределение CSS-переменных.

**Что переопределяем в `site.css`** (ориентир — 150–250 строк):

```css
:root {
    --bs-body-bg: #1b1b1d;
    --bs-body-color: #f3efe7;
    --bs-primary: #b87333;
    --bs-border-color: #34343a;
    --bs-border-radius: 8px;
    --bs-font-sans-serif: 'Inter', system-ui, sans-serif;
    /* …остальная палитра kora из исходного :root */
}
```

**Таблица замен компонентов:**

| Исходник (kora-pc) | Приблизительно строк CSS | Bootstrap-замена |
|---|---:|---|
| `.header`, `.container` | ~60 | `navbar` + `container` |
| `.hero`, `.hero-content` | ~50 | `p-5` + `bg-body-tertiary` + `col-lg-7` |
| `.features-grid`, `.feature-card` | ~70 | `row row-cols-1 row-cols-md-2 row-cols-xl-4 g-4` + `card h-100` |
| `.builder` (sidebar + workspace) | ~40 | `container-fluid` + `row` + `col-lg-3` / `col-lg-9` |
| `.progress`, `.progress-fill` | ~30 | `progress` + `progress-bar` |
| `.category-list`, `.category-item` | ~80 | `list-group` + `list-group-item` + `.active` |
| `.btn*` | ~70 | `btn btn-primary / btn-outline-secondary / btn-danger` |
| `.toolbar`, `.search-box` | ~60 | `row g-2` + `input-group` + `form-select` |
| `.product-grid`, `.product-card` | ~120 | `row row-cols-*` + `card` + `card-body` + `badge` |
| `.modal*` | ~60 | Bootstrap `modal` + `modal-dialog` |
| `.message` (тосты) | ~30 | `.toast` + `position-fixed` |
| `.menu-dropdown` | ~40 | Bootstrap `dropdown` |
| `.form-*`, `.modal-footer` | ~80 | `form-control`, `form-select`, `form-label`, `invalid-feedback` |
| адаптив (2 `@media`) | ~40 | грид Bootstrap даёт из коробки |

**Что остаётся кастомным:** только то, чего нет в Bootstrap — слот выбранного товара в категории, счётчик прогресса в sidebar, подсветка `<mark>` в поиске.

### 8.2 JS: jQuery остаётся, но только по делу

Bootstrap bundle и jquery-validation уже подключены шаблоном — не удаляем.

| Было (kora-pc) | Стало |
|---|---|
| Ручная перерисовка сетки на каждый `input` | `GET`-форма + debounce ~300 мс в `builder.js` |
| Фильтры через `change` + ручной рендер | форма сабмитится сама |
| Модалки `slideDown/slideUp` | **Bootstrap modal** (`data-bs-toggle`) |
| Тосты `fadeIn/fadeOut` | **Bootstrap toast** + `TempData` |
| `window.confirm` | страница подтверждения `GET /products/{id}/delete` + POST |
| Переключение категорий без перезагрузки | ссылка `/builder?category=N` |
| Валидация формы в JS | **jquery-validation-unobtrusive** + серверная (FluentValidation) |

`wwwroot/js/builder.js` — ориентир **до 60 строк**: debounce поиска и автоотправка фильтров. Всё остальное — Bootstrap и Razor.

### 8.3 Ассеты

- 6 иконок `icons/` → `wwwroot/images/icons/`
- 50 фото `product_cards/` → `wwwroot/images/products/` (источник для сида, в БД кладутся `byte[]`)
- В БД имена файлов не важны — пробелы и кириллица перестают быть проблемой

---

## 9. Этапы работ

| Этап | Название | Статус | Оценка |
|---|---|---|---|
| 0 | Подготовка репозитория и стека | 🟡 | 0.5–1 д |
| 1 | Домен, EF Core, миграции, сид | ⬜ | 1–2 д |
| 2 | Лендинг на Bootstrap | ⬜ | 1 д |
| 3 | Каркас конфигуратора + View Components | ⬜ | 2 д |
| 4 | Движок совместимости | ⬜ | 1–2 д |
| 5 | Поиск, фильтры, сортировка | ⬜ | 1–2 д |
| 6 | Сборка и сводка | ⬜ | 1–2 д |
| 7 | CRUD товаров, валидация, фото | ⬜ | 2–3 д |
| 8 | UX-полировка и доступность | ⬜ | 1–2 д |
| 9 | Тесты | ⬜ | 1–2 д |
| 10 | Приёмка, документация, деплой | ⬜ | 1–2 д |

*Оценки — ориентир для одного разработчика.*

---

### Этап 0 — Подготовка репозитория и стека

**Статус:** 🟡 · **Цель:** рабочее окружение, актуальные пакеты, точка отсчёта в git.

**Сделано:**

- [x] `.gitignore` (`bin/`, `obj/`, `.vs/`, `.pgdata/`, `.tools/`, `.scratch/`)
- [x] Проект переименован: `kora-pc-ASP-.Net-Core` → **`KoraPc.Web`**, решение → `KoraPc.slnx`
- [x] `RootNamespace` убран — неймспейсы стали `KoraPc.Web.*` вместо `kora_pc_ASP_.Net_Core.*`
- [x] Пакеты: `Npgsql.EntityFrameworkCore.PostgreSQL` **5.0.7 → 10.0.3** (закрыта уязвимость `NU1903`)
- [x] Добавлен `Microsoft.EntityFrameworkCore.Design` 10.0.14
- [x] **Bootstrap сохранён** (5.3.3) — решение зафиксировано в [§3.1](#31-стек-согласовано)
- [x] Строка подключения `KoraDb` в `appsettings.Development.json`
- [x] `dotnet build` проходит, `dotnet run` отдаёт 200 на `/`

**Осталось (нужны права на `$HOME` и PostgreSQL):**

- [ ] Установить `dotnet-ef` глобально: `dotnet tool install --global dotnet-ef --version 10.0.14`
- [ ] Запустить PostgreSQL и создать роль/БД (команды — в сообщении к этапу)
- [ ] Первый коммит репозитория

**Готово, когда:** `dotnet ef --version` отвечает, `pg_isready` говорит `accepting connections`, база `kora_pc` создана.

---

### Этап 1 — Домен, EF Core, миграции, сид

**Статус:** ⬜ · **Цель:** данные живут в PostgreSQL.

**Работы:**

- [ ] Сущности `Category`, `Product`, `Build`, `BuildItem` ([§5.1](#51-сущности))
- [ ] `KoraDbContext` + `DbSet`-ы
- [ ] `IKoraRepository` / `KoraRepository` в стиле Lesson4 (EF-запросы внутри, `async`)
- [ ] Ограничения: `UNIQUE (BuildId, CategoryId)`, `numeric(12,2)`, `text[]` для списков, `ON DELETE CASCADE`
- [ ] Миграция `InitialCreate` (`dotnet ef migrations add`)
- [ ] `catalog.json` — 10 категорий + 50 товаров с полями совместимости
- [ ] `DatabaseSeeder`: категории, товары, чтение фото из `wwwroot/images/products` → `byte[]`
- [ ] Проверка: `SELECT count(*) FROM "Products"` → 50

**Готово, когда:** `dotnet ef database update` создаёт схему, сид наполняет базу.

---

### Этап 2 — Лендинг на Bootstrap

**Статус:** ⬜ · **Цель:** проверить тему Bootstrap до постройки сложного экрана.

**Работы:**

- [ ] `_Layout.cshtml`: Bootstrap 5.3.3, Inter, `site.css` с переопределёнными `--bs-*`
- [ ] `HomeController.Index` + `Views/Home/Index.cshtml`
- [ ] Hero: `container` + `row` + `col-lg-7`, заголовок «Seize the Means of Computation»
- [ ] CTA «Start Building» → `/builder` (`btn btn-primary btn-lg`)
- [ ] 4 карточки преимуществ: `row row-cols-1 row-cols-md-2 row-cols-xl-4 g-4` + `card`
- [ ] Футер в стиле Bootstrap
- [ ] Иконки в `wwwroot/images/icons`

**Готово, когда:** страница собрана из Bootstrap-компонентов, палитра kora сохранена, адаптив работает без единого `@media`.

---

### Этап 3 — Каркас конфигуратора + View Components

**Статус:** ⬜ · **Цель:** `/builder` отрисовывается сервером (без поиска и сборки).

**Работы:**

- [ ] `_LayoutBuilder.cshtml` — отдельный лейаут для конфигуратора (Lesson3)
- [ ] `BuilderController.Index` + `RequestBuilderIndex` + `BuilderIndexPage`
- [ ] Sidebar: `col-lg-3`, бренд, `progress` + `progress-bar`, «Заполнено категорий: N из 10»
- [ ] **`CategoryListViewComponent`** — `list-group` категорий со слотами
- [ ] **`ProductCardViewComponent`** — `card`: фото (base64) или эмодзи-заглушка, название, бренд, описание, цена, наличие, три кнопки
- [ ] **`BuildProgressViewComponent`** — прогресс и счётчик категорий
- [ ] Workspace: `col-lg-9`, тулбар-заглушка, `workspace-head` со счётчиками (`badge`)
- [ ] `formatPrice` → `21 500 ₽` (C#-расширение)

**Готово, когда:** все 10 категорий открываются, карточки рисуются компонентами, счётчики верны.

---

### Этап 4 — Движок совместимости

**Статус:** ⬜ · **Цель:** правила из [§7](#7-движок-совместимости-спецификация) работают как чистая логика.

**Работы:**

- [ ] `CompatibilityService.IsCompatible(product, selection)` — порт исходного метода
- [ ] `CompatibilityService.Explain(...)` — причины несовместимости
- [ ] `BuildSelection` — неизменяемый снимок сборки (`categoryId → Product`)
- [ ] Набросок тестов на каждое правило

**Готово, когда:** тесты покрывают все 12 правил и «правил нет» для категорий 5, 9, 10.

---

### Этап 5 — Поиск, фильтры, сортировка

**Статус:** ⬜ · **Цель:** `?category=3&q=asus&stock=in&min=0&max=20000&sort=price-asc` даёт нужную выборку.

**Работы:**

- [ ] `CatalogService.GetPageAsync(request)` — поиск по `Name + Brand + Description`
- [ ] Фильтры: наличие и диапазон цены
- [ ] Фильтрация по совместимости (неявный третий фильтр)
- [ ] Сортировки: название А-Я / Я-А, цена ↑ / ↓
- [ ] Валидация «max < min» — сообщение, а не пустой список
- [ ] Тулбар: `GET`-форма с `input-group`, `form-select`, `btn-outline-secondary`
- [ ] Подсветка совпадений `<mark>` через `IHtmlHelper`-расширение
- [ ] `builder.js`: debounce 300 мс
- [ ] Пагинация каталога по образцу Lesson4 ([Q7](#12-открытые-вопросы))

**Готово, когда:** поиск, оба фильтра и обе сортировки работают в комбинациях, состояние переживает F5.

---

### Этап 6 — Сборка и сводка

**Статус:** ⬜ · **Цель:** пользователь собирает ПК и видит итог.

**Работы:**

- [ ] `BuildService`: `GetOrCreateAsync`, `SelectAsync`, `RemoveAsync`, `ResetAsync`
- [ ] Cookie `kora.build` (`HttpOnly`, `SameSite=Lax`, 1 год)
- [ ] POST `/builder/select`, `/remove`, `/reset` + PRG с `returnUrl`
- [ ] Прогресс: процент и «N из 10»
- [ ] Слоты: обрезка названия до 12 символов + `…`
- [ ] Клик по заполненному слоту — снять выбор
- [ ] Карточка выбранного товара: `border-primary`, кнопка «Выбрано»
- [ ] «Выбрать» заблокирована для товаров не в наличии
- [ ] Несовместимый товар — тост с причиной из `Explain`
- [ ] «Завершить»: 10/10 → сводка, иначе тост «не хватает N категорий»
- [ ] Сводка: 10 строк + «Итого (N шт.)»
- [ ] «Очистить сборку» — с подтверждением

**Готово, когда:** можно собрать полный ПК, сумма верна, сборка переживает перезапуск.

---

### Этап 7 — CRUD товаров, валидация, фото

**Статус:** ⬜ · **Цель:** каталогом можно управлять из интерфейса.

**Работы:**

- [ ] `ProductFormPage` + `ProductFormValidator` (FluentValidation, Lesson5)
- [ ] Динамические поля совместимости по категории (`select`, `checkbox`-группа, `number`)
- [ ] Подсказки-плейсхолдеры по категории (порт `PRODUCT_FIELD_HINTS`)
- [ ] Загрузка фото: `IFormFile` → `byte[]` → БД (Lesson6); проверка типа и размера
- [ ] `ProductsController`: Create / Edit / Delete на Bootstrap-формах (`form-control`, `invalid-feedback`)
- [ ] Каскады: смена категории, снятие с наличия, удаление
- [ ] Клиентская валидация — `_ValidationScriptsPartial` (unobtrusive)
- [ ] Серверная валидация — источник истины

**Готово, когда:** можно добавить товар с фото, изменить категорию, удалить — сборка остаётся консистентной.

---

### Этап 8 — UX-полировка и доступность

**Статус:** ⬜ · **Цель:** интерфейс ощущается как исходник, но на штатном стеке.

**Работы:**

- [ ] Тосты через `TempData` + Bootstrap `toast`
- [ ] Модальные окна Bootstrap для формы товара
- [ ] Гамбургер-меню → Bootstrap `dropdown`
- [ ] `aria-*`, фокус, Esc (Bootstrap закрывает модалки сам)
- [ ] Адаптив — проверить на 1440 / 992 / 640 px
- [ ] Страница ошибок в стиле проекта
- [ ] Проверка контраста и клавиатурной навигации

**Готово, когда:** сценарий «добавить → выбрать → собрать → сводка» проходится только с клавиатуры.

---

### Этап 9 — Тесты

**Статус:** ⬜ · **Цель:** правила и выборки зафиксированы тестами.

**Работы:**

- [ ] Проект `tests/KoraPc.Tests` (xUnit 2.9.3) в решении
- [ ] `CompatibilityService`: по тесту на правило + граничные случаи
- [ ] `CatalogService`: поиск, фильтры, сортировки, `max < min`
- [ ] `ProductFormValidator`: обязательные поля, цена `<= 0`, поля совместимости
- [ ] Интеграционный тест: `GET /builder` → 200 и 5 карточек

**Готово, когда:** `dotnet test` зелёный, доменная логика покрыта ≥ 80%.

---

### Этап 10 — Приёмка, документация, деплой

**Статус:** ⬜ · **Цель:** проект можно показать и запустить не только на своей машине.

**Работы:**

- [ ] Пройти [чек-лист паритета](#10-чек-лист-паритета)
- [ ] `README.md`: стек, скриншоты, запуск, миграции
- [ ] Секреты не в репозитории (`appsettings.Production.json` / переменные окружения)
- [ ] `dotnet publish -c Release`
- [ ] *(опционально)* `Dockerfile` + `docker-compose.yml`
- [ ] Прогон «с нуля» на чистой БД

**Готово, когда:** новый человек клонирует репозиторий, выполняет три команды из README и получает работающий сайт.

---

## 10. Чек-лист паритета

### Лендинг
- [ ] Hero с заголовком «Seize the Means of Computation»
- [ ] Кнопка «Start Building» ведёт в конфигуратор
- [ ] 4 карточки преимуществ с иконками
- [ ] Футер с копирайтом и контактом

### Каталог
- [ ] 10 категорий в фиксированном порядке
- [ ] 50 товаров, с фото
- [ ] Счётчики «Всего / В категории / Найдено»
- [ ] Поиск по названию, бренду и описанию
- [ ] Подсветка совпадений
- [ ] Фильтр по наличию (3 варианта)
- [ ] Фильтр по диапазону цены
- [ ] Предупреждение «максимальная цена меньше минимальной»
- [ ] 4 сортировки
- [ ] «Сбросить фильтры»
- [ ] «Товары не найдены» на пустом результате

### CRUD
- [ ] Добавление с валидацией
- [ ] Редактирование, включая смену категории
- [ ] Удаление с подтверждением
- [ ] Загрузка изображения
- [ ] Подсказки по категории
- [ ] Поля совместимости зависят от категории
- [ ] Ошибки валидации на месте

### Сборка
- [ ] Выбор товара в категорию
- [ ] Снятие выбора по клику на слот
- [ ] Полная очистка сборки
- [ ] Прогресс в % и «N из 10»
- [ ] Выбранная карточка выделена
- [ ] Нельзя выбрать товар не в наличии
- [ ] Нельзя выбрать несовместимый (+ причина)
- [ ] Сводка только при 10/10
- [ ] Итоговая сумма верна
- [ ] Сборка переживает перезапуск

### Данные
- [ ] PostgreSQL вместо `localStorage`
- [ ] Фото в БД (`byte[]`)
- [ ] Удаление товара не оставляет «висячих» слотов
- [ ] Цены — `numeric`

### Стек
- [ ] Bootstrap используется как основа вёрстки, ручного CSS минимум
- [ ] Технологии из референса P422 (MVC, DI, EF Core, FluentValidation, View Components, xUnit)
- [ ] Ничего лишнего сверх тем курса без записи в §12

---

## 11. Риски и подводные камни

| Риск | Влияние | Снижение |
|---|---|---|
| Переписывание CSS на Bootstrap съест больше времени, чем перенос копией | Затягивание этапа 2–3 | Сначала собрать лендинг и один экран конфигуратора, оценить; при перерасходе — точечно оставить кастомный CSS |
| Bootstrap «съест» фирменный вид | «Не похоже на мой сайт» | Тема через `--bs-*` + сверка трёх ширин на [Этапе 2](#этап-2--лендинг-на-bootstrap) |
| Тема курса не покрывает нужную технологию | «Вылезли за рамки» | Правило §1.4: фиксировать в §12 и решать явно |
| Сид-фото в БД раздувают страницу base64 | Медленная отрисовка | В категории всего 5 карточек; при необходимости — кэш и уменьшение фото |
| `List<string>` → `text[]` неудобно в LINQ-фильтрах | Сложные запросы | Фильтрация совместимости всё равно в памяти на 5 товарах |
| Cookie-based сборка теряется при очистке cookies | Потеря сборки | Осознанно; решается вместе с [Q1](#12-открытые-вопросы) |
| Смешанная локализация | Непрофессионально для портфолио | [Q6](#12-открытые-вопросы) |
| Локальная БД у каждого своя (порт/пароль) | «У меня не запускается» | Параметры подключения только в `appsettings.Development.json` + README |

---

## 12. Открытые вопросы

| # | Вопрос | Варианты | Решение |
|---|---|---|---|
| **Q1** | Авторизация | A) нет, cookie-сборка; B) аккаунты | ❓ Рекомендую A; БД готова к переходу |
| **Q2** | Клиентская валидация | A) unobtrusive jQuery из шаблона; B) только серверная | ✅ **A** — jQuery остаётся по решению от 2026-11-17 |
| **Q3** | Хранение совместимости | A) колонки + `text[]`; B) JSONB | ✅ **A** — JSONB вне рамок курса |
| **Q4** | Переименование проекта | A) `KoraPc.Web`; B) как было | ✅ **A** — выполнено в этапе 0 |
| **Q5** | `storageType` / `powerRequirement` | A) добавить в форму; B) убрать | ❓ Нужны ли в правилах? Сейчас не участвуют |
| **Q6** | Язык интерфейса | A) всё по-русски; B) всё по-английски; C) смешанный | ❓ Для портфолио лучше единообразие |
| **Q7** | Пагинация каталога | A) не нужна, 5 товаров; B) сделать как Lesson4 | ❓ Правило есть, но при 5 товарах избыточно |
| **Q8** | Деплой | A) локально; B) VPS; C) Docker Compose | ❓ Влияет на [Этап 10](#этап-10--приёмка-документация-деплой) |
| **Q9** | Где взять 50 сид-фото | A) из репозитория `kora-pc`; B) сгенерировать плейсхолдеры | ❓ По умолчанию тянем из `kora-pc` |

---

## 13. Журнал изменений

| Дата | Версия | Что изменилось |
|---|---|---|
| 2026-11-14 | v0.1 | Создан план: анализ `kora-pc`, согласованы MVC + Razor + PostgreSQL |
| 2026-11-17 | v0.2 | **Bootstrap остаётся** и становится основой вёрстки (CSS переписывается на компоненты + тема через `--bs-*`). Старое ТЗ отменено, новые рамки — курс `P422_ASP.NET`. JSONB заменён на обычные колонки + `text[]`. Фото — `byte[]` в БД (Lesson6). Проект переименован в `KoraPc.Web`. Добавлены View Components и FluentValidation в этапы |
| 2026-11-17 | v0.3 | Добавлено содержание (TOC) в стиле заметок Zettelkasten; все внутренние ссылки проверены |

---

## Приложение A. Что потребуется от исходника при переносе

Клонировать эталон рядом с проектом (только для чтения, в коммиты не попадает):

```bash
git clone https://github.com/sigma666-solo/kora-pc.git ../kora-pc
git clone https://github.com/thebrokenblow/P422_ASP.NET.git ../P422_ASP.NET
```

| Откуда в `kora-pc` | Куда в проекте | Как |
|---|---|---|
| `icons/*` | `wwwroot/images/icons/` | копия |
| `product_cards/**/*` | `wwwroot/images/products/` | копия (источник сида) |
| `js/config.js` → `SEED_CATALOG` | `Data/Seed/catalog.json` | конвертация в JSON |
| `js/config.js` → `PRODUCT_COMPATIBILITY` | поля совместимости в том же JSON | слияние по имени товара, **один раз** |
| `css/style.css` → палитра | `wwwroot/css/site.css` | только `:root`-переменные и точечные модификаторы |
| `index.html`, `configurator.html` | `Views/Home/Index.cshtml`, `Views/Builder/Index.cshtml` | переверстать на Bootstrap |
