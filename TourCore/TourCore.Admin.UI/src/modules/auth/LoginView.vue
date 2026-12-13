<script setup lang="ts">
import { ref } from 'vue'
import { useRoute,useRouter } from 'vue-router'
import { AxiosError } from 'axios'
import { useAuthStore } from '@/stores/auth'

const username=ref('admin'),password=ref(''),loading=ref(false),error=ref('')
const route=useRoute(),router=useRouter(),auth=useAuthStore()
async function submit(){
 error.value='';loading.value=true
 try{await auth.login(username.value,password.value);await router.replace(typeof route.query.returnUrl==='string'?route.query.returnUrl:'/')}
 catch(reason){error.value=reason instanceof AxiosError&&reason.response?.status===401?'Неверный логин или пароль.':reason instanceof Error?reason.message:'Не удалось войти.'}
 finally{loading.value=false}
}
</script>

<template>
 <main class="admin-login-page">
  <section class="admin-login-brand"><div class="login-logo"><span>TC</span><div><strong>TourCore</strong><small>Administration</small></div></div><div><p class="eyebrow">Единый контур</p><h1>Управление<br>туристическим продуктом</h1><p>Справочники, туры и состав услуг в одном рабочем пространстве.</p></div><small>TourCore · защищённый административный доступ</small></section>
  <section class="admin-login-form"><form class="admin-login-card" @submit.prevent="submit"><div class="login-symbol">TC</div><p class="eyebrow">Защищённый вход</p><h2>Добро пожаловать</h2><p>Используйте учётную запись TourCore Identity.</p><div v-if="route.query.reason==='expired'&&!error" class="error-box">Сеанс авторизации истёк. Войдите снова.</div><p v-if="route.query.reason==='changed' && !error" role="status">Пароль изменён. Войдите с новым паролем.</p><div v-if="error" class="error-box">{{error}}</div><div class="field"><label>Логин</label><input v-model.trim="username" required autocomplete="username"></div><div class="field"><label>Пароль</label><input v-model="password" type="password" required autocomplete="current-password"></div><button class="primary login-button" :disabled="loading">{{loading?'Входим…':'Войти'}}</button><RouterLink to="/recover">Забыли пароль?</RouterLink><small>Сессия хранится только до закрытия вкладки браузера.</small></form></section>
 </main>
</template>
