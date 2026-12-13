import { createPinia } from 'pinia'
import { createApp } from 'vue'
import App from './App.vue'
import './styles/main.css'

const query = new URLSearchParams(location.search)
if (query.has('state') && (query.has('code') || query.has('error'))) {
  const callback = location.href
  history.replaceState(null, '', location.pathname + '#/accounts')
  const { finishLogin } = await import('./modules/auth/management')
  await finishLogin(callback, sessionStorage.getItem('tourcore.admin.user') ?? '')
}
const { router } = await import('./app/router')
createApp(App).use(createPinia()).use(router).mount('#app')
