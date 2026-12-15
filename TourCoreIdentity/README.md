# TourCore Identity

ASP.NET Core Identity хранит пользователей, роли и блокировки. OpenIddict хранит
клиентов, разрешения и токены. Обе схемы и журнал событий принадлежат Identity.
См. [ADR-002](../docs/architecture/decisions/ADR-002-identity-persistence-and-oidc.md).

## Первый запуск на Windows

Нужны .NET 10 SDK и работающий локальный PostgreSQL. Из корня TravelCore в PowerShell
выполните

```powershell
.\TourCoreIdentity\Initialize-Identity.ps1
dotnet run --project TourCoreIdentity/src/TourCore.Identity.Api --launch-profile https
```

Скрипт использует PostgreSQL 18 на localhost:5432. Путь к bin, порт и имя локального
администратора меняются через `-PostgresBin`, `-Port` и `-Administrator`.
При первом запуске введите пароль администратора PostgreSQL в скрытом приглашении.
Скрипт создаёт роль `tourcore_identity`, генерирует её пароль, создаёт
`TourCoreIdentityDb`, закрывает доступ PUBLIC и сохраняет `ConnectionStrings:IdentityDb`
в .NET User Secrets проекта API. Если база или роль уже есть, сначала укажите
строку подключения в User Secrets с Host=localhost и явным Port.

Повторный запуск с сохранённой строкой применяет миграции и запускает
`--bootstrap`. Для первого импорта Development-пользователя нужен существующий
`Identity:LocalUser:PasswordHash` в User Secrets в формате pbkdf2-sha256.
После успешного входа Identity обновляет формат хеша. Повторный импорт пропускает
существующую учётную запись и сохраняет её пароль и роли. При обычном запуске API
миграции и импорт не выполняются.

Проверки доступны по `https://localhost:7180/health/live` и `/health/ready`.
Readiness проверяет подключение к PostgreSQL. Пять неудачных попыток входа блокируют
учётную запись на 15 минут. Дополнительно действует лимит запросов по IP.

## Клиенты и токены

В Development при `IdentityServer:EnablePasswordCompatibilityFlow=true` сохранены
JSON `POST /api/v1/auth/login` и `grant_type=password` на `POST /connect/token`.
Они выдают прежний локальный JWT для существующих клиентов. Вне Development
этот механизм отключён.

Для регистрации клиентов задайте нужные параметры перед явным `--bootstrap`.

- `IdentityServer:AdminRedirectUri` задаёт точный HTTPS callback для публичного
  `admin-ui`. Используйте `/connect/authorize`, Authorization Code с PKCE S256,
  scope `openid offline_access tourcore.admin identity.manage`. В Development также доступен loopback HTTP.
- `IdentityServer:ServiceClientSecret` задаёт секрет `catalog-reader` из хранилища
  секретов (минимум 32 символа). Client Credentials выдаёт роль `CatalogReader`.
- Оба клиента используют `/connect/token` и `/connect/revoke`. Audience —
  `TourCore.Admin.Api`. При локальной проверке подписи ранее выданный JWT
  действует до истечения срока. Отзыв refresh-токена запрещает его дальнейший обмен.

Bootstrap обновляет права существующего публичного `admin-ui` при совпадении URI. Остальных клиентов создаёт только при отсутствии. Изменение URI и ротация секрета
у зарегистрированного клиента требуют отдельного административного действия.

## Управление пользователями

Для первого локального запуска администрирования из корня TravelCore выполните

```powershell
.\TourCoreIdentity\Initialize-Identity.ps1 -InitializeManagement
dotnet run --project TourCoreIdentity/src/TourCore.Identity.Api --launch-profile https
```

Флаг явно разрешает создать роль `IdentityAdmin` и при её создании назначить
её локальному `admin`. Повторный запуск сохраняет последующие изменения прав.
Вне Development команда `--bootstrap --initialize-management` требует ID уже
существующего активного пользователя в `IdentityServer:FirstAdministratorId`
и точного HTTPS callback в `IdentityServer:ManagementRedirectUri`.

Откройте https://localhost:7180/swagger, нажмите **Authorize**, выберите
`identity.manage` и войдите через PKCE. Клиент `identity-admin` получает отдельную
аудиторию `TourCore.Identity.Api`. Для доступа нужны роль в токене и действующие
права в БД. Локальный JWT совместимости и токен сервиса не подходят.

| Метод | Путь | Назначение |
|---|---|---|
| GET | /api/v1/roles | Доступные для назначения роли |
| GET | /api/v1/users | Фильтры search, role, isActive и пагинация pageNumber, pageSize (1–500) |
| GET | /api/v1/users/{id} | Данные пользователя, роли и version |
| POST | /api/v1/users | Создание по username, email, password и массиву roles |
| PUT | /api/v1/users/{id}/access | Полная замена roles и isActive с текущей version. Для разблокировки передайте unlock=true |

