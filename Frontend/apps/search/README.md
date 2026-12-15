# TourCore Search UI

Vue 3 интерфейс для поиска полностью рассчитанных предложений TourCore.

```powershell
Set-Location Frontend/apps/search
npm ci
npm run dev -- --strictPort
```

Локальный адрес: `http://localhost:5175`.

UI публичный и обращается только к TourCore Search через Vite proxy. Авторизация
пользователю не требуется. Адрес можно изменить переменной
`TOURCORE_SEARCH_PROXY`.
