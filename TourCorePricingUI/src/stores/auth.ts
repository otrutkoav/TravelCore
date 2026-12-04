import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import { login as requestLogin } from '@/api/identity'
import { accessTokenStorage } from '@/api/http'

const userKey = 'tourcore.pricing.user'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(accessTokenStorage.get())
  const username = ref(sessionStorage.getItem(userKey) ?? '')
  const isAuthenticated = computed(() => Boolean(token.value))

  async function login(usernameValue: string, password: string) {
    const response = await requestLogin(usernameValue, password)
    token.value = response.access_token
    username.value = response.username || usernameValue
    accessTokenStorage.set(response.access_token)
    sessionStorage.setItem(userKey, username.value)
  }

  function logout() {
    token.value = null
    username.value = ''
    accessTokenStorage.clear()
    sessionStorage.removeItem(userKey)
  }

  window.addEventListener('tourcore:unauthorized', logout)
  return { token, username, isAuthenticated, login, logout }
})
