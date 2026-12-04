import { createRouter, createWebHistory } from 'vue-router'
import SearchView from '@/views/SearchView.vue'

export const router = createRouter({ history: createWebHistory(), routes: [{ path: '/', name: 'search', component: SearchView }] })
