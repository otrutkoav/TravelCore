<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { AppError } from '@/api/http'
import { useAuthStore } from '@/stores/auth'

const username = ref('admin')
const password = ref('')
const loading = ref(false)
const error = ref('')
const auth = useAuthStore()
const route = useRoute()
const router = useRouter()

async function submit() {
  error.value = ''
  loading.value = true
  try {
    await auth.login(username.value, password.value)
    await router.replace(typeof route.query.returnUrl === 'string' ? route.query.returnUrl : '/packages')
  } catch (reason) {
    error.value = reason instanceof AppError && reason.status === 401
      ? 'Неверный логин или пароль.'
      : reason instanceof Error ? reason.message : 'Не удалось войти.'
  } finally { loading.value = false }
}
</script>

<template>
  <main class="login-page">
    <section class="login-brand-panel">
      <div class="login-brand"><span>TC</span><strong>TourCore</strong></div>
      <div class="login-copy">
        <p class="eyebrow">Pricing workspace</p>
        <h1>Цены начинаются<br>с ясной структуры.</h1>
        <p>Управляйте ценовыми пакетами и блоками в отдельном рабочем пространстве.</p>
      </div>
      <p class="login-footnote">TourCore · единый контур туристического продукта</p>
    </section>
    <section class="login-form-panel">
      <form class="login-card" @submit.prevent="submit">
        <div class="login-symbol">₽</div>
        <p class="eyebrow">Защищённый вход</p>
        <h2>Добро пожаловать</h2>
        <p class="muted">Используйте учётную запись TourCore Identity.</p>
        <div v-if="route.query.reason === 'expired' && !error" class="error-banner compact">Сеанс авторизации истёк. Войдите снова.</div>
        <div v-if="error" class="error-banner compact">{{ error }}</div>
        <label class="field"><span>Логин</span><input v-model.trim="username" required autocomplete="username"></label>
        <label class="field"><span>Пароль</span><input v-model="password" type="password" required autocomplete="current-password"></label>
        <button class="primary-button login-submit" :disabled="loading" type="submit">{{ loading ? 'Входим…' : 'Войти' }}</button>
        <p class="security-note">Сессия хранится только до закрытия вкладки браузера.</p>
      </form>
    </section>
  </main>
</template>
