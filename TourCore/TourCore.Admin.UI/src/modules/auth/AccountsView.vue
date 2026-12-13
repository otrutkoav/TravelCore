<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { AxiosError } from 'axios'
import { useRouter } from 'vue-router'
import { identityHttp } from '@/api/http'
import { useAuthStore } from '@/stores/auth'
import { beginLogin, message, takeLogin, type Account, type Page } from './management'

const auth = useAuthStore()
const router = useRouter()
const session = takeLogin()
const grant = ref(session.login)
const error = ref(session.error)
const busy = ref(false)
const roles = ref<string[]>([])
const result = ref<Page>()
const page = ref(1)
const search = ref('')
const role = ref('')
const active = ref('')
const dialog = ref<HTMLDialogElement>()
const mode = ref<'create' | 'access' | 'change' | 'issue'>('create')
const titles = {create:'Новый пользователь', access:'Права доступа', change:'Смена пароля', issue:'Восстановление пароля'}
const selected = ref<Account>()
const username = ref('')
const email = ref('')
const password = ref('')
const current = ref('')
const unlock = ref(false)
const enabled = ref(true)
const assigned = ref<string[]>([])
const code = ref('')
const hint = 'От 12 символов, заглавная и строчная буквы, цифра и специальный символ.'

function locked(account: Account) {
  return account.lockoutEnd && Date.parse(account.lockoutEnd) > Date.now()
}

async function request<T>(url: string, method = 'GET', data?: unknown, params?: unknown) {
  const headers = { Authorization: 'Bearer ' + grant.value?.token }
  return (await identityHttp.request<T>({url:'/api/v1/' + url, method, data, params, headers})).data
}

async function run(action: () => Promise<void>) {
  if (busy.value) return
  busy.value = true
  error.value = ''
  try {
    await action()
  } catch (reason) {
    if (reason instanceof AxiosError && reason.response?.status === 401) {
      grant.value = undefined
      result.value = undefined
      dialog.value?.close()
    }
    error.value = message(reason)
  } finally {
    busy.value = false
  }
}

async function load(number: number) {
  result.value = await request<Page>('users', 'GET', undefined, {
    pageNumber:number, pageSize:20, search:search.value || undefined,
    role:role.value || undefined, isActive:active.value || undefined,
  })
  page.value = number
}

onMounted(() => {
  if (!grant.value) return
  void run(async () => {
    try {
      roles.value = await request<string[]>('roles')
    } catch (reason) {
      if (reason instanceof AxiosError && reason.response?.status === 403) return
      throw reason
    }
    await load(1)
  })
})

function open(action: typeof mode.value, account?: Account) {
  error.value = ''
  mode.value = action
  selected.value = account
  username.value = account?.username ?? ''
  email.value = ''
  enabled.value = account?.isActive ?? true
  assigned.value = [...(account?.roles ?? [])]
  unlock.value = false
  clearSecrets()
  dialog.value?.showModal()
}

function clearSecrets() {
  current.value = ''
  password.value = ''
  code.value = ''
}

async function submit() {
  if (mode.value === 'issue') {
    const response = await request<{code:string}>('users/' + selected.value!.id + '/password-reset', 'POST', {currentPassword:current.value})
    code.value = response.code
    current.value = ''
    return
  }
  if (mode.value === 'change') {
    await request('auth/password/change', 'POST', {currentPassword:current.value, newPassword:password.value})
    auth.logout()
    await router.replace({name:'login', query:{reason:'changed'}})
    return
  }
  if (mode.value === 'create') {
    await request('users', 'POST', {username:username.value,email:email.value,password:password.value,roles:assigned.value})
  } else {
    await request('users/' + selected.value!.id + '/access','PUT',{
      version:selected.value!.version,roles:assigned.value,isActive:enabled.value,unlock:unlock.value,
    })
  }
  dialog.value?.close()
  await load(mode.value === 'create' ? 1 : page.value)
}
</script>

