import { createPinia } from 'pinia'
import { createApp } from 'vue'
import App from './App.vue'
import './styles/main.css'

import { initializeSession } from './api/identity'

await initializeSession()
const { router } = await import('./app/router')
createApp(App).use(createPinia()).use(router).mount('#app')
