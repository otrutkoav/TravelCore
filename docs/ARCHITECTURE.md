# Архитектура TravelCore workspace

## Назначение и приоритет

Документ задаёт общие правила для всех сервисов workspace. Детальные документы
конкретного сервиса дополняют его. При противоречии действует более конкретное правило,
если оно не нарушает границы владения данными и зависимостей из этого документа.

Основные источники:

- [`../TourCore/ARCHITECTURE.md`](../TourCore/ARCHITECTURE.md) — архитектура Core;
- [`../TourCore/docs/CODING-STYLE.md`](../TourCore/docs/CODING-STYLE.md) — стиль кода;
- [`../TourCore/docs/SERVICE-TEMPLATE-V1.md`](../TourCore/docs/SERVICE-TEMPLATE-V1.md) — шаблон сервиса;
- [`architecture/SERVICE-AUDIT-2026-11-24.md`](architecture/SERVICE-AUDIT-2026-11-24.md) — зафиксированный аудит;
- README каждого deployable-сервиса — его локальный запуск и публичный контракт.

## Карта системы

| Компонент | Ответственность | Владелец данных |
|---|---|---|
| `TourCore.Admin.Api` | Управление Catalog и Product | `TourCoreDbContext`, таблицы Catalog/Product |
| `TourCorePricing` | Ценовые пакеты, блоки и цены услуг | `PricingDbContext`, таблицы Pricing |
| `TourCoreIdentity` | Пользователи, роли и OAuth 2.0/OIDC | Отдельная `TourCoreIdentityDb` на общем PostgreSQL-инстансе |
| `TourCoreSearch` | Оркестрация публичного поиска и расчёта предложений | Авторитетных данных не хранит |
| `Frontend/apps/backoffice` | Back Office для справочников, туров, цен и управления пользователями | Не владеет данными |
| `Frontend/apps/search` | Пользовательский поиск | Не владеет данными |

`TourCore` и Pricing физически используют общую PostgreSQL-базу, но логически владеют
разными таблицами и миграциями. Общая БД не разрешает произвольный доступ к таблицам
другого контекста.

Identity использует отдельную логическую `TourCoreIdentityDb` и собственную учётную
запись PostgreSQL. Решение и переход с development issuer зафиксированы в
[`ADR-002`](architecture/decisions/ADR-002-identity-persistence-and-oidc.md).

## Рабочие места

Back Office объединяет работу сотрудников в одном Vue-приложении. Каталоги,
туры, ценообразование и управление учётными записями используют общий вход,
меню и маршрутизатор. Будущие разделы квот, стоп-продаж, путёвок и интеграций
подключаются как модули. Search UI отвечает за поиск и бронирование. Личный
кабинет покупателя и агента запланирован как отдельное приложение.

Цены находятся в `Frontend/apps/backoffice/src/modules/pricing`. Экраны загружаются
по маршрутам `#/pricing/...`. Вызовы Catalog и Pricing используют соответствующие
клиенты из `src/api/http.ts`. Объединение интерфейсов сохраняет границы API,
права и владение данными. Отдельный сервер интерфейса цен больше не нужен.

### Границы Frontend

Back Office и Search собираются независимо. Код одного приложения не импортирует
исходники другого. В Back Office маршрутизатор связывает модули, а общие адаптеры
API предоставляют данные нескольким разделам. Состояние конкретного сценария
принадлежит его модулю. Search сохраняет собственные публичные API и маршруты.

[Стандарт Frontend](../Frontend/ARCHITECTURE.md) описывает размещение кода,
зависимости, жизненный цикл запросов и совместимость существующих экранов.
Обе цели CI запускают [проверку импортов](../Frontend/tests/architecture.test.mjs)
перед проверкой типов и сборкой.

## Направление зависимостей

```text
UI -> HTTP API

API -> Application + Contracts + Infrastructure
Infrastructure -> Application + Domain (+ Contracts при необходимости адаптера)
Application -> собственные Domain + Contracts + общие building blocks
Domain -> стабильные общие примитивы или без project references
Contracts -> стабильные общие примитивы или без project references
```