<template>
  <section class="accounts">
    <header>
      <div><p class="eyebrow">TourCore Identity</p><h2>{{ auth.username }}</h2></div>
      <button v-if="grant" @click="open('change')">Сменить пароль</button>
    </header>
    <div v-if="error && !dialog?.open" class="error-box" role="alert">{{ error }}</div>
    <article v-if="!grant">
      <h3>Подтвердите вход в Identity</h3>
      <p>Для смены пароля и управления правами войдите под тем же логином. Подтверждение действует до выхода из раздела или истечения токена.</p>
      <button class="primary" :disabled="busy" @click="run(() => beginLogin(auth.username))">Подтвердить вход</button>
    </article>
    <p v-else-if="busy && !result">Загрузка…</p>
    <p v-else-if="!roles.length && !error">Для управления другими пользователями нужна роль IdentityAdmin.</p>
    <article v-if="grant && roles.length">
      <header><h2>Пользователи · {{ result?.totalCount ?? 0 }}</h2><button class="primary" @click="open('create')">Добавить пользователя</button></header>
      <form class="filters" @submit.prevent="run(() => load(1))">
        <input v-model.trim="search" aria-label="Поиск" placeholder="Логин или почта">
        <select v-model="role" aria-label="Роль"><option value="">Все роли</option><option v-for="r in roles" :key="r">{{ r }}</option></select>
        <select v-model="active" aria-label="Статус"><option value="">Все статусы</option><option value="true">Активные</option><option value="false">Отключённые</option></select>
        <button :disabled="busy">Найти</button>
      </form>
      <div class="scroll"><table>
        <thead><tr><th>Пользователь</th><th>Статус</th><th>Роли</th><th>Действия</th></tr></thead>
        <tbody>
          <tr v-for="user in result?.items" :key="user.id">
            <td><strong>{{ user.username }}</strong><small>{{ user.email }}</small></td>
            <td>{{ !user.isActive ? 'Отключён' : locked(user) ? 'Заблокирован' : 'Активен' }}</td>
            <td>{{ user.roles.join(', ') || 'Нет ролей' }}</td>
            <td><div v-if="user.id !== grant.id" class="actions">
              <button @click="open('access', user)">Права</button>
              <button v-if="user.isActive" @click="open('issue', user)">Выдать код</button>
            </div><span v-else>Ваш профиль</span></td>
          </tr>
        </tbody>
      </table></div>
      <p v-if="result && !result.items.length">Пользователи не найдены.</p>
      <footer v-if="result && result.totalPages > 1">
        <button :disabled="busy || page === 1" @click="run(() => load(page-1))">Назад</button>
        {{ page }} из {{ result.totalPages }}
        <button :disabled="busy || page >= result.totalPages" @click="run(() => load(page+1))">Далее</button>
      </footer>
    </article>
    <dialog ref="dialog" @close="clearSecrets" @cancel="busy && $event.preventDefault()">
      <form @submit.prevent="run(submit)">
        <h2>{{ titles[mode] }}</h2>
        <strong v-if="selected">{{ selected.username }}</strong>
        <div v-if="error" class="error-box" role="alert">{{ error }}</div>
        <template v-if="code">
          <p>Передайте код только владельцу учётной записи по защищённому каналу. Срок действия — 15 минут.</p>
          <textarea readonly aria-label="Одноразовый код" :value="code" rows="6" @focus="($event.target as HTMLTextAreaElement).select()"></textarea>
        </template>
        <template v-else>
          <template v-if="mode === 'create'">
            <label>Логин<input v-model.trim="username" required autocomplete="off"></label>
            <label>Электронная почта<input v-model.trim="email" type="email" required></label>
          </template>
          <p v-if="mode === 'issue'">Проверьте личность пользователя перед выдачей кода.</p>
          <label v-if="mode === 'issue' || mode === 'change'">Ваш текущий пароль<input v-model="current" type="password" required autocomplete="current-password"></label>
          <label v-if="mode === 'change' || mode === 'create'">Новый пароль<input v-model="password" type="password" required minlength="12" maxlength="256" autocomplete="new-password"><small>{{ hint }}</small></label>
          <template v-if="mode === 'access'">
            <label><input v-model="enabled" type="checkbox"> Учётная запись активна</label>
            <label v-if="selected && locked(selected)"><input v-model="unlock" type="checkbox"> Снять блокировку входа</label>
          </template>
          <fieldset v-if="mode === 'create' || mode === 'access'">
            <legend>Роли</legend>
            <label v-for="r in roles" :key="r"><input v-model="assigned" type="checkbox" :value="r"> {{ r }}</label>
          </fieldset>
        </template>
        <footer>
          <button type="button" :disabled="busy" @click="dialog?.close()">{{ code ? 'Закрыть' : 'Отмена' }}</button>
          <button v-if="!code" class="primary" :disabled="busy">{{ mode === 'issue' ? 'Выдать код' : 'Сохранить' }}</button>
        </footer>
      </form>
    </dialog>
  </section>
</template>

<style scoped>
.accounts, dialog form { display:grid; gap:18px; }
article, header, dialog { background:white; border:1px solid var(--border); border-radius:14px; padding:22px; }
header, footer, .actions, .filters { display:flex; align-items:center; gap:10px; flex-wrap:wrap; }
header { justify-content:space-between; }
article header { padding:0; border:0; }
h2, h3, .eyebrow { margin:0; }
.filters { margin:20px 0; }
.filters input { flex:1; min-width:180px; }
.scroll { overflow:auto; }
table { width:100%; border-collapse:collapse; }
td, th { text-align:left; padding:14px 10px; border-bottom:1px solid var(--border); white-space:normal; overflow-wrap:anywhere; }
small { display:block; color:var(--muted); margin-top:5px; }
footer { justify-content:flex-end; margin-top:12px; }
dialog { width:min(490px,94vw); color:inherit; }
dialog::backdrop { background:#15253d66; }
label input:not([type=checkbox]), textarea { display:block; width:100%; margin-top:6px; }
input[type=checkbox] { width:auto; height:auto; }
fieldset { display:grid; grid-template-columns:repeat(auto-fit,minmax(150px,1fr)); gap:10px; border:1px solid var(--border); border-radius:8px; }
</style>
