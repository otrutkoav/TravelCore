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
  scope `openid tourcore.admin`, для обновления добавьте `offline_access`.
- `IdentityServer:ServiceClientSecret` задаёт секрет `catalog-reader` из хранилища
  секретов (минимум 32 символа). Client Credentials выдаёт роль `CatalogReader`.
- Оба клиента используют `/connect/token` и `/connect/revoke`. Audience —
  `TourCore.Admin.Api`. При локальной проверке подписи ранее выданный JWT
  действует до истечения срока. Отзыв refresh-токена запрещает его дальнейший обмен.

Bootstrap создаёт только отсутствующих клиентов. Изменение URI и ротация секрета
у зарегистрированного клиента требуют отдельного административного действия.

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

До production остаются управление пользователями и восстановление доступа, ротация
ключей, переход клиентских приложений и проверка конфигурации развёртывания.