Запрещены:

- `Domain -> Application/Infrastructure/API`;
- `Application -> Infrastructure/API`;
- `Contracts -> Domain/Application/Infrastructure/API`;
- `Infrastructure -> API`;
- ссылка одного контекста на Domain/Application другого;
- бизнес-логика в controller, middleware, EF configuration или UI.

## Повторное использование архитектурных механизмов

Перед созданием общего механизма проверяется реализация в `TourCore`.
`TourCore.Application.BuildingBlocks` является эталоном для query specifications,
пагинации и сортировки. Новый сервис может иметь локальную копию механизма только
если solutions остаются намеренно независимыми; семантика и тесты должны совпадать,
а причина независимости фиксируется в README или ADR.

Нельзя поддерживать одновременно два разных способа решения одной задачи внутри
сервиса. Миграция на новый механизм завершается удалением старого либо документированным
переходным периодом.

Host-level механизмы, общие для независимых solutions, находятся в
`TourCore.ServiceDefaults`. API могут зависеть от него; Domain, Contracts, Application
и Infrastructure зависеть от него не должны. Сейчас пакет владеет едиными настройками
структурированных JSON-логов, trace scope, заголовком `X-Trace-Id` и итоговой записью
HTTP-запроса.

## Стандарт HTTP API

### Контракты

- Новые маршруты версионируются: `/api/v1/...`.
- Несовместимое изменение создаёт новую версию; существующее поведение не меняется
  молча.
- DTO не раскрывают EF entities и внутреннее состояние агрегатов.
- Входные HTTP-модели туров и типов туров находятся в `TourCore.Product.Contracts`;
  API отображает их в Application commands/queries. Application-типы не являются
  публичным контрактом этих endpoints.
- Ошибка содержит стабильные `Code`, `Message` и опциональные `Details`.
- Канонический envelope бизнес-API содержит `Code`, `Message`, опциональные `Details`
  и обязательный `TraceId`. Регистр JSON сохраняется совместимым с текущей версией API.
- Ошибки model binding и автоматической MVC validation проходят через общий
  `AddTravelCoreModelValidation` и возвращают `400 validation_error`. Контекст может
  сохранять собственную форму элементов `Details` для совместимости клиента.
- OAuth endpoint `/connect/token` возвращает стандартный OAuth error и не оборачивается
  в бизнес-envelope, включая ошибки model binding (`invalid_request`).
- Создание возвращает `201 Created` и location; удаление — `204 No Content`.
- В Admin API ошибки привязки модели и ошибки из middleware используют
  одинаковый регистр полей JSON, включая `Code` и `TraceId`.
- CancellationToken проходит от controller до I/O.

### Списки

Общий pipeline выполняется в следующем порядке:

```text
Authorize -> Bind/validate -> Filter -> Count -> Order -> Stable ThenBy(Id)
          -> Skip -> Take -> Project -> Materialize
```

- Растущие списки не возвращаются без ограничения.
- Page начинается с 1; page size имеет default и server-side maximum.
- Sort field разрешается единственным `SortDefinition<TEntity>` с типизированными
  expression trees.
- Неизвестное поле/направление отклоняется validation error либо обрабатывается единым,
  документированным default-поведением всего API.
- `Comment` и другие явно несортируемые поля не входят в sort definition.
- Ссылочные значения (`ServiceTypeId`, `SeasonId`, `SPOTypeId`) по умолчанию сортируются
  по ID. UI может отображать имя, не меняя серверную семантику.

### Изменения данных

- Инварианты находятся в Domain; orchestration и reference validation — в Application.
- Все изменения одного бизнес-сценария сохраняются атомарно.
- Для конкурентно редактируемых сущностей предусматривается optimistic concurrency
  (`xmin`/row version/ETag) и `409 Conflict`; добавление выполняется по мере появления
  совместного редактирования, а не заменяется silent last-write-wins.
