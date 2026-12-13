<script setup lang="ts">
import { ref } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { message, reset } from './management'

const auth = useAuthStore()
const username = ref('')
const code = ref('')
const password = ref('')
const repeat = ref('')
const error = ref('')
const busy = ref(false)
const done = ref(false)

async function submit() {
  if (password.value !== repeat.value) {
    error.value = 'Пароли не совпадают.'
    return
  }
  busy.value = true
  try {
    await reset(username.value, code.value, password.value)
    auth.logout()
    done.value = true
  } catch (reason) {
    error.value = message(reason)
  } finally {
    busy.value = false
    password.value = repeat.value = ''
    if (done.value) code.value = ''
  }
}
</script>

<template>
  <main class="recovery">
    <form class="admin-login-card" @submit.prevent="submit">
      <p class="eyebrow">TourCore Identity</p>
      <h2>{{ done ? 'Пароль изменён' : 'Восстановление пароля' }}</h2>
      <template v-if="!done">
        <p>Получите код у администратора. Он действует 15 минут.</p>
        <label class="field">Логин<input v-model.trim="username" autocomplete="username" required></label>
        <label class="field">Код восстановления<input v-model.trim="code" autocomplete="one-time-code" required></label>
        <small>От 12 символов, заглавная и строчная буквы, цифра и специальный символ.</small>
        <label class="field">Новый пароль<input v-model="password" type="password" minlength="12" maxlength="256" autocomplete="new-password" required></label>
        <label class="field">Повторите пароль<input v-model="repeat" type="password" autocomplete="new-password" required></label>
        <div v-if="error" class="error-box" role="alert">{{ error }}</div>
        <button class="primary login-button" :disabled="busy">Сохранить пароль</button>
      </template>
      <RouterLink to="/login">Вернуться ко входу</RouterLink>
    </form>
  </main>
</template>

<style scoped>
.recovery { display: grid; min-height: 100vh; place-items: center; padding: 24px; }
form { background: white; padding: 32px; border: 1px solid var(--border); border-radius: 16px; }
</style>
