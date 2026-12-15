<script setup lang="ts">
import './styles/main.css'
</script>

<template>
  <div class="pricing-module">
    <RouterView :key="$route.path" />
  </div>
</template>