- Все изменения агрегата тура используют `Tour.Revision` как явный version token:
  клиент возвращает прочитанную ревизию в команде, Application отклоняет устаревшую
  форму, а EF Core включает исходную ревизию в условие `UPDATE`. Успешные мутации
  состава возвращают `X-Tour-Revision`; ранний и поздний конфликты имеют стабильный
  код `tour_revision_conflict` и статус `409 Conflict`.
- Редактирование `Hotel` использует тот же compare-and-swap подход: публичный
  `UpdateHotelRequest.Revision` отображается в `ExpectedRevision`, Domain увеличивает
  ревизию при каждом успешном обновлении, а EF Core проверяет исходное значение.
  Ранний и поздний конфликты возвращают `409 hotel_revision_conflict`.
- Географические справочники `Country`, `Region`, `City` и `Resort` используют тот же
  контракт: публичный update request передаёт `Revision`, Application сравнивает её до
  изменения, Domain увеличивает значение, а EF Core закрывает гонку concurrency token.
  Конфликты возвращают стабильные коды `<entity>_revision_conflict` и статус `409`.
- Гостиничные справочники категорий отелей и номеров, типов номеров, питания,
  размещения и правил размещения также используют публичную `Revision`, раннюю
  Application-проверку и EF Core concurrency token.
- Авиационные справочники `AirClass`, `Aircraft`, `Airline`, `Airport`,
  `Charter` и `CharterSeason` используют тот же контракт с публичной `Revision`,
  ранней Application-проверкой и поздней EF Core-проверкой гонки.
- Автобусные справочники `BusTransfer`, `BusTransferPoint` и `BusSchedule`
  также передают публичную `Revision` и защищены ранней и поздней проверкой гонки.
- Железнодорожные справочники `RailwayTransfer` и `TrainSchedule` используют тот
  же публичный контракт `Revision` и двухуровневую проверку конкурентного изменения.
- Справочники `Transfer` и `TransferDirection` используют публичную `Revision`,
  раннюю Application-проверку и EF Core concurrency token.
- `Transport`, `VehiclePlan` и `SeatingCell` используют тот же concurrency-контракт.
- Финансовые справочники `Rate` и `RealCourse` защищены тем же concurrency-контрактом.
- `ServiceType` использует публичную `Revision`, раннюю Application-проверку и
  EF Core concurrency token.
- Поздние EF Core concurrency-конфликты преобразуются в стабильные API-коды через
  единый типизированный `ConcurrencyConflictRegistry` в PostgreSQL Infrastructure.
  `UnitOfWork` не содержит проверок конкретных Domain-типов; новая конкурентно
  редактируемая сущность добавляет одну регистрацию с существующими Application
  error code/message. Для неизвестного типа сохраняется общий `concurrency_conflict`.
- State transition оформляется отдельным use case, если имеет аудит или правила.

## Данные и границы контекстов

- Сервис владеет своими таблицами, EF mappings и migrations.
- Межконтекстный ID не становится физическим FK в чужую модель без решения о совместном
  владении.
- Текущие прямые SQL-проверки Pricing против таблиц Catalog являются переходным долгом.
  Новые такие проверки запрещены; существующие заменяются Catalog read contract/API
  или локальной проекцией перед физическим разделением БД.
- Search читает данные через публичные HTTP-контракты и не подключается напрямую к
  DbContext других сервисов.
- Read model, cache, broker и второй storage добавляются только с описанием владельца,
  согласованности, восстановления и эксплуатационной необходимости.

## Интеграции и Search

- Межсервисные клиенты получают machine identity; пользовательский JWT не подменяет
  техническую учётную запись.
- TLS validation не отключается вне локального Development.
- HTTP clients имеют timeout, cancellation, traces и контролируемые retry только для
  безопасных идемпотентных операций.
- Массовое чтение выполняется batch endpoint/read model, а не N+1 цепочкой запросов.
- Cache имеет TTL, лимит размера, invalidation и не сохраняет faulted/cancelled tasks.
- Публичный Search защищается rate limiting и ограничениями сложности запроса.

### Текущий статус Search

