<script setup lang="ts">
import { onMounted, onUnmounted } from 'vue'
import { RouterView, useRoute, useRouter } from 'vue-router'
import AppShell from '@/components/AppShell.vue'

const route = useRoute()
const router = useRouter()
function returnToLogin() {
  if (route.name !== 'login') void router.replace({ name: 'login', query: { returnUrl: route.fullPath, reason: 'expired' } })
}
onMounted(() => window.addEventListener('tourcore:unauthorized', returnToLogin))
onUnmounted(() => window.removeEventListener('tourcore:unauthorized', returnToLogin))
</script>

<template>
  <RouterView v-if="route.meta.public" />
  <AppShell v-else><RouterView /></AppShell>
</template>
