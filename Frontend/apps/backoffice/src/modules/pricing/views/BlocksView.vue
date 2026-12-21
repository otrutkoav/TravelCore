<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import BlockSupplier from '../components/BlockSupplier.vue'
import { useBlockSuppliers } from '../useBlockSuppliers'
import AppModal from '../components/AppModal.vue'
import ErrorBanner from '../components/ErrorBanner.vue'
import { AppError } from '@/api/http'
import { catalogApi } from '../api/catalog'
import { blocksApi, packagesApi, pricingLookupsApi } from '../api/pricing'
import type { LookupItem, PriceBlock, PriceBlockCommand, PricePackage, Season, SPOType } from '../api/contracts'

const route = useRoute()
const router = useRouter()
const packageId = Number(route.params.packageId)
const pricePackage = ref<PricePackage | null>(null)
const items = ref<PriceBlock[]>([])
const spoTypes = ref<SPOType[]>([])
const seasons = ref<Season[]>([])
const serviceTypes = ref<LookupItem[]>([])
const currencies = ref<LookupItem[]>([])
const loading = ref(true)
const saving = ref(false)
const error = ref('')
const busyBlockId = ref<number | null>(null)
const editorOpen = ref(false)
const editingId = ref<number | null>(null)
const serviceFilter = ref(0)
const form = reactive<PriceBlockCommand>(emptyForm())

const filteredItems = computed(() =>
  serviceFilter.value ? items.value.filter((x) => x.ServiceTypeId === serviceFilter.value) : items.value,
)
const serviceMap = computed(() => new Map(serviceTypes.value.map((x) => [x.Id, x.Name])))
const currencyMap = computed(() => new Map(currencies.value.map((x) => [x.Id, x.Code || x.Name])))
const spoMap = computed(() => new Map(spoTypes.value.map((x) => [x.Id, x.Name])))
const seasonMap = computed(() => new Map(seasons.value.map((x) => [x.Id, x.Name])))

function emptyForm(): PriceBlockCommand {
  return {
    PricePackageId: packageId,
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
  }
}
async function load() {
  loading.value = true
  error.value = ''
  try {
    ;[pricePackage.value, items.value] = await Promise.all([packagesApi.get(packageId), blocksApi.list(packageId)])
  } catch (reason) {
    error.value = message(reason)
  } finally {
    loading.value = false
  }
}
function create() {
  error.value = ''
  editingId.value = null
  Object.assign(form, emptyForm(), {
    SPOTypeId: spoTypes.value[0]?.Id ?? 0,
    SeasonId: seasons.value[0]?.Id ?? 0,
    ServiceTypeId: serviceTypes.value[0]?.Id ?? 0,
    CurrencyId: currencies.value[0]?.Id ?? 0,
  })
  editorOpen.value = true
}
function edit(item: PriceBlock) {
  error.value = ''
  editingId.value = item.Id
  Object.assign(form, {
    PricePackageId: item.PricePackageId,
    SPOTypeId: item.SPOTypeId,
    SeasonId: item.SeasonId,
    ServiceTypeId: item.ServiceTypeId,
    PartnerId: item.PartnerId,
    CurrencyId: item.CurrencyId,
    Name: item.Name,
    Code: item.Code,
    Description: item.Description,
    Comment: item.Comment ?? '',
    OnlineInfoText: item.OnlineInfoText ?? '',
    SaleStartsAt: toLocalInput(item.SaleStartsAt),
    SaleEndsAt: toLocalInput(item.SaleEndsAt),
    DaysBeforeCheckInFrom: item.DaysBeforeCheckInFrom,
    DaysBeforeCheckInTo: item.DaysBeforeCheckInTo,
    ExcludeFromRecalculation: item.ExcludeFromRecalculation,
  })
  editorOpen.value = true
}
async function save() {
  saving.value = true
  error.value = ''
  const command = {
    ...form,
    SaleStartsAt: toIso(form.SaleStartsAt),
    SaleEndsAt: toIso(form.SaleEndsAt),
    Code: form.Code || null,
    Description: form.Description || null,
    Comment: form.Comment || null,
    OnlineInfoText: form.OnlineInfoText || null,
  }
  try {
    if (editingId.value) await blocksApi.update(editingId.value, command)
    else await blocksApi.create(command)
    editorOpen.value = false
    await load()
  } catch (reason) {
    error.value = message(reason)
  } finally {
    saving.value = false
  }
}
async function changeState(item: PriceBlock, state: number) {
  busyBlockId.value = item.Id
  error.value = ''
  try {
    await blocksApi.changeState(item.Id, state)
    await load()
  } catch (reason) {
    error.value = message(reason)
  } finally {
    busyBlockId.value = null
  }
}
async function copy(item: PriceBlock) {
  busyBlockId.value = item.Id
  error.value = ''
  try {
    await blocksApi.copy(item.Id)
    await load()
  } catch (reason) {
    error.value = message(reason)
  } finally {
    busyBlockId.value = null
  }
}
async function remove(item: PriceBlock) {
  if (!confirm(`Удалить ценовой блок «${item.Name}»?`)) return
  try {
    await blocksApi.remove(item.Id)
    await load()
  } catch (reason) {
    error.value = message(reason)
  }
}
function workflowStates(state: number) {
  return state === 0
    ? [{ value: 1, label: 'На проверку' }]
    : state === 1
      ? [{ value: 2, label: 'Активировать нетто' }]
      : []
}
function stateLabel(state: number) {
  return ['Новый', 'На проверке', 'Нетто активно', 'Активирован', 'Деактивирован'][state] ?? `Статус ${state}`
}
function stateClass(state: number) {
  return state === 3 ? 'success' : state === 4 ? 'neutral' : state === 1 || state === 2 ? 'warning' : 'info'
}
const { supplierLabel } = useBlockSuppliers(items)
const editingBlock = computed(() => items.value.find(block => block.Id === editingId.value))
function message(reason: unknown) {
  if (reason instanceof AppError && reason.fieldErrors.PartnerId?.length) return reason.fieldErrors.PartnerId.join(' ')
  return reason instanceof AppError || reason instanceof Error ? reason.message : 'Неизвестная ошибка.'
}
function toLocalInput(value?: string | null) {
  return value ? value.slice(0, 16) : null
}
function toIso(value?: string | null) {
  return value ? new Date(value).toISOString() : null
}

