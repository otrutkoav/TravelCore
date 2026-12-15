<script setup lang="ts">
import SectionIcon from '@/components/SectionIcon.vue'

const shortcuts = [
  {
    icon: 'Ценообразование',
    name: 'Цены услуг',
    to: '/pricing/prices',
    hint: 'Цены проживания, питания и перелётов',
  },
  { icon: 'Туры', name: 'Туры', to: '/tours', hint: 'Даты, программы и состав услуг' },
  { icon: 'Отели', name: 'Отели', to: '/catalog/hotels', hint: 'Карточки отелей, категории и размещение' },
  { icon: 'География', name: 'Города', to: '/catalog/cities', hint: 'Страны, города и курорты' },
  { icon: 'Авиа', name: 'Чартеры', to: '/catalog/charters', hint: 'Маршруты и расписания перелётов' },
  {
    icon: 'Администрирование',
    name: 'Пользователи и доступ',
    to: '/accounts',
    hint: 'Учётные записи, пароли и роли',
  },
]
</script>

<template>
  <section>
    <div class="page-heading">
      <div>
        <p class="eyebrow">TourCore</p>
        <h2>Рабочий стол</h2>
      </div>
    </div>
    <div class="dashboard-grid">
      <RouterLink v-for="item in shortcuts" :key="item.to" :to="item.to" class="feature-card">
        <span><SectionIcon :label="item.icon" />{{ item.icon }}</span>
        <strong>{{ item.name }}</strong>
        <p>{{ item.hint }}</p>
      </RouterLink>
    </div>
  </section>
</template>

<style scoped>
.dashboard-grid {
  grid-template-columns: repeat(auto-fit, minmax(min(100%, 295px), 1fr));
}
.feature-card span {
  display: flex;
  align-items: center;
  gap: 8px;
}
.feature-card:hover {
  border-color: var(--green);
  box-shadow: var(--shadow);
}
.feature-card:first-child {
  background: var(--forest);
  color: white;
}
.feature-card:first-child span {
  color: var(--gold);
}
.feature-card:first-child p {
  color: #d1ded9;
}
</style>
