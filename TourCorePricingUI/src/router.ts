import { createRouter, createWebHistory } from 'vue-router'
import LoginView from '@/views/LoginView.vue'
import PackagesView from '@/views/PackagesView.vue'
import BlocksView from '@/views/BlocksView.vue'
import BlocksListView from '@/views/BlocksListView.vue'
import SPOTypesView from '@/views/SPOTypesView.vue'
import HotelPricesView from '@/views/HotelPricesView.vue'
import ServicePricesView from '@/views/ServicePricesView.vue'
import FlightPricesView from '@/views/FlightPricesView.vue'
import { accessTokenStorage } from '@/api/http'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/login', name: 'login', component: LoginView, meta: { public: true } },
    { path: '/', redirect: '/prices' },
    { path: '/prices', name: 'prices', component: ServicePricesView },
    { path: '/packages', name: 'packages', component: PackagesView },
    { path: '/blocks', name: 'blocks-list', component: BlocksListView },
    { path: '/packages/:packageId/blocks', name: 'blocks', component: BlocksView },
    { path: '/packages/:packageId/blocks/:blockId/hotel-prices', name: 'hotel-prices', component: HotelPricesView },
    { path: '/packages/:packageId/blocks/:blockId/flight-prices', name: 'flight-prices', component: FlightPricesView },
    { path: '/spo-types', name: 'spo-types', component: SPOTypesView },
  ],
})

router.beforeEach(to => {
  const authenticated = Boolean(accessTokenStorage.get())
  if (!to.meta.public && !authenticated) return { name: 'login', query: { returnUrl: to.fullPath } }
  if (to.name === 'login' && authenticated) return { name: 'packages' }
})