onMounted(async () => {
  if (!Number.isInteger(packageId) || packageId <= 0) return router.replace('/pricing/packages')
  try {
    ;[spoTypes.value, seasons.value, serviceTypes.value, currencies.value] = await Promise.all([
      pricingLookupsApi.spoTypes(),
      pricingLookupsApi.seasons(),
      catalogApi.serviceTypes(),
      catalogApi.currencies(),
    ])
  } catch (reason) {
    error.value = message(reason)
  }
  await load()
})
</script>

<template>
  <button class="back-link" type="button" @click="router.push('/pricing/packages')">‹ Все ценовые пакеты</button>
  <div class="page-heading compact-heading">
    <div>
      <p class="eyebrow">Ценовой пакет</p>
      <h2>{{ pricePackage?.Name || 'Ценовые блоки' }}</h2>
      <p>Каждый блок объединяет условия продаж и цены одного типа услуги.</p>
    </div>
    <button class="primary-button" type="button" @click="create">Создать блок</button>
  </div>
  <ErrorBanner :message="error" />
  <section class="data-panel">
    <div class="toolbar">
      <div class="toolbar-title">
        <strong>{{ items.length }}</strong
        ><span>ценовых блоков</span>
      </div>
      <select v-model.number="serviceFilter">
        <option :value="0">Все типы услуг</option>
        <option v-for="type in serviceTypes" :key="type.Id" :value="type.Id">{{ type.Name }}</option>
      </select>
      <button class="secondary-button" type="button" @click="load">Обновить</button>
    </div>
    <div v-if="loading" class="loading-state">Загружаем ценовые блоки…</div>
    <div v-else-if="!filteredItems.length" class="empty-state">
      <span>▤</span>
      <h3>Ценовых блоков пока нет</h3>
      <p>Создайте первый блок и задайте поставщика, валюту и период продаж.</p>
      <button class="primary-button" @click="create">Создать блок</button>
    </div>
    <div v-else class="block-grid">
      <article v-for="item in filteredItems" :key="item.Id" class="block-card">
        <div class="block-card-head">
          <div>
            <span class="service-chip">{{
              serviceMap.get(item.ServiceTypeId) || `Услуга #${item.ServiceTypeId}`
            }}</span>
            <h3>{{ item.Name }}</h3>
            <p>{{ item.Code || `Блок #${item.Id}` }}</p>
          </div>
          <span class="status-badge" :class="stateClass(item.State)">{{ stateLabel(item.State) }}</span>
        </div>
        <dl class="block-facts">
          <div>
            <dt>SPO</dt>
            <dd>{{ spoMap.get(item.SPOTypeId) || `#${item.SPOTypeId}` }}</dd>
          </div>
          <div>
            <dt>Сезон</dt>
            <dd>{{ seasonMap.get(item.SeasonId) || `#${item.SeasonId}` }}</dd>
          </div>
          <div>
            <dt>Валюта</dt>
            <dd>{{ currencyMap.get(item.CurrencyId) || `#${item.CurrencyId}` }}</dd>
          </div>
          <div>
            <dt>Поставщик</dt>
            <dd>{{ supplierLabel(item.PartnerId) }}</dd>
          </div>
        </dl>
        <p v-if="item.Description" class="block-description">{{ item.Description }}</p>
        <div class="block-card-actions">
          <button
            v-if="item.ServiceTypeId === 3"
            class="primary-button compact"
            type="button"
            @click="router.push(`/pricing/packages/${packageId}/blocks/${item.Id}/hotel-prices`)"
          >
            Цены отеля
          </button>
          <button
            v-if="item.ServiceTypeId === 1"
            class="primary-button compact"
            type="button"
            @click="router.push(`/pricing/packages/${packageId}/blocks/${item.Id}/flight-prices`)"
          >
            Цены перелёта
          </button>
          <button class="secondary-button small" type="button" @click="edit(item)">Редактировать</button>
          <button
            class="secondary-button small"
            type="button"
            :disabled="busyBlockId === item.Id"
            @click="copy(item)"
          >
            Копировать
          </button>
          <button
            v-if="item.State !== 3"
            class="primary-button compact"
            type="button"
            :disabled="busyBlockId === item.Id"
            @click="changeState(item, 3)"
          >
            Активировать
          </button>
          <button
            v-else
            class="secondary-button small danger-outline"
            type="button"
            :disabled="busyBlockId === item.Id"
            @click="changeState(item, 4)"
          >
            Деактивировать
          </button>
          <button
            v-for="action in workflowStates(item.State)"
            :key="action.value"
            class="text-button"
            type="button"
            :disabled="busyBlockId === item.Id"
            @click="changeState(item, action.value)"
          >
            {{ action.label }}
          </button>
          <button class="text-button danger-text" type="button" @click="remove(item)">Удалить</button>
        </div>
      </article>
    </div>
  </section>

  <AppModal
    v-if="editorOpen"
    wide
    :title="editingId ? 'Редактировать ценовой блок' : 'Новый ценовой блок'"
    subtitle="Общие условия для цен одного поставщика и типа услуги."
    @close="editorOpen = false"
  >
    <form @submit.prevent="save">
      <ErrorBanner :message="error" />
      <div class="form-section">
        <h3>Основные данные</h3>
        <div class="form-grid">
          <label class="field wide"
            ><span>Название *</span
            ><input
              v-model.trim="form.Name"
              required
              maxlength="254"
              placeholder="Например, Antalya Hotels · Summer 2027"
          /></label>
          <label class="field"
            ><span>Тип услуги *</span
            ><select v-model.number="form.ServiceTypeId" required>
              <option disabled :value="0">Выберите тип</option>
              <option v-for="type in serviceTypes" :key="type.Id" :value="type.Id">{{ type.Name }}</option>
            </select></label
          >
          <label class="field"
            ><span>Тип SPO *</span
            ><select v-model.number="form.SPOTypeId" required>
              <option disabled :value="0">Выберите SPO</option>
              <option v-for="spo in spoTypes" :key="spo.Id" :value="spo.Id">{{ spo.Name }}</option>
            </select></label
          >
          <label class="field"
            ><span>Сезон *</span
            ><select v-model.number="form.SeasonId" required>
              <option disabled :value="0">Выберите сезон</option>
              <option v-for="season in seasons" :key="season.Id" :value="season.Id">{{ season.Name }}</option>
            </select></label
          >
          <label class="field"
            ><span>Валюта *</span
            ><select v-model.number="form.CurrencyId" required>
              <option disabled :value="0">Выберите валюту</option>
              <option v-for="currency in currencies" :key="currency.Id" :value="currency.Id">
                {{ currency.Code || currency.Name }} · {{ currency.Name }}
              </option>
            </select></label
          >
          <BlockSupplier
            v-model="form.PartnerId"
            :locked="!!editingId && !editingBlock?.CanChangePartner"
            :label="form.PartnerId === editingBlock?.PartnerId ? supplierLabel(form.PartnerId) : ''"
          />
          <label class="field"><span>Код</span><input v-model.trim="form.Code" maxlength="254" /></label>
          <label class="field wide"
            ><span>Описание</span><textarea v-model.trim="form.Description" maxlength="254" rows="2"></textarea>
          </label>
        </div>
      </div>
      <div class="form-section">
        <h3>Период и ограничения продаж</h3>
        <div class="form-grid">
          <label class="field"
            ><span>Продажи с</span><input v-model="form.SaleStartsAt" type="datetime-local"
          /></label>
          <label class="field"
            ><span>Продажи до</span><input v-model="form.SaleEndsAt" type="datetime-local"
          /></label>
          <label class="field"
            ><span>Дней до заезда: от</span
            ><input v-model.number="form.DaysBeforeCheckInFrom" type="number" min="0"
          /></label>
          <label class="field"
            ><span>Дней до заезда: до</span><input v-model.number="form.DaysBeforeCheckInTo" type="number" min="0"
          /></label>
          <label class="field wide"
            ><span>Внутренний комментарий</span
            ><textarea v-model.trim="form.Comment" maxlength="1024" rows="2"></textarea>
          </label>
          <label class="field wide"
            ><span>Информация для онлайна</span
            ><textarea v-model.trim="form.OnlineInfoText" maxlength="1024" rows="2"></textarea>
          </label>
          <label class="check-field wide"
            ><input v-model="form.ExcludeFromRecalculation" type="checkbox" /><span
              ><strong>Исключить из перерасчёта</strong
              ><small>Цены блока не будут участвовать в массовом перерасчёте.</small></span
            ></label
          >
        </div>
      </div>
      <div class="modal-actions">
        <button class="secondary-button" type="button" @click="editorOpen = false">Отмена</button
        ><button class="primary-button" :disabled="saving || !form.PartnerId" type="submit">
          {{ saving ? 'Сохраняем…' : 'Сохранить блок' }}
        </button>
      </div>
    </form>
  </AppModal>
</template>
