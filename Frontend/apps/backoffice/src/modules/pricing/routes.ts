import type { RouteRecordRaw } from 'vue-router'

export const pricingRoutes: RouteRecordRaw[] = [
  {
    path: '/pricing',
    component: () => import('./PricingLayout.vue'),
    redirect: '/pricing/prices',
    children: [
      { path: 'prices', component: () => import('./views/ServicePricesView.vue'), meta: { title: 'Цены услуг' } },
      { path: 'packages', component: () => import('./views/PackagesView.vue'), meta: { title: 'Ценовые пакеты' } },
      { path: 'blocks', component: () => import('./views/BlocksListView.vue'), meta: { title: 'Ценовые блоки' } },
      { path: 'spo-types', component: () => import('./views/SPOTypesView.vue'), meta: { title: 'Типы SPO' } },
      {
        path: 'packages/:packageId/blocks',
        component: () => import('./views/BlocksView.vue'),
        meta: { title: 'Блоки ценового пакета' },
      },
      {
        path: 'packages/:packageId/blocks/:blockId/hotel-prices',
        component: () => import('./views/HotelPricesView.vue'),
        meta: { title: 'Гостиничные цены' },
      },
      {
        path: 'packages/:packageId/blocks/:blockId/flight-prices',
        component: () => import('./views/FlightPricesView.vue'),
        meta: { title: 'Цены авиаперелётов' },
      },
    ],
  },
]