Оптимизация производительности Search, устранение N+1, проектирование batch endpoints,
read model и production cache **не входят в текущий этап архитектурной стабилизации**.
Контур расчёта ещё не завершён для всех классов услуг, а итоговая модель построения и
расчёта предложений не определена. Текущая реализация остаётся development-реализацией
и будет пересмотрена целиком после стабилизации функциональной модели поиска.

До этого момента в Search исправляются только проблемы, не зависящие от будущего
алгоритма: утечки секретов, небезопасная TLS-конфигурация, корректная отмена запросов,
базовая наблюдаемость и другие непосредственные security/correctness дефекты.

## Identity и безопасность

- Admin и Pricing являются JWT resource servers и авторизуют через policies.
- Identity использует ASP.NET Core Identity и OpenIddict. EF-модель и миграции
  находятся в TourCore.Identity.Infrastructure. Регистрация клиентов выполняется явно.
- Для Admin доступны Authorization Code + PKCE, Client Credentials и отзыв refresh-токенов.
  До production нужны миграция Pricing и Search и ротация ключей.
  Совместимый JWT issuer работает только в Development.
- Управление пользователями выделено в Identity.Contracts и Identity.Application.
  Доступ требует аудиторию TourCore.Identity.Api, scope identity.manage и роль
  IdentityAdmin с повторной проверкой в БД. Изменения доступа проверяют версию,
  обновляют security stamp и фиксируют исполнителя в журнале в одной транзакции.
- Admin UI использует один клиент admin-ui с PKCE и ротацией refresh-токенов.
  Токен для двух доверенных API имеет аудитории TourCore.Admin.Api и TourCore.Identity.Api.
  Admin API проверяет at+jwt через HTTPS Authority. Выход отзывает токены в Identity
  и завершает cookie-сеанс. Автономная проверка в Admin API допускает уже выданный
  JWT до истечения срока. Ограничения Development для Pricing и Search описаны в ADR-002.
- Пользователь меняет собственный пароль
  с подтверждением текущего. IdentityAdmin после повторного подтверждения пароля
  выдаёт код другому пользователю. Срок кода ASP.NET Core Identity — 15 минут.
  Восстановление локального admin через терминал ограничено Development и loopback.
- Секреты не находятся в tracked configuration. Development secrets также выносятся
  в user-secrets/environment, если дают реальный доступ к сервису.
- Login, token и публичные ресурсоёмкие endpoints имеют rate limiting.
- Логи не содержат токены, пароли и чувствительные входные данные.

## Host и эксплуатация

Каждый deployable host обязан иметь:

- минимальный composition root без бизнес-логики;
- typed Options и `ValidateOnStart` для обязательной конфигурации;
- структурированные логи с trace correlation;
- OpenTelemetry для ASP.NET Core, HTTP и persistence по применимости;
- `/health/live` и `/health/ready` для обязательных зависимостей;
- отдельный контролируемый запуск миграций;
- корректную обработку request cancellation;
- Swagger/OpenAPI для Development и документированные auth requirements.

## Тестовая стратегия

### Переносимый CI

Локальная проверка и CI используют [одну точку входа](../scripts/ci/verify.ps1)
на PowerShell 7. Скрипт определяет команды сборки, тестовые раннеры и условия
запуска интеграционных тестов независимо от Git-хостинга.
[GitHub Actions](../.github/workflows/ci.yml) получает исходники, готовит инструменты
и запускает каждую цель в отдельном задании. При переносе в другую систему CI
сохраняются скрипт и его параметры. Настройки исполнителей и доступы задаются
в инфраструктуре компании. [Команды и требования](../scripts/ci/README.md).

### Проверки архитектуры и сервисов

Workspace-ограничения проверяются при каждой сборке через корневой
`Directory.Build.targets`. Полный аудит host/configuration выполняется командой:

```powershell
Set-Location TourCore
dotnet test --project ..\tests\TravelCore.Architecture.Tests\TravelCore.Architecture.Tests.csproj
```

