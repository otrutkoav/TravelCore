<script setup lang="ts">
defineProps<{ label: string }>()
const paths: Record<string, string> = {
  Главная: 'M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h7v7h-7z',
  Ценообразование: 'M3 3h9l9 9-9 9-9-9z M8 8h.1 M8 7a1 1 0 1 0 0 2a1 1 0 1 0 0-2',
  Туры: 'M3 7h18v13H3z M9 7V4h6v3 M7 7v13 M17 7v13',
  География: 'M12 22S4 14 4 10a8 8 0 1 1 16 0c0 4-8 12-8 12z M15 10a3 3 0 1 1-6 0a3 3 0 1 1 6 0',
  Отели: 'M4 21V3h16v18 M2 21h20 M8 7h2 M14 7h2 M8 11h2 M14 11h2 M10 21v-6h4v6',
  Авиа: 'M2 14l9-5V4a1.5 1.5 0 0 1 3 0v5l8 5v2l-8-2v4l3 2v1l-5-1-5 1v-1l4-2v-4l-9 2z',
  'Транспорт и услуги': 'M4 17V5q0-2 8-2t8 2v12q0 2-2 2H6q-2 0-2-2z M4 12h16 M7 16h1 M16 16h1 M6 19v2 M18 19v2',
  'Схемы мест': 'M5 11V5a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2v6 M3 10v8h18v-8 M3 14h18 M6 18v3 M18 18v3',
  Финансы: 'M3 5h18v14H3z M3 10h18 M7 15h4',
  Администрирование: 'M15 7a4 4 0 1 1-8 0a4 4 0 1 1 8 0 M3 21v-2a7 6 0 0 1 14 0v2 M20 5v6 M17 8h6',
}
</script>

<template>
  <svg
    aria-hidden="true"
    width="19"
    height="19"
    viewBox="0 0 24 24"
    fill="none"
    stroke="currentColor"
    stroke-width="1.7"
    stroke-linecap="round"
    stroke-linejoin="round"
  >
    <path :d="paths[label]" />
  </svg>
</template>
