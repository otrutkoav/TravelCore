<script setup lang="ts">
import { computed, ref } from 'vue'
import { RouterLink, RouterView, useRoute, useRouter } from 'vue-router'
import { navigation } from '@/app/navigation'
import { useAuthStore } from '@/stores/auth'

const route=useRoute()
const router=useRouter()
const auth=useAuthStore()
const menuOpen=ref(false)
const title=computed(()=>String(route.meta.title??'TourCore Admin'))
const environment=window.__TOURCORE_CONFIG__?.environmentName??'Environment'
function logout(){auth.logout();void router.push({name:'login'})}
</script>

<template>
 <div class="app-shell">
  <aside class="sidebar" :class="{open:menuOpen}">
   <div class="brand"><span class="brand-mark">TC</span><div><strong>TourCore</strong><small>Administration</small></div></div>
   <nav class="navigation">
    <template v-for="section in navigation" :key="section.label">
     <RouterLink v-if="section.to" :to="section.to" class="nav-link">{{section.label}}</RouterLink>
     <section v-else class="nav-section">
      <h2>{{section.label}}</h2>
      <RouterLink v-for="child in section.children" :key="child.label" :to="child.to!" class="nav-link">{{child.label}}</RouterLink>
     </section>
    </template>
   </nav>
  </aside>
  <div class="workspace">
   <header class="topbar">
    <button class="menu-button" @click="menuOpen=!menuOpen">☰</button>
    <h1>{{title}}</h1>
    <span class="environment"><i></i>{{environment}}</span>
    <span class="admin-user">{{auth.username}}</span>
    <button class="logout-button" type="button" @click="logout">Выйти</button>
   </header>
   <main class="content"><RouterView /></main>
  </div>
 </div>
</template>