Тестовые проекты TourCore используют единый `MSTest.Sdk`, версия которого закреплена
в `TourCore/global.json`, и запускаются через Microsoft Testing Platform. Обычный
unit/API прогон не требует PostgreSQL; интеграционные тесты помечены категорией
`PostgreSQL` и требуют `TOURCORE_TEST_POSTGRES` с именем отдельной test-базы.
В CI цель TourCore запускается с `-TemporaryPostgres`. Этот режим сам задаёт
переменную на время прогона, применяет миграции через тестовые фикстуры и
останавливает временный кластер. Локально доступна та же команда без Docker.
Для постраничных выборок сущностей Catalog `EfCoreQuerySpecificationExecutor`
завершает сортировку по `Entity.Id` перед `Skip/Take`. Тесты списка регионов
проверяют получившийся SQL и результаты на соседних страницах.

Минимальный набор зависит от изменения:

- Domain invariants — unit tests;
- Application orchestration/validation — unit tests;
- EF query, filter, sort, pagination и mappings — PostgreSQL integration tests;
- HTTP status, binding, error contract и authorization — API component tests;
- направление project references — architecture tests;
- совместимость межсервисного контракта — contract tests;
- критический пользовательский путь — небольшой end-to-end smoke test.

Сортировка списка проверяется минимум на ascending, descending, неизвестное поле,
одинаковые значения с `ThenBy(Id)` и применение до пагинации.

В текущем Windows workspace backend собирается с `dotnet build ... -m:1`.
Параллельный MSBuild наблюдался завершающим `GetTargetFrameworks` дочернего проекта
с неуспехом без диагностической ошибки; это ограничение среды сборки, а не проектов.

## Порядок принятия архитектурного решения

ADR требуется, если изменение:

- меняет владельца данных или границу сервиса;
- добавляет прямую cross-context зависимость;
- вводит новый storage, cache, broker или transport;
- меняет публичный контракт несовместимо;
- создаёт новый общий building block либо сознательно отклоняется от существующего.

ADR хранится в `docs/architecture/decisions/` и содержит контекст, решение,
альтернативы, последствия и план миграции.

## Геоточки и направления услуг

Первый этап [ADR-003](architecture/decisions/ADR-003-route-geopoints.md) реализован
в Catalog и Back Office. Классы пользовательских геоточек и сами точки доступны
через `/api/v1/geography/geo-point-classes` и `/api/v1/geography/geo-points`.
Оба ресурса используют политики Catalog, серверную пагинацию, сортировку,
поиск по Name и NameEn, Revision в PUT и параметр revision в DELETE.
Геоточки фильтруются по ClassId, CityId и CountryId. Страна определяется по городу.
Название класса уникально, название точки уникально в пределах класса и города.
Удаление используемого класса возвращает 409 с кодом `geo_point_class_in_use`.
Миграция `20261220145726_AddGeoPointCatalogs` применяется явно.
Общие наборы направлений для Transfer и ServiceItem и проверка маршрутов
в Search остаются в плане.

## Классы услуг, варианты и поставщики

[ADR-006](architecture/decisions/ADR-006-base-services.md) разделяет хранение
карточки и поведение базовых услуг. Экскурсии (4) используют специализированный
справочник Catalog. Паромы и их дополнения (7, 9) отложены до последнего этапа.

Back Office открывает `/catalog/excursions`. В Admin API доступны
`GET` и `POST /api/v1/services/excursions`, `GET` и `PUT /api/v1/services/excursions/{id}`.
Для списка используются стандартная пагинация и сортировка, фильтры
`filter.search`, `filter.countryId`, `filter.cityId`, `filter.transportId`,
`filter.startHotelId`, `filter.allowsWithoutTransport` и `filter.isDisabled`.
Карточка содержит полные списки `TransportIds` и `StartHotelIds`.
Создание требует Name и CityId. Если способ проведения не указан, отсутствие
транспорта разрешено при пустом списке транспорта. На PUT обязательны оба списка,
AllowsWithoutTransport, IsDisabled и Revision. Конфликты 409 возвращают
`excursion_revision_conflict` или `excursion_code_exists`. Архивирование через PUT.
Миграция `AddExcursionCatalog` ожидает системный класс 4 с Pending и режимом None.

