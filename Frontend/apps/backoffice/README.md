# TourCore Back Office

Внутреннее приложение сотрудников для работы с турами, справочниками, ценами
и пользователями.

## Локальная разработка

Запустите PostgreSQL и HTTPS-профили сервисов TourCore.Identity.Api (7180),
TourCore.Admin.Api (7079) и TourCore.Pricing.Api (7282). Настройка входа описана в
[README Identity](../../../TourCoreIdentity/README.md). Затем из корня репозитория выполните

```powershell
Set-Location Frontend/apps/backoffice
npm ci
npm run dev -- --strictPort
```

Используйте [http://localhost:5173/](http://localhost:5173/). Для PKCE важны
точное имя хоста, порт и завершающий слеш. Вход один для всех разделов.
При повторных запусках с установленными зависимостями достаточно команды запуска Vite.
Для проверки типов и production-сборки выполните `npm run build`.

## Модули

Меню и маршруты находятся в `src/app`. В `src/modules/pricing` собраны
цены услуг, пакеты, блоки, типы SPO и редакторы гостиничных цен и авиаперелётов.
Страницы цен загружаются по мере открытия. Используйте `src/api/http.ts` для
доступа к Admin API и Pricing API. Параметры прокси находятся в `vite.config.ts`.
В Development адаптер Identity выдаёт для Pricing отдельный короткоживущий JWT.
Для production потребуется перевод Pricing на Authority.

Общие цвета задаются в `src/styles/main.css`. Стили цен ограничены контейнером
`.pricing-module`, чтобы не менять оформление справочников и туров.
