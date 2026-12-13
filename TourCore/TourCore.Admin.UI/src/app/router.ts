import { createRouter, createWebHashHistory } from 'vue-router'
import DashboardView from '@/modules/dashboard/DashboardView.vue'
import CatalogView from '@/modules/catalogs/CatalogView.vue'
import ToursListView from '@/modules/tours/ToursListView.vue'
import TourEditorView from '@/modules/tours/TourEditorView.vue'
import LoginView from '@/modules/auth/LoginView.vue'
import { accessTokenStorage } from '@/api/http'

export const router=createRouter({
 history:createWebHashHistory(),
 routes:[
  {path:'/login',name:'login',component:LoginView,meta:{title:'Вход',public:true}},
  {path:'/recover',component:()=>import('@/modules/auth/RecoveryView.vue'),meta:{title:'Восстановление пароля',public:true}},
  {path:'/accounts',component:()=>import('@/modules/auth/AccountsView.vue'),meta:{title:'Пользователи и доступ'}},
  {path:'/',component:DashboardView,meta:{title:'Главная'}},
  {path:'/tours',component:ToursListView,meta:{title:'Туры'}},
  {path:'/tours/new',component:TourEditorView,meta:{title:'Новый тур'}},
  {path:'/tours/:id(\\d+)',component:TourEditorView,meta:{title:'Редактор тура'}},
  {path:'/catalog/:resource',component:CatalogView,meta:{title:'Справочник'}},
  {path:'/:pathMatch(.*)*',redirect:'/'},
 ],
})

router.beforeEach(to=>{
 const authenticated=Boolean(accessTokenStorage.get())
 if(!to.meta.public&&!authenticated)return{name:'login',query:{returnUrl:to.fullPath}}
 if(to.name==='login'&&authenticated)return typeof to.query.returnUrl==='string'?to.query.returnUrl:'/'
})
