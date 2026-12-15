<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import AppModal from '../components/AppModal.vue'
import ErrorBanner from '../components/ErrorBanner.vue'
import { AppError } from '@/api/http'
import { spoTypesApi } from '../api/pricing'
import type { SPOType, SPOTypeCommand } from '../api/contracts'

const items = ref<SPOType[]>([])
const loading = ref(true)
const saving = ref(false)
const error = ref('')
const search = ref('')
const editorOpen = ref(false)
const editingId = ref<number | null>(null)
const form = reactive<SPOTypeCommand>({ Name: '', NameLat: '' })

const filteredItems = computed(() => {
  const value = search.value.trim().toLocaleLowerCase('ru-RU')
  if (!value) return items.value
  return items.value.filter(
    (item) =>
      item.Name.toLocaleLowerCase('ru-RU').includes(value) ||
      item.NameLat.toLocaleLowerCase('ru-RU').includes(value) ||
      String(item.Id).includes(value),
  )
})

async function load() {
  loading.value = true
  error.value = ''
  try {
    items.value = await spoTypesApi.list()
  } catch (reason) {
    error.value = message(reason)
  } finally {
    loading.value = false
  }
}

function create() {
  editingId.value = null
  Object.assign(form, { Name: '', NameLat: '' })
  editorOpen.value = true
}

function edit(item: SPOType) {
  editingId.value = item.Id
  Object.assign(form, { Name: item.Name, NameLat: item.NameLat })
  editorOpen.value = true
}

async function save() {
  saving.value = true
  error.value = ''
  try {
    const command = { Name: form.Name.trim(), NameLat: form.NameLat.trim() }
    if (editingId.value !== null) await spoTypesApi.update(editingId.value, command)
    else await spoTypesApi.create(command)
    editorOpen.value = false
    await load()
  } catch (reason) {
    error.value = message(reason)
  } finally {
    saving.value = false
  }
}

async function remove(item: SPOType) {
  if (!confirm(`Удалить тип SPO «${item.Name}»?`)) return
  error.value = ''
  try {
    await spoTypesApi.remove(item.Id)
    await load()
  } catch (reason) {
    error.value = message(reason)
  }
}

function message(reason: unknown) {
  return reason instanceof AppError || reason instanceof Error ? reason.message : 'Неизвестная ошибка.'
}

function formatDate(value?: string | null) {
  if (!value) return '—'
  return new Intl.DateTimeFormat('ru-RU', { dateStyle: 'medium', timeStyle: 'short' }).format(new Date(value))
}

onMounted(load)
</script>

<template>
  <div class="page-heading">
    <div>
      <p class="eyebrow">Справочники ценообразования</p>
      <h2>Типы SPO</h2>
      <p>Классифицируйте ценовые блоки: базовые цены, специальные предложения, контрактные и другие типы.</p>
    </div>
    <button class="primary-button" type="button" @click="create">Создать тип SPO</button>
  </div>

  <ErrorBanner :message="error" />

  <div class="stat-row">
    <div class="stat-card">
      <span>Всего типов</span><strong>{{ items.length }}</strong>
    </div>
    <div class="stat-card">
      <span>В текущей выборке</span><strong>{{ filteredItems.length }}</strong>
    </div>
    <div class="stat-card accent"><span>Используются ценовыми блоками</span><strong>Справочник</strong></div>
  </div>

  <section class="data-panel">
    <div class="toolbar">
      <label class="search-box"
        ><span>⌕</span><input v-model="search" placeholder="Название, альтернативное название или ID"
      /></label>
      <button class="secondary-button" type="button" @click="load">Обновить</button>
    </div>

    <div v-if="loading" class="loading-state">Загружаем типы SPO…</div>
    <div v-else-if="!filteredItems.length" class="empty-state">
      <span>◇</span>
      <h3>{{ items.length ? 'Ничего не найдено' : 'Типов SPO пока нет' }}</h3>
      <p>
        {{ items.length ? 'Измените поисковый запрос.' : 'Создайте первый тип для классификации ценовых блоков.' }}
      </p>
      <button v-if="!items.length" class="primary-button" type="button" @click="create">Создать тип SPO</button>
    </div>
    <div v-else class="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Название</th>
            <th>Альтернативное название</th>
            <th>Изменён</th>
            <th>Создал</th>
            <th class="actions-column"></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in filteredItems" :key="item.Id">
            <td>
              <strong>{{ item.Name }}</strong
              ><small>ID {{ item.Id }}</small>
            </td>
            <td>{{ item.NameLat || '—' }}</td>
            <td>
              <span class="date-value">{{ formatDate(item.UpdatedAt || item.CreatedAt) }}</span>
            </td>
            <td>{{ item.CreatedByUserId }}</td>
            <td>
              <div class="row-actions">
                <button title="Редактировать" type="button" @click="edit(item)">✎</button
                ><button class="danger-icon" title="Удалить" type="button" @click="remove(item)">×</button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>

  <AppModal
    v-if="editorOpen"
    :title="editingId !== null ? 'Редактировать тип SPO' : 'Новый тип SPO'"
    subtitle="Тип SPO используется при создании ценового блока."
    @close="editorOpen = false"
  >
    <form @submit.prevent="save">
      <div class="form-grid one-column">
        <label class="field"
          ><span>Название *</span
          ><input v-model.trim="form.Name" required maxlength="20" placeholder="Например, SPO" /><small
            >Не более 20 символов.</small
          ></label
        >
        <label class="field"
          ><span>Альтернативное название *</span
          ><input
            v-model.trim="form.NameLat"
            required
            maxlength="20"
            placeholder="Например, Special offer"
          /><small>Латинское или альтернативное название, не более 20 символов.</small></label
        >
      </div>
      <div class="modal-actions">
        <button class="secondary-button" type="button" @click="editorOpen = false">Отмена</button
        ><button class="primary-button" :disabled="saving" type="submit">
          {{ saving ? 'Сохраняем…' : 'Сохранить' }}
        </button>
      </div>
    </form>
  </AppModal>
</template>
