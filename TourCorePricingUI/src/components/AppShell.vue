<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const menuOpen = ref(false)
const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const title = computed(() => {
  if (route.name === 'prices') return 'Цены услуг'
  if (route.name === 'blocks') return 'Ценовые блоки'
  if (route.name === 'blocks-list') return 'Ценовые блоки'
  if (route.name === 'spo-types') return 'Типы SPO'
  if (route.name === 'hotel-prices') return 'Гостиничные цены'
  if (route.name === 'flight-prices') return 'Цены авиаперелётов'
  return 'Ценовые пакеты'
})
const environmentName = window.__TOURCORE_PRICING_CONFIG__?.environmentName || 'Development'
function logout() { auth.logout(); router.push({ name: 'login' }) }
</script>

<template>
  <div class="app-shell">
    <aside class="sidebar" :class="{ open: menuOpen }">
      <div class="brand">
        <div class="brand-mark">TC</div>
        <div><strong>TourCore</strong><small>Pricing workspace</small></div>
      </div>
      <p class="nav-caption">Управление ценами</p>
      <RouterLink class="nav-link" to="/prices" @click="menuOpen = false">
        <span class="nav-icon">₽</span><span>Цены услуг</span>
      </RouterLink>
      <RouterLink class="nav-link" to="/packages" @click="menuOpen = false">
        <span class="nav-icon">▦</span><span>Ценовые пакеты</span>
      </RouterLink>
      <RouterLink class="nav-link" to="/blocks" @click="menuOpen = false">
        <span class="nav-icon">▤</span><span>Ценовые блоки</span>
      </RouterLink>
      <RouterLink class="nav-link" to="/spo-types" @click="menuOpen = false">
        <span class="nav-icon">S</span><span>Типы SPO</span>
      </RouterLink>
      <div class="sidebar-note">
        <strong>Текущий этап</strong>
        <span>Заведение и управление ценами</span>
      </div>
    </aside>
    <main class="workspace">
      <header class="topbar">
        <button class="menu-button" type="button" aria-label="Открыть меню" @click="menuOpen = !menuOpen">☰</button>
        <div><span class="topbar-kicker">Pricing</span><h1>{{ title }}</h1></div>
        <div class="topbar-spacer" />
        <span class="environment"><i />{{ environmentName }}</span>
        <div class="user-menu"><span class="avatar">{{ auth.username.slice(0, 1).toUpperCase() }}</span><span>{{ auth.username }}</span></div>
        <button class="ghost-button" type="button" @click="logout">Выйти</button>
      </header>
      <section class="content"><slot /></section>
    </main>
  </div>
</template>
