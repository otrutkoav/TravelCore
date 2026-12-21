import { createRouter, createWebHashHistory } from 'vue-router'
import DashboardView from '@/modules/dashboard/DashboardView.vue'
import CatalogView from '@/modules/catalogs/CatalogView.vue'
import ToursListView from '@/modules/tours/ToursListView.vue'
import TourEditorView from '@/modules/tours/TourEditorView.vue'
import LoginView from '@/modules/auth/LoginView.vue'
import { pricingRoutes } from '@/modules/pricing/routes'
import { currentUser } from '@/api/identity'

export const router=createRouter({
 history:createWebHashHistory(),
 routes:[
  ...pricingRoutes,
  {path:'/login',name:'login',component:LoginView,meta:{title:'Вход',public:true}},
  {path:'/recover',component:()=>import('@/modules/auth/RecoveryView.vue'),meta:{title:'Восстановление пароля',public:true}},
  {path:'/accounts',component:()=>import('@/modules/auth/AccountsView.vue'),meta:{title:'Пользователи и доступ'}},
  {path:'/',component:DashboardView,meta:{title:'Главная'}},
  {path:'/tours',component:ToursListView,meta:{title:'Туры'}},
  {path:'/tours/new',component:TourEditorView,meta:{title:'Новый тур'}},
  {path:'/tours/:id(\\d+)',component:TourEditorView,meta:{title:'Редактор тура'}},
  {path:'/catalog/:resource(service-items)/:serviceTypeId(\\d+)',component:CatalogView,meta:{title:'Услуги'}},
  {path:'/catalog/service-types/:serviceTypeId(\\d+)/parameters',component:()=>import('@/modules/catalogs/ServiceOptionsView.vue'),meta:{title:'Параметры класса'}},
  {path:'/catalog/service-items/:serviceTypeId(\\d+)/variants/:itemId(\\d+)',component:()=>import('@/modules/catalogs/ServiceOptionsView.vue'),meta:{title:'Варианты услуги'}},
  {path:'/catalog/:resource(visa-deadlines)/:visaId(\\d+)',component:CatalogView,meta:{title:'Календарь подачи'}},
  {path:'/catalog/:resource',component:CatalogView,meta:{title:'Справочник'}},
  {path:'/:pathMatch(.*)*',redirect:'/'},
 ],
})

router.beforeEach(to=>{
 const authenticated=Boolean(currentUser.value)
 if(!to.meta.public&&!authenticated)return{name:'login',query:{returnUrl:to.fullPath}}
 if(to.name==='login'&&authenticated)return '/'
})
