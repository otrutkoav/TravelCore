<script setup lang="ts">
import { ref } from 'vue'
import { useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const route = useRoute()
const auth = useAuthStore()
const loading = ref(false)
const error = ref('')
async function submit() {
  error.value = ''
  loading.value = true
  try {
    await auth.login(route.query.returnUrl)
  } catch (reason) {
    error.value = reason instanceof Error ? reason.message : 'Не удалось подключиться к Identity.'
    loading.value = false
  }
}
</script>

<template>
 <main class="admin-login-page">
  <section class="admin-login-brand"><div class="login-logo"><span>TC</span><div><strong>TourCore</strong><small>Back Office</small></div></div><div><p class="eyebrow">Back Office</p><h1>Управление<br>туристическим продуктом</h1><p>Справочники, туры и цены услуг в одном рабочем пространстве.</p></div><small>TourCore · защищённый административный доступ</small></section>
  <section class="admin-login-form">
    <form class="admin-login-card" @submit.prevent="submit">
      <div class="login-symbol">TC</div>
      <p class="eyebrow">Защищённый вход</p>
      <h2>Добро пожаловать</h2>
      <p>Войдите через TourCore Identity для работы с турами и пользователями.</p>
      <div v-if="error" class="error-box">{{ error }}</div>
      <div v-else-if="route.query.reason === 'expired'" class="error-box">Вход не завершён или сеанс истёк. Войдите снова.</div>
      <div v-else-if="route.query.reason === 'local'" class="error-box">Завершён только локальный сеанс. Закройте браузер на общем устройстве.</div>
      <p v-else-if="route.query.reason === 'changed'">Пароль изменён. Войдите с новым паролем.</p>
      <button class="primary login-button" :disabled="loading">{{ loading ? 'Переходим…' : 'Войти через Identity' }}</button>
      <RouterLink to="/recover">Забыли пароль?</RouterLink>
    </form>
  </section>
 </main>
</template>