Учетные записи можно деактивировать. Изменять свои права и статус запрещено.
При конфликте версии загрузите карточку повторно. Изменение доступа обновляет
security stamp и отзывает токены OpenIddict. JWT в сервисах с автономной проверкой
подписи действуют до истечения срока. События создания и изменения фиксируют
ActorId администратора и SubjectId пользователя. Роли берутся из AspNetRoles.

Проверка с временным кластером PostgreSQL 18 на Windows требует PowerShell 7.4+,
восстановленных пакетов, dotnet-ef, локального HTTPS-сертификата и свободных
портов 56439 и 17439. Запустите `./TourCoreIdentity/tests/Test-AccountManagement.ps1`.

## Пароли и Admin UI

Обновите регистрацию через `Initialize-Identity.ps1 -InitializeManagement`.
Запустите HTTPS-профили Identity и Admin API, затем Vite на http://localhost:5173/.
Вход в Admin UI и управление пользователями используют один клиент `admin-ui`.
Код с PKCE S256 обменивается на токены через oidc-client-ts. Приложение хранит
сессию в sessionStorage. Обновление запускается за 30 секунд до истечения
токена или перед запросом из неактивной вкладки. Одновременные запросы ожидают
одно обновление. Выход отзывает refresh и access токены, завершает cookie-сеанс
через `/connect/logout` и сообщает другим открытым вкладкам о выходе.
При недоступности Identity завершается только локальная сессия.

Для сборки вне Vite dev задайте HTTPS-адрес Identity в
`window.__TOURCORE_CONFIG__.identityAuthority` и тот же адрес в
`Authentication:Jwt:Authority` Admin API. Настройте CORS и точный URL возврата
в `IdentityServer:AdminRedirectUri` с завершающим слешем без фрагмента.
Admin API проверяет подпись по JWKS, issuer, audience и тип at+jwt.
Swagger в Development использует `admin-swagger` на HTTPS-порту 7079.

Пока Pricing и Search используют локальный issuer, в Development действуют
два адаптера. При `AllowDevelopmentSearch=true` Admin API принимает локальный
HS256 JWT только на GET с аудиториями Admin и Search и ролью CatalogReader.
Проверка ограничивает роли чтением. Этот токен не доказывает личность сервиса.
Для редактора туров `POST /api/v1/auth/development/pricing` проверяет OIDC-сеанс
и выдаёт отдельный JWT только для Pricing на пять минут. Вне Development
этот путь недоступен. Для production нужна миграция этих клиентов.

| Метод | Путь | Условия |
|---|---|---|
| POST | /api/v1/auth/password/change | Токен пользователя Identity, currentPassword и newPassword |
| POST | /api/v1/users/{id}/password-reset | IdentityAdmin подтверждает свой currentPassword и получает код другого пользователя |
| POST | /api/v1/auth/password/reset | Логин username, одноразовый code и newPassword |

Администратор проверяет личность получателя и передаёт код через защищённый
канал. Автоматической рассылки нет. Получатель выбирает «Забыли пароль?» на
экране входа. Код ASP.NET Core Identity действует 15 минут. Успешная смена
или восстановление обновляет security stamp, аннулирует оставшиеся коды
и отзывает токены OpenIddict. Восстановление снимает временную блокировку.
Для нескольких экземпляров Identity необходим общий защищённый key ring Data Protection.

Если единственный локальный администратор потерял пароль, из корня TravelCore
в интерактивном терминале выполните

```powershell
dotnet run --project TourCoreIdentity/src/TourCore.Identity.Api --launch-profile https -- --recover-local-admin
```

Команда доступна в Development для локальной БД и активного admin с ролью
IdentityAdmin. Код выводится в терминал. Не пересылайте его и не сохраняйте
вывод в файле. Если другие локальные приложения используют прежний пароль
admin, обновите их секреты после смены пароля.

## Эксплуатация

Для окружений вне Development требуются HTTPS, доверенные `Cors:AllowedOrigins`,
строка подключения и два разных PFX с закрытыми ключами. Задайте через защищённую
конфигурацию `IdentityServer:CertificatePath`, `CertificatePassword`,
`EncryptionCertificatePath` и `EncryptionCertificatePassword` в секции IdentityServer.
Для явного обновления схемы из каталога TourCore выполните

```powershell
dotnet tool restore
dotnet build ../TourCoreIdentity/TourCoreIdentity.sln -m:1
dotnet ef database update --project ../TourCoreIdentity/src/TourCore.Identity.Infrastructure --startup-project ../TourCoreIdentity/src/TourCore.Identity.Api --no-build
```

До production остаются ротация
ключей, переход клиентских приложений и проверка конфигурации развёртывания.
