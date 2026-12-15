<script setup lang="ts">
defineProps<{ title: string; subtitle?: string; wide?: boolean }>()
defineEmits<{ close: [] }>()
</script>

<template>
  <div class="modal-backdrop" role="presentation" @mousedown.self="$emit('close')">
    <section class="modal" :class="{ 'modal-wide': wide }" role="dialog" aria-modal="true" :aria-label="title">
      <header class="modal-header">
        <div>
          <h2>{{ title }}</h2>
          <p v-if="subtitle">{{ subtitle }}</p>
        </div>
        <button class="modal-close" type="button" aria-label="Закрыть" @click="$emit('close')">×</button>
      </header>
      <div class="modal-body"><slot /></div>
    </section>
  </div>
</template>
