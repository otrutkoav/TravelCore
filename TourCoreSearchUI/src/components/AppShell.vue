<script setup lang="ts">
const environmentName=window.__TOURCORE_SEARCH_CONFIG__?.environmentName??'Локальная разработка'
</script>
<template><div class="app-shell"><header class="topbar"><div class="brand"><span>TC</span><div><strong>TourCore</strong><small>Поиск туров</small></div></div><div class="spacer"/><span class="environment">● {{environmentName}}</span></header><main class="content"><slot/></main></div></template>
