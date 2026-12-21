<script setup lang="ts">
import { computed, onMounted, reactive, ref, watch } from 'vue'
import BlockSupplier from '../components/BlockSupplier.vue'
import { useBlockSuppliers } from '../useBlockSuppliers'
import AppModal from '../components/AppModal.vue'
import ErrorBanner from '../components/ErrorBanner.vue'
import { AppError } from '@/api/http'
import { catalogApi } from '../api/catalog'
import { blocksApi, packagesApi, pricingLookupsApi } from '../api/pricing'
import type { LookupItem, PriceBlock, PriceBlockCommand, PricePackage, Season, SPOType } from '../api/contracts'
const countries = ref<LookupItem[]>([]),
  packages = ref<PricePackage[]>([]),
  seasons = ref<Season[]>([]),
  spoTypes = ref<SPOType[]>([]),
  serviceTypes = ref<LookupItem[]>([]),
  currencies = ref<LookupItem[]>([]),
  items = ref<PriceBlock[]>([])
const loading = ref(false),
  packagesLoading = ref(false),
  loaded = ref(false),
  error = ref(''),
  page = ref(1),
  totalCount = ref(0),
  pageSize = ref(50),
  sortBy = ref('CreatedAt'),
  sortDescending = ref(true)
const saving = ref(false),
  editorOpen = ref(false),
  editingId = ref<number | null>(null),
  busyBlockId = ref<number | null>(null)
const form = reactive<PriceBlockCommand>({
  PricePackageId: 0,
  SPOTypeId: 0,
  SeasonId: 0,
  ServiceTypeId: 0,
  PartnerId: 0,
  CurrencyId: 0,
  Name: '',
  Code: '',
  Description: '',
  Comment: '',
  OnlineInfoText: '',
  SaleStartsAt: null,
  SaleEndsAt: null,
  DaysBeforeCheckInFrom: null,
  DaysBeforeCheckInTo: null,
  ExcludeFromRecalculation: false,
})
const allStates = [0, 1, 2, 3, 4],
  stateOptions = ['Новый', 'Предактивирован', 'Активирован для нетто', 'Активирован', 'Деактивирован']
const filters = reactive({
  countryId: 0,
  pricePackageId: 0,
  search: '',
  states: [...allStates],
  seasonId: 0,
  spoTypeId: 0,
  serviceTypeId: 0,
  saleDate: '',
  createdFrom: '',
  activatedForNetFrom: '',
  activatedFrom: '',
})
const canLoad = computed(() => filters.countryId > 0 && filters.pricePackageId > 0 && !loading.value),
  totalPages = computed(() => Math.max(1, Math.ceil(totalCount.value / pageSize.value)))
