<script setup lang="ts">
import { computed, onScopeDispose, ref, watch } from 'vue'
import { RouterLink, RouterView, useRoute } from 'vue-router'
import { navigation as sections } from '@/app/navigation'
import { useServiceCatalogs } from '@/stores/serviceCatalogs'
import { useAuthStore } from '@/stores/auth'
import SectionIcon from '@/components/SectionIcon.vue'

const route = useRoute()
const auth = useAuthStore()
const catalogs = useServiceCatalogs()
void catalogs.refresh()
onScopeDispose(catalogs.clear)
const navigation = computed(() => sections.map(section => {
  if (!section.children?.some(child => child.to === '/catalog/service-types')) return section
  const children = [...section.children]
  children.splice(1, 0, ...catalogs.classes.map(item => ({
    label: item.Name,
    to: '/catalog/service-items/' + item.Id,
  })))
  return { ...section, children }
}))
const menuOpen = ref(false)
const expanded = ref(new Set(['Ценообразование']))
const environment = window.__TOURCORE_CONFIG__?.environmentName ?? ''
const group = computed(() =>
  navigation.value.find((item) =>
    item.children?.some((child) => route.path === child.to || route.path.startsWith(child.to + '/')),
  ),
)
const title = computed(() =>
  route.path.startsWith('/pricing/') && !route.params.packageId
    ? 'Ценообразование'
    : (group.value?.children?.find((child) => route.path === child.to)?.label ?? route.meta.title),
)

watch(
  [() => route.path, group],
  () => {
    menuOpen.value = false
    if (group.value) expanded.value.add(group.value.label)
  },
  { immediate: true },
)

function toggle(label: string) {
  if (expanded.value.has(label)) expanded.value.delete(label)
  else expanded.value.add(label)
}
</script>

<template>
  <div class="app-shell" @keydown.esc="menuOpen = false">
    <aside id="sidebar" class="sidebar" :class="{ open: menuOpen }">
      <RouterLink class="brand" to="/" @click="menuOpen = false">
        <span class="brand-mark">TC</span>
        <div><strong>TourCore</strong><small>Back Office</small></div>
      </RouterLink>
      <nav class="navigation" aria-label="Основное меню">
        <template v-for="section in navigation" :key="section.label">
          <RouterLink v-if="section.to" :to="section.to" class="nav-link" @click="menuOpen = false">
            <SectionIcon :label="section.label" />{{ section.label }}
          </RouterLink>
          <div v-else>
            <button
              type="button"
              class="nav-link"
              :class="{ current: group?.label === section.label }"
              :aria-expanded="expanded.has(section.label)"
              @click="toggle(section.label)"
            >
              <SectionIcon :label="section.label" />{{ section.label }}<span class="arrow" />
            </button>
            <div v-show="expanded.has(section.label)" class="children">
              <RouterLink
                v-for="child in section.children"
                :key="child.to"
                :to="child.to!"
                class="nav-link"
                :class="{ active: route.path.startsWith(child.to + '/') }"
                @click="menuOpen = false"
                >{{ child.label }}</RouterLink
              >
            </div>
          </div>
        </template>
      </nav>
    </aside>
    <div class="workspace">
      <header class="topbar">
        <button
          class="menu-button"
          aria-label="Меню"
          aria-controls="sidebar"
          :aria-expanded="menuOpen"
          @click="menuOpen = !menuOpen"
        >
          ☰
        </button>
        <div>
          <small>{{ group?.label !== title && group ? group.label : 'Back Office' }}</small>
          <h1>{{ title }}</h1>
        </div>
        <span class="environment"><i v-if="environment" />{{ environment }}</span>
        <span class="admin-user"
          ><b>{{ auth.username.slice(0, 1).toUpperCase() }}</b
          >{{ auth.username }}</span
        >
        <button class="logout-button" type="button" @click="auth.logout()">Выйти</button>
      </header>
      <main class="content" @click="menuOpen = false"><RouterView /></main>
    </div>
  </div>
</template>

<style scoped>
.brand {
  color: white;
  text-decoration: none;
}
.sidebar {
  scrollbar-color: #477365 var(--forest);
  scrollbar-width: thin;
}
.brand strong {
  font-size: 19px;
}
.navigation {
  display: grid;
  gap: 2px;
}
.nav-link {
  display: flex;
  align-items: center;
  gap: 11px;
  background: transparent;
  width: 100%;
  text-align: left;
  border: 0;
  cursor: pointer;
  min-height: 42px;
}
.nav-link:hover,
.nav-link.router-link-active,
.nav-link.active {
  background: #255044;
  color: white;
}
.nav-link.current {
  color: white;
  font-weight: 600;
}
.nav-link.current svg {
  color: var(--gold);
}
.arrow {
  width: 7px;
  height: 7px;
  border: solid currentColor;
  border-width: 0 1.5px 1.5px 0;
  margin-left: auto;
  transform: rotate(-45deg);
}
[aria-expanded='true'] .arrow {
  transform: rotate(45deg);
}
.children {
  border-left: 1px solid #ffffff30;
  margin: 2px 0 8px 21px;
  padding-left: 10px;
}
.children .nav-link {
  font-size: 13px;
  min-height: 34px;
  padding: 8px 10px;
}
.children .router-link-active,
.children .active {
  background: var(--green);
  font-weight: 600;
}
.topbar small {
  text-transform: uppercase;
  letter-spacing: 0.12em;
  color: var(--green);
  font-size: 10px;
  font-weight: 700;
}
.admin-user {
  display: flex;
  gap: 8px;
  align-items: center;
}
.admin-user b {
  border-radius: 50%;
  display: grid;
  place-items: center;
  width: 32px;
  height: 32px;
  background: var(--green-soft);
  color: var(--green);
}
@media (max-width: 650px) {
  .environment,
  .admin-user {
    display: none;
  }
  .logout-button {
    margin-left: auto;
  }
  .topbar h1 {
    font-size: 15px;
  }
}
</style>