Миграция `AddHotelExtras` переводит системный класс 8 в Specialized с режимом
None. В Back Office раздел «Отели» содержит виды и предложения дополнительных
услуг. Из строки отеля или вида открывается отфильтрованный список предложений.
Оба ресурса Admin API поддерживают GET списка и карточки по ID, POST, PUT
с Revision и IsDisabled. Сортировка и пагинация выполняются на сервере.

- `/api/v1/services/hotel-extra-types` хранит Name, NameEn и Code. Список
  фильтруется по Search и IsDisabled.
- `/api/v1/services/hotel-extra-offers` хранит HotelId, ExtraTypeId и Description.
  Фильтры Search, CountryId, CityId, HotelId, ExtraTypeId, IsDisabled и IsAvailable.
  IsDisabled относится к предложению, IsAvailable учитывает также архив вида.
  Повтор пары возвращает 409 с кодом `hotel_extra_offer_exists`. Условия
  размещения и суммы будут задаваться отдельно по ADR-006.

Миграция `AddVisaCatalog` переводит только системный класс 5 из Pending в
ServiceItems с режимом None. В Back Office виза открывается из меню услуг,
календарь подачи — из строки визы, документы — из меню или списка виз.
В [ADR-006](architecture/decisions/ADR-006-base-services.md) описаны границы справочников.

Оба ресурса под `/api/v1/services` поддерживают GET списка и карточки по ID,
POST для создания и PUT по ID с Revision и IsDisabled для изменения и архива.

- `visa-documents` принимает полный список CountryIds. Фильтры Search,
  CountryId и IsDisabled позволяют получить перечень для страны.
- `visa-deadlines` принимает ServiceItemId визы, CityId города подачи, ArrivalDate
  и SubmissionDate в формате YYYY-MM-DD. Фильтры по этим полям и IsDisabled.
  При совпадении визы, города и даты приезда возвращается 409 с кодом
  `visa_deadline_exists`. Перенос записи к другой услуге запрещён.
  При наличии сроков, включая архивные, смена страны визы даёт 409
  `visa_country_in_use`. Обе операции блокируют строку визы на время записи.

Миграция `AddInsuranceCoverage` включает общий справочник для системного
класса 6. В Back Office профиль доступен по ссылке «Варианты и покрытие».
Список вариантов возвращает поле Coverage. Операция
`PUT /api/v1/services/service-items/{id}/variants/{variantId}/insurance-coverage`
создаёт или заменяет профиль целиком. Запрос содержит Revision услуги и
Coverage с Program, Territory, Risks, InsuredAmount, Deductible и RateId.
Ответ содержит актуальную ревизию и вариант. Устаревшая ревизия даёт 409,
чужой вариант или услуга другого класса — 404. Поставщика по-прежнему задаёт ЦБ.

[ADR-004](architecture/decisions/ADR-004-service-catalog.md) описывает целевую
модель общих услуг. Catalog определяет допустимые варианты, их параметры,
географию и справочник партнёров. Product ограничивает выбор в программе тура.
Pricing задаёт цену варианта в блоке конкретного поставщика. Search проверяет
совместимость выбранных вариантов. Действующие специализированные справочники
и тарифы сохраняются. В справочнике классов Catalog уже определяет системность,
способ хранения и режим геоточек. Старое поле IsRoute вычисляется из режима.
Catalog при создании ServiceItem без активных параметров класса автоматически
создаёт базовый ServiceVariant в той же транзакции. При наличии параметров
сотрудник выбирает сочетания явно. Поставщика предложения определяет ЦБ.
Отдельную привязку к варианту пока не вводим. Направления общих услуг отложены.

В Admin API под `/api/v1/services` доступны операции с общими услугами

- `GET/PUT service-types/{id}/parameters` читает и сохраняет все параметры
  и значения с ревизией класса, включая архивные записи.
