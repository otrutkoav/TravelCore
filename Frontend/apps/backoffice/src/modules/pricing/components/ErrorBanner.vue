<script setup lang="ts">
defineProps<{ message: string }>()
</script>
<template>
  <div v-if="message" class="error-banner" role="alert">
    <strong>Не удалось выполнить операцию</strong><span>{{ message }}</span>
  </div>
</template>