const maps = computed(() => ({
  season: new Map(seasons.value.map((x) => [x.Id, x.Name])),
  spo: new Map(spoTypes.value.map((x) => [x.Id, x.Name])),
  service: new Map(serviceTypes.value.map((x) => [x.Id, x.Name])),
}))
const stateSummary = computed(() =>
  filters.states.length === allStates.length
    ? 'Все состояния'
    : filters.states.length
      ? `Выбрано: ${filters.states.length}`
      : 'Не выбрано',
)
watch(
  () => filters.countryId,
  async (id) => {
    filters.pricePackageId = 0
    packages.value = []
    items.value = []
    loaded.value = false
    totalCount.value = 0
    if (!id) return
    packagesLoading.value = true
    try {
      packages.value = await packagesApi.list({ countryId: id, isDisabled: false })
    } catch (e) {
      error.value = message(e)
    } finally {
      packagesLoading.value = false
    }
  },
)
async function load(targetPage = 1) {
  if (!canLoad.value) return
  loading.value = true
  error.value = ''
  const p: Record<string, unknown> = {
    pricePackageId: filters.pricePackageId,
    page: targetPage,
    sortBy: sortBy.value,
    sortDirection: sortDescending.value ? 1 : 0,
  }
  if (filters.search.trim()) p.search = filters.search.trim()
  if (filters.states.length !== allStates.length) p.states = filters.states.length ? filters.states : [255]
  if (filters.seasonId) p.seasonId = filters.seasonId
  if (filters.spoTypeId) p.spoTypeId = filters.spoTypeId
  if (filters.serviceTypeId) p.serviceTypeId = filters.serviceTypeId
  if (filters.saleDate) p.saleDate = filters.saleDate
  if (filters.createdFrom) p.createdFrom = filters.createdFrom
  if (filters.activatedForNetFrom) p.activatedForNetFrom = filters.activatedForNetFrom
  if (filters.activatedFrom) p.activatedFrom = filters.activatedFrom
  try {
    const r = await blocksApi.search(p)
    items.value = r.Items
    page.value = r.Page
    pageSize.value = r.PageSize
    totalCount.value = r.TotalCount
    loaded.value = true
  } catch (e) {
    error.value = message(e)
  } finally {
    loading.value = false
  }
}
function toggleAllStates() {
  filters.states = filters.states.length === allStates.length ? [] : [...allStates]
}
function stateLabel(s: number) {
  return stateOptions[s] ?? `Статус ${s}`
}
function stateClass(s: number) {
  return s === 3 ? 'success' : s === 4 ? 'neutral' : s === 1 || s === 2 ? 'warning' : 'info'
}
function formatDate(v?: string | null) {
  return v ? new Intl.DateTimeFormat('ru-RU', { dateStyle: 'medium' }).format(new Date(v)) : '—'
}
const { supplierLabel } = useBlockSuppliers(items)
const editingBlock = computed(() => items.value.find(block => block.Id === editingId.value))
function message(e: unknown) {
  if (e instanceof AppError && e.fieldErrors.PartnerId?.length) return e.fieldErrors.PartnerId.join(' ')
  return e instanceof AppError || e instanceof Error ? e.message : 'Неизвестная ошибка.'
}
function edit(x: PriceBlock) {
  error.value = ''
  editingId.value = x.Id
  Object.assign(form, {
    PricePackageId: x.PricePackageId,
    SPOTypeId: x.SPOTypeId,
    SeasonId: x.SeasonId,
    ServiceTypeId: x.ServiceTypeId,
    PartnerId: x.PartnerId,
    CurrencyId: x.CurrencyId,
    Name: x.Name,
    Code: x.Code,
    Description: x.Description,
    Comment: x.Comment ?? '',
    OnlineInfoText: x.OnlineInfoText ?? '',
    SaleStartsAt: toLocal(x.SaleStartsAt),
    SaleEndsAt: toLocal(x.SaleEndsAt),
    DaysBeforeCheckInFrom: x.DaysBeforeCheckInFrom,
    DaysBeforeCheckInTo: x.DaysBeforeCheckInTo,
    ExcludeFromRecalculation: x.ExcludeFromRecalculation,
  })
  editorOpen.value = true
}
async function save() {
  if (!editingId.value) return
  saving.value = true
  error.value = ''
  try {
    await blocksApi.update(editingId.value, {
      ...form,
      SaleStartsAt: toIso(form.SaleStartsAt),
      SaleEndsAt: toIso(form.SaleEndsAt),
      Code: form.Code || null,
      Description: form.Description || null,
      Comment: form.Comment || null,
      OnlineInfoText: form.OnlineInfoText || null,
    })
    editorOpen.value = false
    await load(page.value)
  } catch (e) {
    error.value = message(e)
  } finally {
    saving.value = false
  }
}
async function changeState(x: PriceBlock, event: Event) {
  const select = event.target as HTMLSelectElement,
    newState = Number(select.value),
    oldState = x.State
  if (newState === oldState) return
  busyBlockId.value = x.Id
  error.value = ''
  try {
    await blocksApi.changeState(x.Id, newState)
    x.State = newState
  } catch (e) {
    select.value = String(oldState)
    error.value = message(e)
  } finally {
    busyBlockId.value = null
  }
}
function toLocal(v?: string | null) {
  return v ? v.slice(0, 16) : null
}
function toIso(v?: string | null) {
  return v ? new Date(v).toISOString() : null
}
function sort(field: string) {
  if (sortBy.value === field) sortDescending.value = !sortDescending.value
  else {
    sortBy.value = field
    sortDescending.value = false
  }
  load(1)
}
function sortMark(field: string) {
  return sortBy.value === field ? (sortDescending.value ? ' ↓' : ' ↑') : ''
}
onMounted(async () => {
  try {
    ;[countries.value, seasons.value, spoTypes.value, serviceTypes.value, currencies.value] = await Promise.all([
      catalogApi.countries(),
      pricingLookupsApi.seasons(),
      pricingLookupsApi.spoTypes(),
      catalogApi.serviceTypes(),
      catalogApi.currencies(),
    ])
  } catch (e) {
    error.value = message(e)
  }
})
</script>
<template>
  <div class="page-heading">
    <div>
      <p class="eyebrow">Структура ценообразования</p>
      <h2>Ценовые блоки</h2>
      <p>Поиск ценовых блоков без перехода через карточку ценового пакета.</p>
    </div>
  </div>
  <ErrorBanner :message="error" />
  <section class="data-panel">
    <div class="block-filter-grid">
      <label class="field required-field"
        ><span>Страна *</span
        ><select v-model.number="filters.countryId">
          <option :value="0">Выберите страну…</option>
          <option v-for="x in countries" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
        </select></label
      ><label class="field required-field"
        ><span>Ценовой пакет *</span
        ><select v-model.number="filters.pricePackageId" :disabled="!filters.countryId || packagesLoading">
          <option :value="0">{{ packagesLoading ? 'Загрузка…' : 'Выберите ценовой пакет…' }}</option>
          <option v-for="x in packages" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
        </select></label
      ><label class="field"
        ><span>Название или код</span
        ><input v-model.trim="filters.search" placeholder="Введите название или код" @keyup.enter="load(1)"
      /></label>
      <div class="field">
        <span>Состояние</span>
        <details class="state-filter">
          <summary>{{ stateSummary }}</summary>
          <div>
            <label
              ><input
                type="checkbox"
                :checked="filters.states.length === allStates.length"
                @change="toggleAllStates"
              />
              <strong>Все</strong></label
            ><label v-for="(name, state) in stateOptions" :key="state"
              ><input v-model="filters.states" type="checkbox" :value="state" /> {{ name }}</label
            >
          </div>
        </details>
      </div>
      <label class="field"
        ><span>Сезон</span
        ><select v-model.number="filters.seasonId">
          <option :value="0">Все</option>
          <option v-for="x in seasons" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
        </select></label
      ><label class="field"
        ><span>Тип ценового блока</span
        ><select v-model.number="filters.spoTypeId">
          <option :value="0">Все</option>
          <option v-for="x in spoTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
        </select></label
      ><label class="field"
        ><span>Класс услуги</span
        ><select v-model.number="filters.serviceTypeId">
          <option :value="0">Все</option>
          <option v-for="x in serviceTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
        </select></label
      >
      <label class="field"><span>Дата продажи</span><input v-model="filters.saleDate" type="date" /></label
      ><label class="field"><span>Дата создания с</span><input v-model="filters.createdFrom" type="date" /></label
      ><label class="field"
        ><span>Дата активации для нетто с</span><input v-model="filters.activatedForNetFrom" type="date" /></label
      ><label class="field"
        ><span>Дата активации с</span><input v-model="filters.activatedFrom" type="date"
      /></label>
      <div class="block-filter-actions">
        <span v-if="!canLoad && !loading">Выберите страну и ценовой пакет</span
        ><button class="primary-button" :disabled="!canLoad" @click="load(1)">
          {{ loading ? 'Загружаем…' : 'Загрузить' }}
        </button>
      </div>
    </div>
    <div v-if="loading" class="loading-state">Загружаем ценовые блоки…</div>
    <div v-else-if="!loaded" class="empty-state compact-empty">
      <span>▤</span>
      <h3>Задайте параметры поиска</h3>
      <p>Список загрузится после выбора страны, ценового пакета и нажатия «Загрузить».</p>
    </div>
    <div v-else-if="!items.length" class="empty-state compact-empty">
      <span>⌕</span>
      <h3>Ничего не найдено</h3>
    </div>
    <template v-else
      ><div class="table-wrap">
        <table class="blocks-table">
          <thead>
            <tr>
              <th
                v-for="column in [
                  { f: 'Name', l: 'Название' },
                  { f: 'PartnerId', l: 'Поставщик' },
                  { f: 'ServiceTypeId', l: 'Класс услуги' },
                  { f: 'SeasonId', l: 'Сезон' },
                  { f: 'SPOTypeId', l: 'Тип ЦБ' },
                  { f: 'CreatedAt', l: 'Дата создания' },
                  { f: 'ActivatedAt', l: 'Дата активации' },
                  { f: 'State', l: 'Состояние' },
                  { f: 'DeactivatedAt', l: 'Дата деактивации' },
                  { f: 'ActivatedForNetAt', l: 'Активация для нетто' },
                  { f: 'SaleStartsAt', l: 'Начало продаж' },
                  { f: 'SaleEndsAt', l: 'Окончание продаж' },
                  { f: 'DaysBeforeCheckInFrom', l: 'Дней до заезда от' },
                  { f: 'DaysBeforeCheckInTo', l: 'Дней до заезда до' },
                ]"
                :key="column.f"
              >
                <button class="sort-header" @click="sort(column.f)">{{ column.l }}{{ sortMark(column.f) }}</button>
              </th>
              <th>Комментарий</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="x in items" :key="x.Id">
              <td>
                <button class="entity-link" @click="edit(x)">
                  <strong>{{ x.Name }}</strong
                  ><span>{{ x.Code || `ID ${x.Id}` }}</span>
                </button>
              </td>
              <td>{{ supplierLabel(x.PartnerId) }}</td>
              <td>{{ maps.service.get(x.ServiceTypeId) || `#${x.ServiceTypeId}` }}</td>
              <td>{{ maps.season.get(x.SeasonId) || `#${x.SeasonId}` }}</td>
              <td>{{ maps.spo.get(x.SPOTypeId) || `#${x.SPOTypeId}` }}</td>
              <td>{{ formatDate(x.CreatedAt) }}</td>
              <td>{{ formatDate(x.ActivatedAt) }}</td>
              <td>
                <select
                  class="state-inline-select"
                  :class="stateClass(x.State)"
                  :value="x.State"
                  :disabled="busyBlockId === x.Id"
                  @change="changeState(x, $event)"
                >
                  <option v-for="(name, state) in stateOptions" :key="state" :value="state">{{ name }}</option>
                </select>
              </td>
              <td>{{ formatDate(x.DeactivatedAt) }}</td>
              <td>{{ formatDate(x.ActivatedForNetAt) }}</td>
              <td>{{ formatDate(x.SaleStartsAt) }}</td>
              <td>{{ formatDate(x.SaleEndsAt) }}</td>
              <td>{{ x.DaysBeforeCheckInFrom ?? '—' }}</td>
              <td>{{ x.DaysBeforeCheckInTo ?? '—' }}</td>
              <td class="comment-cell" :title="x.Comment || ''">{{ x.Comment || '—' }}</td>
            </tr>
          </tbody>
        </table>
      </div>
      <div class="pagination">
        <span>Всего: {{ totalCount }} · по 50 записей</span
        ><button class="secondary-button small" :disabled="page <= 1" @click="load(page - 1)">Назад</button
        ><strong>{{ page }} / {{ totalPages }}</strong
        ><button class="secondary-button small" :disabled="page >= totalPages" @click="load(page + 1)">
          Далее
        </button>
      </div></template
    >
  </section>
  <AppModal
    v-if="editorOpen"
    wide
    title="Редактировать ценовой блок"
    subtitle="Изменение общих параметров ценового блока."
    @close="editorOpen = false"
    ><form @submit.prevent="save">
      <ErrorBanner :message="error" />
      <div class="form-section">
        <h3>Основные данные</h3>
        <div class="form-grid">
          <label class="field wide"
            ><span>Название *</span><input v-model.trim="form.Name" required maxlength="254" /></label
          ><label class="field"
            ><span>Класс услуги *</span
            ><select v-model.number="form.ServiceTypeId" required>
              <option v-for="x in serviceTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
            </select></label
          ><label class="field"
            ><span>Тип ценового блока *</span
            ><select v-model.number="form.SPOTypeId" required>
              <option v-for="x in spoTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
            </select></label
          ><label class="field"
            ><span>Сезон *</span
            ><select v-model.number="form.SeasonId" required>
              <option v-for="x in seasons" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
            </select></label
          ><label class="field"
            ><span>Валюта *</span
            ><select v-model.number="form.CurrencyId" required>
              <option v-for="x in currencies" :key="x.Id" :value="x.Id">
                {{ x.Code || x.Name }} · {{ x.Name }}
              </option>
            </select></label
          ><BlockSupplier
            v-model="form.PartnerId"
            :locked="!!editingId && !editingBlock?.CanChangePartner"
            :label="form.PartnerId === editingBlock?.PartnerId ? supplierLabel(form.PartnerId) : ''"
          /><label class="field"><span>Код</span><input v-model.trim="form.Code" maxlength="254" /></label
          ><label class="field wide"
            ><span>Описание</span><textarea v-model.trim="form.Description" maxlength="254" rows="2"></textarea>
          </label>
        </div>
      </div>
      <div class="form-section">
        <h3>Период и ограничения продаж</h3>
        <div class="form-grid">
          <label class="field"
            ><span>Продажи с</span><input v-model="form.SaleStartsAt" type="datetime-local" /></label
          ><label class="field"
            ><span>Продажи до</span><input v-model="form.SaleEndsAt" type="datetime-local" /></label
          ><label class="field"
            ><span>Дней до заезда: от</span
            ><input v-model.number="form.DaysBeforeCheckInFrom" type="number" min="0" /></label
          ><label class="field"
            ><span>Дней до заезда: до</span
            ><input v-model.number="form.DaysBeforeCheckInTo" type="number" min="0" /></label
          ><label class="field wide"
            ><span>Внутренний комментарий</span
            ><textarea v-model.trim="form.Comment" maxlength="1024" rows="2"></textarea></label
          ><label class="field wide"
            ><span>Информация для онлайна</span
            ><textarea v-model.trim="form.OnlineInfoText" maxlength="1024" rows="2"></textarea></label
          ><label class="check-field wide"
            ><input v-model="form.ExcludeFromRecalculation" type="checkbox" /><span
              ><strong>Исключить из перерасчёта</strong></span
            ></label
          >
        </div>
      </div>
      <div class="modal-actions">
        <button class="secondary-button" type="button" @click="editorOpen = false">Отмена</button
        ><button class="primary-button" :disabled="saving || !form.PartnerId" type="submit">
          {{ saving ? 'Сохраняем…' : 'Сохранить' }}
        </button>
      </div>
    </form></AppModal
  >
</template>