- `GET service-items/{id}/variants` возвращает страницу вариантов с фильтрами
  `filter.isDisabled` и `filter.valueId`, сортировкой по ID или состоянию.
- `POST service-items/{id}/variants` находит или создаёт точное сочетание.
  Новый вариант возвращается с 201 и Location на
  `GET service-items/{id}/variants/{variantId}`, существующий с 200.
  Для страховки устаревшая ревизия даёт 409 даже при точном совпадении.
  `PUT service-items/{id}/variants/{variantId}` архивирует или восстанавливает его.
  Изменения требуют ID класса и ревизии услуги, возвращают новую ревизию и вариант.

Back Office получает все страницы классов через
`GET /api/v1/services/service-types?filter.usesServiceItems=true` и открывает
`/catalog/service-items/{serviceTypeId}` из меню или списка классов.
Admin API обслуживает `GET` и `POST /api/v1/services/service-items`,
`GET` и `PUT /api/v1/services/service-items/{id}`. Список поддерживает
`filter.serviceTypeId`, `filter.search`, `filter.countryId`, `filter.cityId`,
`filter.isDisabled` и общие параметры сортировки и страниц.
Создание требует ServiceTypeId и Name. При изменении передаются полная
карточка, IsDisabled и Revision. Архивирование выполняется через PUT.
Конфликт ревизии возвращает 409 `service_item_revision_conflict`,
повтор кода внутри класса — 409 `service_item_code_exists`.
В ответе CountryId учитывает страну города, в таблице хранится только один
из двух географических ключей. Эти поля не задают маршрут.

[ADR-005](architecture/decisions/ADR-005-partners.md) фиксирует одного поставщика
на ценовой блок. Источник поставщика для всех его строк — PriceBlock.PartnerId.
Catalog хранит партнёров, группы и деловые роли. Back Office использует
`/api/v1/services/partners` и `/api/v1/services/partner-groups` в Admin API.
Смена ролей, реквизитов и архивного состояния защищена общей ревизией карточки.
Pricing проверяет поставщика через Admin API по ID при создании, изменении,
копировании и активации блока. Доступ на чтение даёт клиент Identity `catalog-reader`.
Смена поставщика разрешена только в пустом новом блоке до первой активации.
Back Office загружает карточки для страницы через `filter.ids`, включая архив.

## Известный долг и запреты на его расширение

1. Pricing напрямую проверяет часть Catalog IDs через SQL общей БД — не расширять.
2. Search является временной development-реализацией до завершения моделей всех услуг;
   performance/cache/read-model работы отложены и не входят в текущий stabilization scope.
3. Identity мигрирует с development issuer на ASP.NET Core Identity + OpenIddict по
   ADR-002; до завершения перехода compatibility password flow запрещено расширять.
4. Не все Pricing lists пагинированы — новые растущие списки создаются только paged.
5. Optimistic concurrency реализован для тура, отеля, географических, гостиничных,
   авиационных, автобусных, железнодорожных справочников, трансферов, транспорта и
   схем мест, финансовых справочников и типов услуг.
6. Аудит Catalog не выявил других подключённых корневых CRUD-сущностей без concurrency.
   `HotelRoomCombination` содержит незавершённый Application-контур без DbSet,
   Infrastructure-реализации и HTTP API; concurrency добавляется при его подключении.
   `AccommodationPlacementRuleAgeRange` и
   `ServiceRouteDefinition` являются вложенными/неподключёнными моделями, а не
   самостоятельными публичными CRUD-агрегатами.

## Definition of Done для архитектурно значимого изменения

1. Найден и использован существующий аналог либо объяснено отклонение.
2. Соблюдены границы зависимостей и владения данными.
3. Публичный контракт документирован и совместим.
4. Добавлены тесты соответствующего уровня.
5. Выполнены сборка, тесты и статические проверки затронутых проектов.
6. Обновлены README/ARCHITECTURE/ADR, если изменилось решение.
7. В результате перечислены реально выполненные проверки и оставшиеся ограничения.
