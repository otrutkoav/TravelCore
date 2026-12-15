<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import AppModal from '../components/AppModal.vue'
import ErrorBanner from '../components/ErrorBanner.vue'
import { AppError } from '@/api/http'
import { catalogApi } from '../api/catalog'
import { packagesApi } from '../api/pricing'
import type { LookupItem, PricePackage, PricePackageCommand } from '../api/contracts'

const router = useRouter()
const items = ref<PricePackage[]>([])
const countries = ref<LookupItem[]>([])
const loading = ref(true)
const saving = ref(false)
const error = ref('')
const search = ref('')
const disabledFilter = ref('all')
const countryFilter = ref(0)
const editorOpen = ref(false)
const editingId = ref<number | null>(null)
const form = reactive<PricePackageCommand>({ Name: '', CountryId: 0, IsDisabled: false })

const countryMap = computed(() => new Map(countries.value.map((x) => [x.Id, x.Name])))
const activeCount = computed(() => items.value.filter((x) => !x.IsDisabled).length)

async function load() {
  loading.value = true
  error.value = ''
  try {
    items.value = await packagesApi.list({
      search: search.value || undefined,
      countryId: countryFilter.value || undefined,
      isDisabled: disabledFilter.value === 'all' ? undefined : disabledFilter.value === 'disabled',
    })
  } catch (reason) {
    error.value = message(reason)
  } finally {
    loading.value = false
  }
}

function create() {
  editingId.value = null
  Object.assign(form, { Name: '', CountryId: countries.value[0]?.Id ?? 0, IsDisabled: false })
  editorOpen.value = true
}
function edit(item: PricePackage) {
  editingId.value = item.Id
  Object.assign(form, { Name: item.Name, CountryId: item.CountryId, IsDisabled: item.IsDisabled })
  editorOpen.value = true
}
async function save() {
  saving.value = true
  error.value = ''
  try {
    if (editingId.value) await packagesApi.update(editingId.value, { ...form })
    else await packagesApi.create({ ...form })
    editorOpen.value = false
    await load()
  } catch (reason) {
    error.value = message(reason)
  } finally {
    saving.value = false
  }
}
async function remove(item: PricePackage) {
  if (!confirm(`Удалить ценовой пакет «${item.Name}»?`)) return
  try {
    await packagesApi.remove(item.Id)
    await load()
  } catch (reason) {
    error.value = message(reason)
  }
}
function message(reason: unknown) {
  return reason instanceof AppError || reason instanceof Error ? reason.message : 'Неизвестная ошибка.'
}
function formatDate(value: string) {
  return new Intl.DateTimeFormat('ru-RU', { dateStyle: 'medium' }).format(new Date(value))
}

onMounted(async () => {
  try {
    countries.value = await catalogApi.countries()
  } catch (reason) {
    error.value = message(reason)
  }
  await load()
})
</script>

<template>
  <div class="page-heading">
    <div>
      <p class="eyebrow">Структура ценообразования</p>
      <h2>Ценовые пакеты</h2>
      <p>Объединяйте ценовые блоки по стране и коммерческому назначению.</p>
    </div>
    <button class="primary-button" type="button" @click="create">Создать пакет</button>
  </div>
  <ErrorBanner :message="error" />
  <div class="stat-row">
    <div class="stat-card">
      <span>Всего пакетов</span><strong>{{ items.length }}</strong>
    </div>
    <div class="stat-card">
      <span>Доступны для работы</span><strong>{{ activeCount }}</strong>
    </div>
    <div class="stat-card accent">
      <span>Страны в выборке</span><strong>{{ new Set(items.map((x) => x.CountryId)).size }}</strong>
    </div>
  </div>
  <section class="data-panel">
    <div class="toolbar">
      <label class="search-box"
        ><span>⌕</span><input v-model="search" placeholder="Поиск по названию" @keyup.enter="load"
      /></label>
      <select v-model.number="countryFilter" @change="load">
        <option :value="0">Все страны</option>
        <option v-for="country in countries" :key="country.Id" :value="country.Id">{{ country.Name }}</option>
      </select>
      <select v-model="disabledFilter" @change="load">
        <option value="all">Все статусы</option>
        <option value="active">Активные</option>
        <option value="disabled">Отключённые</option>
      </select>
      <button class="secondary-button" type="button" @click="load">Обновить</button>
    </div>
    <div v-if="loading" class="loading-state">Загружаем ценовые пакеты…</div>
    <div v-else-if="!items.length" class="empty-state">
      <span>◇</span>
      <h3>Пакетов пока нет</h3>
      <p>Создайте первый пакет, чтобы добавить в него ценовые блоки.</p>
      <button class="primary-button" @click="create">Создать пакет</button>
    </div>
    <div v-else class="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Название</th>
            <th>Страна</th>
            <th>Статус</th>
            <th>Создан</th>
            <th class="actions-column"></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in items" :key="item.Id">
            <td>
              <button class="entity-link" @click="router.push(`/pricing/packages/${item.Id}/blocks`)">
                <strong>{{ item.Name }}</strong
                ><span>ID {{ item.Id }}</span>
              </button>
            </td>
            <td>{{ countryMap.get(item.CountryId) || `Страна #${item.CountryId}` }}</td>
            <td>
              <span class="status-badge" :class="item.IsDisabled ? 'neutral' : 'success'">{{
                item.IsDisabled ? 'Отключён' : 'Активен'
              }}</span>
            </td>
            <td>
              <span class="date-value">{{ formatDate(item.CreatedAt) }}</span
              ><small>{{ item.CreatedByUserId }}</small>
            </td>
            <td>
              <div class="row-actions">
                <button title="Открыть блоки" @click="router.push(`/pricing/packages/${item.Id}/blocks`)">▦</button
                ><button title="Редактировать" @click="edit(item)">✎</button
                ><button class="danger-icon" title="Удалить" @click="remove(item)">×</button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>

  <AppModal
    v-if="editorOpen"
    :title="editingId ? 'Редактировать пакет' : 'Новый ценовой пакет'"
    subtitle="Пакет объединяет ценовые блоки одной страны."
    @close="editorOpen = false"
  >
    <form @submit.prevent="save">
      <div class="form-grid one-column">
        <label class="field"
          ><span>Название *</span
          ><input v-model.trim="form.Name" required maxlength="254" placeholder="Например, Турция · Лето 2027"
        /></label>
        <label class="field"
          ><span>Страна *</span
          ><select v-model.number="form.CountryId" required>
            <option disabled :value="0">Выберите страну</option>
            <option v-for="country in countries" :key="country.Id" :value="country.Id">{{ country.Name }}</option>
          </select></label
        >
        <label class="check-field"
          ><input v-model="form.IsDisabled" type="checkbox" /><span
            ><strong>Пакет отключён</strong
            ><small>Его нельзя использовать для новых рабочих сценариев.</small></span
          ></label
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
