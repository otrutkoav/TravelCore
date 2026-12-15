import { computed } from 'vue'
import { defineStore } from 'pinia'
import { currentUser, beginLogin, logout } from '@/api/identity'

export const useAuthStore = defineStore('auth', () => {
  const username = computed(() => currentUser.value?.profile.name ?? '')
  const isAuthenticated = computed(() => !!currentUser.value)
  return { username, isAuthenticated, login: beginLogin, logout }
})
