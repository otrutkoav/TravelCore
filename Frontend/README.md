# Интерфейсы TourCore

[Архитектурный стандарт](ARCHITECTURE.md) описывает, как добавить экран,
выбрать место для кода и проверить границы модулей.

| Приложение | Назначение | Локальный адрес |
| --- | --- | --- |
| [Back Office](apps/backoffice/README.md) | Справочники, туры, цены и пользователи | http://localhost:5173/ |
| [Search](apps/search/README.md) | Публичный поиск предложений | http://localhost:5175/ |

У каждого приложения свои зависимости и файл `package-lock.json`. Из корня репозитория
установите зависимости нужного приложения командой `npm ci --prefix Frontend/apps/backoffice`
или `npm ci --prefix Frontend/apps/search`.

Для одновременного запуска выполните команды в разных терминалах из корня репозитория.

```powershell
npm --prefix Frontend/apps/backoffice run dev -- --strictPort
npm --prefix Frontend/apps/search run dev -- --strictPort
```
