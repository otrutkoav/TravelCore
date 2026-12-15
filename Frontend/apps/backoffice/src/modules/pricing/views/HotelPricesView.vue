<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppModal from '../components/AppModal.vue'
import ErrorBanner from '../components/ErrorBanner.vue'
import { AppError } from '@/api/http'
import { catalogApi } from '../api/catalog'
import { blocksApi, hotelPricesApi, packagesApi } from '../api/pricing'
import type {
  CityLookup,
  HotelLookup,
  HotelMealPriceRule,
  HotelMealPriceRuleCommand,
  HotelPriceComponent,
  HotelPriceComponentCommand,
  HotelPriceRule,
  HotelPriceRuleCommand,
  LookupItem,
  PriceBlock,
  PricePackage,
} from '../api/contracts'

const route = useRoute()
const router = useRouter()
const packageId = Number(route.params.packageId)
const blockId = Number(route.params.blockId)
const pricePackage = ref<PricePackage | null>(null)
const block = ref<PriceBlock | null>(null)
const countries = ref<LookupItem[]>([])
const knownHotels = ref<HotelLookup[]>([])
const ruleCities = ref<CityLookup[]>([])
const ruleHotels = ref<HotelLookup[]>([])
const ruleCountryId = ref(0)
const ruleCityId = ref(0)
const mealCities = ref<CityLookup[]>([])
const mealHotels = ref<HotelLookup[]>([])
const mealCountryId = ref(0)
const mealCityId = ref(0)
const hotelLoading = ref(false)
const roomTypes = ref<LookupItem[]>([])
const roomCategories = ref<LookupItem[]>([])
const accommodationTypes = ref<LookupItem[]>([])
const mealTypes = ref<LookupItem[]>([])
const currencies = ref<LookupItem[]>([])
const rules = ref<HotelPriceRule[]>([])
const meals = ref<HotelMealPriceRule[]>([])
const components = ref<Record<number, HotelPriceComponent[]>>({})
const loading = ref(true)
const saving = ref(false)
const error = ref('')
const editorError = ref('')
const tab = ref<'stay' | 'meal'>('stay')
const ruleOpen = ref(false)
const mealOpen = ref(false)
const componentOpen = ref(false)
const editingRuleId = ref<number | null>(null)
const editingMealId = ref<number | null>(null)
const editingComponentId = ref<number | null>(null)
const componentRuleId = ref(0)

const today = new Date().toISOString().slice(0, 10)
const ruleForm = reactive<HotelPriceRuleCommand>(emptyRule())
const componentForm = reactive<HotelPriceComponentCommand>(emptyComponent())
const mealForm = reactive<HotelMealPriceRuleCommand>(emptyMeal())
const maps = computed(() => ({
  hotel: new Map(knownHotels.value.map((x) => [x.Id, x.Name])),
  room: new Map(roomTypes.value.map((x) => [x.Id, x.Name])),
  category: new Map(roomCategories.value.map((x) => [x.Id, x.Name])),
  accommodation: new Map(accommodationTypes.value.map((x) => [x.Id, x.Name])),
  meal: new Map(mealTypes.value.map((x) => [x.Id, x.Name])),
  currency: new Map(currencies.value.map((x) => [x.Id, x.Code || x.Name])),
}))
const dayOptions = [
  { value: 1, label: 'Пн' },
  { value: 2, label: 'Вт' },
  { value: 4, label: 'Ср' },
  { value: 8, label: 'Чт' },
  { value: 16, label: 'Пт' },
  { value: 32, label: 'Сб' },
  { value: 64, label: 'Вс' },
]
const models = [
  { value: 1, label: 'Готовая цена размещения' },
  { value: 2, label: 'Цена за человека' },
  { value: 3, label: 'База + компоненты' },
]
const applicationObjects = [
  { value: 1, label: 'За номер' },
  { value: 2, label: 'За человека' },
]
const applicationPeriods = [
  { value: 1, label: 'За проживание' },
  { value: 2, label: 'За ночь' },
  { value: 3, label: 'За день' },
]
const operations = [
  { value: 1, label: 'Установить сумму' },
  { value: 2, label: 'Добавить сумму' },
  { value: 3, label: 'Вычесть сумму' },
  { value: 4, label: 'Добавить процент' },
  { value: 5, label: 'Вычесть процент' },
]

function emptyRule(): HotelPriceRuleCommand {
  return {
    PriceBlockId: blockId,
    HotelId: 0,
    RoomTypeId: 0,
    RoomCategoryId: 0,
    AccommodationTypeId: null,
    MealTypeId: null,
    Model: 1,
    Priority: 0,
    StayDateFrom: today,
    StayDateTo: today,
    CheckInDateFrom: null,
    CheckInDateTo: null,
    DaysOfWeekMask: 127,
    MinNights: null,
    MaxNights: null,
    AgeCalculationDate: 1,
    ApplicationObject: 1,
    ApplicationPeriod: 2,
    NettoAmount: null,
    BruttoAmount: null,
    CurrencyId: null,
  }
}
function emptyComponent(): HotelPriceComponentCommand {
  return {
    Type: 1,
    GuestType: 1,
    PlacementType: 1,
    AgeFrom: null,
    AgeTo: null,
    Operation: 1,
    ApplicationObject: 2,
    ApplicationPeriod: 2,
    NettoAmount: null,
    BruttoAmount: null,
    Percent: null,
    PercentageBase: null,
  }
}
function emptyMeal(): HotelMealPriceRuleCommand {
  return {
    PriceBlockId: blockId,
    HotelId: 0,
    RoomTypeId: null,
    RoomCategoryId: null,
    AccommodationTypeId: null,
    FromMealTypeId: null,
    ToMealTypeId: 0,
    StayDateFrom: today,
    StayDateTo: today,
    CheckInDateFrom: null,
    CheckInDateTo: null,
    DaysOfWeekMask: 127,
    GuestType: null,
    PlacementType: 0,
    AgeFrom: null,
    AgeTo: null,
    ApplicationObject: 2,
    ApplicationPeriod: 2,
    Operation: 1,
    NettoAmount: null,
    BruttoAmount: null,
    Percent: null,
    PercentageBase: null,
    CurrencyId: null,
    Priority: 0,
  }
}
function nullable(value: number | null | undefined) {
  return value && value > 0 ? value : null
}
function message(reason: unknown) {
  return reason instanceof AppError || reason instanceof Error ? reason.message : 'Неизвестная ошибка.'
}
function isPercent(operation: number) {
  return operation === 4 || operation === 5
}
function label(items: { value: number; label: string }[], value: number) {
  return items.find((x) => x.value === value)?.label ?? String(value)
}
function money(net?: number | null, gross?: number | null, currencyId?: number | null) {
  const values = [net != null ? `нетто ${net}` : '', gross != null ? `брутто ${gross}` : '']
    .filter(Boolean)
    .join(' · ')
  return `${values || 'формула'} ${maps.value.currency.get(currencyId || block.value?.CurrencyId || 0) || ''}`.trim()
}
function toggleDay(target: { DaysOfWeekMask: number }, value: number, checked: boolean) {
  target.DaysOfWeekMask = checked ? target.DaysOfWeekMask | value : target.DaysOfWeekMask & ~value
}
function onRuleModelChanged() {
  editorError.value = ''
  if (ruleForm.Model === 1) ruleForm.AccommodationTypeId = accommodationTypes.value[0]?.Id ?? null
  ruleForm.ApplicationObject = ruleForm.Model === 2 ? 2 : 1
  if (ruleForm.Model === 2) {
    ruleForm.NettoAmount = null
    ruleForm.BruttoAmount = null
  }
}
function rememberHotels(items: HotelLookup[]) {
  const values = new Map(knownHotels.value.map((x) => [x.Id, x]))
  items.forEach((x) => values.set(x.Id, x))
  knownHotels.value = [...values.values()]
}
async function ensureKnownHotels(ids: number[]) {
  const missing = [...new Set(ids)].filter((id) => !knownHotels.value.some((x) => x.Id === id))
  if (!missing.length) return
  const loaded = await Promise.all(missing.map((id) => catalogApi.hotel(id)))
  rememberHotels(loaded)
}
async function changeRuleCountry() {
  ruleCityId.value = 0
  ruleForm.HotelId = 0
  ruleHotels.value = []
  ruleCities.value = ruleCountryId.value ? await catalogApi.cities(ruleCountryId.value) : []
}
async function changeMealCountry() {
  mealCityId.value = 0
  mealForm.HotelId = 0
  mealHotels.value = []
  mealCities.value = mealCountryId.value ? await catalogApi.cities(mealCountryId.value) : []
}
async function changeRuleCity() {
  ruleForm.HotelId = 0
  ruleHotels.value = []
  if (!ruleCityId.value) return
  hotelLoading.value = true
  try {
    ruleHotels.value = await catalogApi.hotels(ruleCountryId.value, ruleCityId.value)
    rememberHotels(ruleHotels.value)
  } finally {
    hotelLoading.value = false
  }
}
async function changeMealCity() {
  mealForm.HotelId = 0
  mealHotels.value = []
  if (!mealCityId.value) return
  hotelLoading.value = true
  try {
    mealHotels.value = await catalogApi.hotels(mealCountryId.value, mealCityId.value)
    rememberHotels(mealHotels.value)
  } finally {
    hotelLoading.value = false
  }
}
async function selectRuleHotel(hotelId: number) {
  const hotel = knownHotels.value.find((x) => x.Id === hotelId) ?? (await catalogApi.hotel(hotelId))
  rememberHotels([hotel])
  ruleCountryId.value = hotel.CountryId
  ruleCities.value = await catalogApi.cities(hotel.CountryId)
  ruleCityId.value = hotel.CityId
  ruleHotels.value = await catalogApi.hotels(hotel.CountryId, hotel.CityId)
  rememberHotels(ruleHotels.value)
}
async function selectMealHotel(hotelId: number) {
  const hotel = knownHotels.value.find((x) => x.Id === hotelId) ?? (await catalogApi.hotel(hotelId))
  rememberHotels([hotel])
  mealCountryId.value = hotel.CountryId
  mealCities.value = await catalogApi.cities(hotel.CountryId)
  mealCityId.value = hotel.CityId
  mealHotels.value = await catalogApi.hotels(hotel.CountryId, hotel.CityId)
  rememberHotels(mealHotels.value)
}

async function load() {
  loading.value = true
  error.value = ''
  try {
    ;[pricePackage.value, block.value, rules.value, meals.value] = await Promise.all([
      packagesApi.get(packageId),
      blocksApi.get(blockId),
      hotelPricesApi.rules(blockId),
      hotelPricesApi.mealRules(blockId),
    ])
    await ensureKnownHotels([...rules.value.map((x) => x.HotelId), ...meals.value.map((x) => x.HotelId)])
    const pairs = await Promise.all(
      rules.value
        .filter((x) => x.Model !== 1)
        .map(async (rule) => [rule.Id, await hotelPricesApi.components(rule.Id)] as const),
    )
    components.value = Object.fromEntries(pairs)
  } catch (reason) {
    error.value = message(reason)
  } finally {
    loading.value = false
  }
}
async function createRule() {
  editingRuleId.value = null
  editorError.value = ''
  const fixedAccommodationId = accommodationTypes.value[0]?.Id ?? null
  Object.assign(ruleForm, emptyRule(), {
    RoomTypeId: roomTypes.value[0]?.Id ?? 0,
    RoomCategoryId: roomCategories.value[0]?.Id ?? 0,
    Model: fixedAccommodationId ? 1 : 2,
    AccommodationTypeId: fixedAccommodationId,
    ApplicationObject: fixedAccommodationId ? 1 : 2,
  })
  ruleCountryId.value = pricePackage.value?.CountryId ?? 0
  await changeRuleCountry()
  ruleOpen.value = true
}
async function editRule(rule: HotelPriceRule) {
  editingRuleId.value = rule.Id
  editorError.value = ''
  Object.assign(ruleForm, rule)
  await selectRuleHotel(rule.HotelId)
  ruleOpen.value = true
}
async function saveRule() {
  editorError.value = ''
  if (ruleForm.Model === 1 && !nullable(ruleForm.AccommodationTypeId)) {
    editorError.value = 'Для готовой цены выберите конкретное размещение.'
    return
  }
  if ([1, 3].includes(ruleForm.Model) && ruleForm.NettoAmount == null && ruleForm.BruttoAmount == null) {
    editorError.value = 'Для выбранной модели укажите сумму нетто или брутто.'
    return
  }
  saving.value = true
  try {
    const command = {
      ...ruleForm,
      AccommodationTypeId: nullable(ruleForm.AccommodationTypeId),
      MealTypeId: nullable(ruleForm.MealTypeId),
      CurrencyId: nullable(ruleForm.CurrencyId),
      CheckInDateFrom: ruleForm.CheckInDateFrom || null,
      CheckInDateTo: ruleForm.CheckInDateTo || null,
    }
    if (editingRuleId.value) await hotelPricesApi.updateRule(editingRuleId.value, command)
    else await hotelPricesApi.createRule(command)
    ruleOpen.value = false
    await load()
  } catch (reason) {
    editorError.value = message(reason)
  } finally {
    saving.value = false
  }
}
async function removeRule(rule: HotelPriceRule) {
  if (!confirm('Удалить правило проживания вместе с компонентами?')) return
  try {
    await hotelPricesApi.removeRule(rule.Id)
    await load()
  } catch (reason) {
    error.value = message(reason)
  }
}

function createComponent(ruleId: number) {
  componentRuleId.value = ruleId
  editingComponentId.value = null
  editorError.value = ''
  Object.assign(componentForm, emptyComponent())
  componentOpen.value = true
}
function editComponent(item: HotelPriceComponent) {
  componentRuleId.value = item.HotelPriceRuleId
  editingComponentId.value = item.Id
  editorError.value = ''
  Object.assign(componentForm, item)
  componentOpen.value = true
}
async function saveComponent() {
  editorError.value = ''
  if (
    componentForm.ApplicationObject === 2 &&
    (!nullable(componentForm.GuestType) || componentForm.AgeFrom == null || componentForm.AgeTo == null)
  ) {
    editorError.value = 'Для цены за человека укажите тип гостя и возраст от/до.'
    return
  }
  saving.value = true
  try {
    const percent = isPercent(componentForm.Operation)
    const command = {
      ...componentForm,
      GuestType: nullable(componentForm.GuestType),
      NettoAmount: percent ? null : componentForm.NettoAmount,
      BruttoAmount: percent ? null : componentForm.BruttoAmount,
      Percent: percent ? componentForm.Percent : null,
      PercentageBase: percent ? nullable(componentForm.PercentageBase) : null,
    }
    if (editingComponentId.value) await hotelPricesApi.updateComponent(editingComponentId.value, command)
    else await hotelPricesApi.createComponent(componentRuleId.value, command)
    componentOpen.value = false
    await load()
  } catch (reason) {
    editorError.value = message(reason)
  } finally {
    saving.value = false
  }
}
async function removeComponent(item: HotelPriceComponent) {
  if (!confirm('Удалить компонент формулы?')) return
  try {
    await hotelPricesApi.removeComponent(item.Id)
    await load()
  } catch (reason) {
    error.value = message(reason)
  }
}

async function createMeal() {
  editingMealId.value = null
  editorError.value = ''
  Object.assign(mealForm, emptyMeal(), { ToMealTypeId: mealTypes.value[0]?.Id ?? 0 })
  mealCountryId.value = pricePackage.value?.CountryId ?? 0
  await changeMealCountry()
  mealOpen.value = true
}
async function editMeal(item: HotelMealPriceRule) {
  editingMealId.value = item.Id
  editorError.value = ''
  Object.assign(mealForm, item)
  await selectMealHotel(item.HotelId)
  mealOpen.value = true
}
async function saveMeal() {
  editorError.value = ''
  if (
    mealForm.ApplicationObject === 2 &&
    (!nullable(mealForm.GuestType) || mealForm.AgeFrom == null || mealForm.AgeTo == null)
  ) {
    editorError.value = 'Для цены за человека укажите тип гостя и возраст от/до.'
    return
  }
  saving.value = true
  try {
    const percent = isPercent(mealForm.Operation)
    const command = {
      ...mealForm,
      RoomTypeId: nullable(mealForm.RoomTypeId),
      RoomCategoryId: nullable(mealForm.RoomCategoryId),
      AccommodationTypeId: nullable(mealForm.AccommodationTypeId),
      FromMealTypeId: nullable(mealForm.FromMealTypeId),
      GuestType: nullable(mealForm.GuestType),
      CurrencyId: nullable(mealForm.CurrencyId),
      CheckInDateFrom: mealForm.CheckInDateFrom || null,
      CheckInDateTo: mealForm.CheckInDateTo || null,
      NettoAmount: percent ? null : mealForm.NettoAmount,
      BruttoAmount: percent ? null : mealForm.BruttoAmount,
      Percent: percent ? mealForm.Percent : null,
      PercentageBase: percent ? nullable(mealForm.PercentageBase) : null,
    }
    if (editingMealId.value) await hotelPricesApi.updateMealRule(editingMealId.value, command)
    else await hotelPricesApi.createMealRule(command)
    mealOpen.value = false
    await load()
  } catch (reason) {
    editorError.value = message(reason)
  } finally {
    saving.value = false
  }
}
async function removeMeal(item: HotelMealPriceRule) {
  if (!confirm('Удалить правило питания?')) return
  try {
    await hotelPricesApi.removeMealRule(item.Id)
    await load()
  } catch (reason) {
    error.value = message(reason)
  }
}

onMounted(async () => {
  if (![packageId, blockId].every((x) => Number.isInteger(x) && x > 0)) return router.replace('/pricing/packages')
  try {
    ;[
      countries.value,
      roomTypes.value,
      roomCategories.value,
      accommodationTypes.value,
      mealTypes.value,
      currencies.value,
    ] = await Promise.all([
      catalogApi.countries(),
      catalogApi.roomTypes(),
      catalogApi.roomCategories(),
      catalogApi.accommodationTypes(),
      catalogApi.mealTypes(),
      catalogApi.currencies(),
    ])
  } catch (reason) {
    error.value = message(reason)
  }
  await load()
})
</script>

<template>
  <button class="back-link" type="button" @click="router.push(`/pricing/packages/${packageId}/blocks`)">
    ‹ К ценовым блокам
  </button>
  <div class="page-heading compact-heading">
    <div>
      <p class="eyebrow">{{ pricePackage?.Name }} · {{ block?.Name }}</p>
      <h2>Гостиничные цены</h2>
      <p>Правила проживания, формулы по гостям и отдельные стоимости питания.</p>
    </div>
    <button class="primary-button" type="button" @click="tab === 'stay' ? createRule() : createMeal()">
      {{ tab === 'stay' ? 'Добавить цену' : 'Добавить питание' }}
    </button>
  </div>
  <ErrorBanner :message="error" />
  <div class="price-tabs">
    <button :class="{ active: tab === 'stay' }" @click="tab = 'stay'">
      Проживание <span>{{ rules.length }}</span></button
    ><button :class="{ active: tab === 'meal' }" @click="tab = 'meal'">
      Питание <span>{{ meals.length }}</span>
    </button>
  </div>
  <div v-if="loading" class="data-panel loading-state">Загружаем гостиничные цены…</div>
  <section v-else-if="tab === 'stay'" class="price-rule-list">
    <div v-if="!rules.length" class="data-panel empty-state">
      <span>◇</span>
      <h3>Цен проживания пока нет</h3>
      <p>Добавьте готовую цену или формульное правило.</p>
      <button class="primary-button" @click="createRule">Добавить цену</button>
    </div>
    <article v-for="rule in rules" :key="rule.Id" class="price-rule-card">
      <header>
        <div>
          <span class="service-chip">{{ maps.hotel.get(rule.HotelId) || `Отель #${rule.HotelId}` }}</span>
          <h3>{{ maps.room.get(rule.RoomTypeId) }} · {{ maps.category.get(rule.RoomCategoryId) }}</h3>
          <p>
            {{ maps.accommodation.get(rule.AccommodationTypeId || 0) || 'Любое размещение' }} ·
            {{ maps.meal.get(rule.MealTypeId || 0) || 'Без заданного питания' }}
          </p>
        </div>
        <div class="rule-price">
          <strong>{{ money(rule.NettoAmount, rule.BruttoAmount, rule.CurrencyId) }}</strong
          ><span>{{ label(models, rule.Model) }}</span>
        </div>
      </header>
      <div class="rule-meta">
        <span>{{ rule.StayDateFrom }} — {{ rule.StayDateTo }}</span
        ><span>{{ label(applicationObjects, rule.ApplicationObject) }}</span
        ><span>{{ label(applicationPeriods, rule.ApplicationPeriod) }}</span
        ><span>Приоритет {{ rule.Priority }}</span>
      </div>
      <div v-if="rule.Model !== 1" class="components">
        <div class="components-head">
          <strong>Компоненты формулы</strong
          ><button class="secondary-button small" @click="createComponent(rule.Id)">Добавить компонент</button>
        </div>
        <div v-if="!components[rule.Id]?.length" class="component-empty">Формула пока пуста.</div>
        <div v-for="item in components[rule.Id]" :key="item.Id" class="component-row">
          <div>
            <strong>{{
              [
                '',
                'Цена гостя',
                'Доплата гостя',
                'Скидка гостя',
                'Доплата single',
                'Доплата extra bed',
                'Цена infant',
              ][item.Type]
            }}</strong
            ><span
              >{{ label(operations, item.Operation) }} ·
              {{
                isPercent(item.Operation)
                  ? `${item.Percent}%`
                  : money(item.NettoAmount, item.BruttoAmount, rule.CurrencyId)
              }}</span
            >
          </div>
          <div class="row-actions">
            <button @click="editComponent(item)">✎</button
            ><button class="danger-icon" @click="removeComponent(item)">×</button>
          </div>
        </div>
      </div>
      <footer>
        <button class="secondary-button small" @click="editRule(rule)">Редактировать</button
        ><button class="text-button danger-text" @click="removeRule(rule)">Удалить</button>
      </footer>
    </article>
  </section>
  <section v-else class="price-rule-list">
    <div v-if="!meals.length" class="data-panel empty-state">
      <span>◇</span>
      <h3>Доплат за питание пока нет</h3>
      <p>Добавьте отдельную стоимость или апгрейд питания.</p>
      <button class="primary-button" @click="createMeal">Добавить питание</button>
    </div>
    <article v-for="item in meals" :key="item.Id" class="price-rule-card">
      <header>
        <div>
          <span class="service-chip">{{ maps.hotel.get(item.HotelId) || `Отель #${item.HotelId}` }}</span>
          <h3>
            {{ item.FromMealTypeId ? `${maps.meal.get(item.FromMealTypeId)} → ` : ''
            }}{{ maps.meal.get(item.ToMealTypeId) }}
          </h3>
          <p>
            {{ maps.room.get(item.RoomTypeId || 0) || 'Любой номер' }} ·
            {{ maps.accommodation.get(item.AccommodationTypeId || 0) || 'Любое размещение' }}
          </p>
        </div>
        <div class="rule-price">
          <strong>{{
            isPercent(item.Operation)
              ? `${item.Percent}%`
              : money(item.NettoAmount, item.BruttoAmount, item.CurrencyId)
          }}</strong
          ><span>{{ label(operations, item.Operation) }}</span>
        </div>
      </header>
      <div class="rule-meta">
        <span>{{ item.StayDateFrom }} — {{ item.StayDateTo }}</span
        ><span>{{ label(applicationObjects, item.ApplicationObject) }}</span
        ><span>{{ label(applicationPeriods, item.ApplicationPeriod) }}</span
        ><span>Приоритет {{ item.Priority }}</span>
      </div>
      <footer>
        <button class="secondary-button small" @click="editMeal(item)">Редактировать</button
        ><button class="text-button danger-text" @click="removeMeal(item)">Удалить</button>
      </footer>
    </article>
  </section>

  <AppModal
    v-if="ruleOpen"
    wide
    :title="editingRuleId ? 'Редактировать цену проживания' : 'Новая цена проживания'"
    @close="ruleOpen = false"
    ><form @submit.prevent="saveRule">
      <div class="form-grid">
        <label class="field"
          ><span>Страна *</span
          ><select v-model.number="ruleCountryId" required @change="changeRuleCountry">
            <option disabled :value="0">Выберите страну</option>
            <option v-for="x in countries" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Город *</span
          ><select v-model.number="ruleCityId" required :disabled="!ruleCountryId" @change="changeRuleCity">
            <option disabled :value="0">Выберите город</option>
            <option v-for="x in ruleCities" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field wide"
          ><span>Отель *</span
          ><select v-model.number="ruleForm.HotelId" required :disabled="!ruleCityId || hotelLoading">
            <option disabled :value="0">
              {{ hotelLoading ? 'Загружаем отели…' : ruleCityId ? 'Выберите отель' : 'Сначала выберите город' }}
            </option>
            <option v-for="x in ruleHotels" :key="x.Id" :value="x.Id">{{ x.Name }} ({{ x.Code }})</option></select
          ><small v-if="ruleCityId && !hotelLoading && !ruleHotels.length"
            >В выбранном городе отелей нет.</small
          ></label
        >
        <label class="field"
          ><span>Тип номера *</span
          ><select v-model.number="ruleForm.RoomTypeId" required>
            <option v-for="x in roomTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        ><label class="field"
          ><span>Категория номера *</span
          ><select v-model.number="ruleForm.RoomCategoryId" required>
            <option v-for="x in roomCategories" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Размещение</span
          ><select v-model.number="ruleForm.AccommodationTypeId" :required="ruleForm.Model === 1">
            <option :value="null" :disabled="ruleForm.Model === 1">Любое</option>
            <option v-for="x in accommodationTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        ><label class="field"
          ><span>Включённое питание</span
          ><select v-model.number="ruleForm.MealTypeId">
            <option :value="null">Не задано</option>
            <option v-for="x in mealTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Объект применения *</span
          ><select v-model.number="ruleForm.ApplicationObject">
            <option
              v-for="x in applicationObjects"
              :key="x.value"
              :value="x.value"
              :disabled="ruleForm.Model === 2 ? x.value !== 2 : x.value !== 1"
            >
              {{ x.label }}
            </option>
          </select></label
        ><label class="field"
          ><span>Период применения *</span
          ><select v-model.number="ruleForm.ApplicationPeriod">
            <option v-for="x in applicationPeriods" :key="x.value" :value="x.value">{{ x.label }}</option>
          </select></label
        >
        <label class="field"
          ><span>Модель цены *</span
          ><select v-model.number="ruleForm.Model" @change="onRuleModelChanged">
            <option
              v-for="x in models"
              :key="x.value"
              :value="x.value"
              :disabled="x.value === 1 && accommodationTypes.length === 0"
            >
              {{ x.label }}
            </option>
          </select></label
        >
        <label class="field"
          ><span>Проживание с *</span><input v-model="ruleForm.StayDateFrom" type="date" required /></label
        ><label class="field"
          ><span>Проживание до *</span><input v-model="ruleForm.StayDateTo" type="date" required
        /></label>
        <label class="field"><span>Заезд с</span><input v-model="ruleForm.CheckInDateFrom" type="date" /></label
        ><label class="field"><span>Заезд до</span><input v-model="ruleForm.CheckInDateTo" type="date" /></label>
        <div class="field wide">
          <span>Дни недели *</span>
          <div class="day-picker">
            <label v-for="day in dayOptions" :key="day.value"
              ><input
                type="checkbox"
                :checked="Boolean(ruleForm.DaysOfWeekMask & day.value)"
                @change="toggleDay(ruleForm, day.value, ($event.target as HTMLInputElement).checked)"
              />{{ day.label }}</label
            >
          </div>
        </div>
        <label class="field"
          ><span>Минимум ночей</span><input v-model.number="ruleForm.MinNights" type="number" min="1" /></label
        ><label class="field"
          ><span>Максимум ночей</span><input v-model.number="ruleForm.MaxNights" type="number" min="1"
        /></label>
        <label class="field"
          ><span>Возраст считать на</span
          ><select v-model.number="ruleForm.AgeCalculationDate">
            <option :value="1">дату заезда</option>
            <option :value="2">дату выезда</option>
          </select></label
        ><label class="field"
          ><span>Приоритет</span><input v-model.number="ruleForm.Priority" type="number" min="0"
        /></label>
        <template v-if="ruleForm.Model !== 2"
          ><label class="field"
            ><span>Нетто</span
            ><input v-model.number="ruleForm.NettoAmount" type="number" min="0" step="0.01" /></label
          ><label class="field"
            ><span>Брутто</span
            ><input v-model.number="ruleForm.BruttoAmount" type="number" min="0" step="0.01" /></label
        ></template>
        <p v-else class="field wide">
          Цены взрослых и детей с возрастами добавляются отдельными компонентами после сохранения правила.
        </p>
        <label class="field wide"
          ><span>Валюта</span
          ><select v-model.number="ruleForm.CurrencyId">
            <option :value="null">Наследовать валюту блока</option>
            <option v-for="x in currencies" :key="x.Id" :value="x.Id">
              {{ x.Code || x.Name }} · {{ x.Name }}
            </option>
          </select></label
        >
      </div>
      <ErrorBanner v-if="editorError" :message="editorError" compact />
      <div class="modal-actions">
        <button class="secondary-button" type="button" @click="ruleOpen = false">Отмена</button
        ><button class="primary-button" :disabled="saving">Сохранить цену</button>
      </div>
    </form></AppModal
  >

  <AppModal
    v-if="componentOpen"
    :title="editingComponentId ? 'Редактировать компонент' : 'Новый компонент формулы'"
    @close="componentOpen = false"
    ><form @submit.prevent="saveComponent">
      <div class="form-grid one-column">
        <label class="field"
          ><span>Тип компонента *</span
          ><select v-model.number="componentForm.Type">
            <option
              v-for="(name, index) in [
                'Цена гостя',
                'Доплата гостя',
                'Скидка гостя',
                'Доплата single',
                'Доплата extra bed',
                'Цена infant',
              ]"
              :key="index"
              :value="index + 1"
            >
              {{ name }}
            </option>
          </select></label
        >
        <label class="field"
          ><span>Гость<span v-if="componentForm.ApplicationObject === 2"> *</span></span
          ><select v-model.number="componentForm.GuestType" :required="componentForm.ApplicationObject === 2">
            <option :value="null" :disabled="componentForm.ApplicationObject === 2">Любой</option>
            <option :value="1">Взрослый</option>
            <option :value="2">Ребёнок</option>
            <option :value="3">Младенец</option>
          </select></label
        ><label class="field"
          ><span>Место</span
          ><select v-model.number="componentForm.PlacementType">
            <option :value="0">Любое</option>
            <option :value="1">Основное</option>
            <option :value="2">Дополнительное</option>
            <option :value="3">Без места</option>
          </select></label
        >
        <div class="form-grid">
          <label class="field"
            ><span>Возраст от<span v-if="componentForm.ApplicationObject === 2"> *</span></span
            ><input
              v-model.number="componentForm.AgeFrom"
              type="number"
              min="0"
              :required="componentForm.ApplicationObject === 2" /></label
          ><label class="field"
            ><span>Возраст до<span v-if="componentForm.ApplicationObject === 2"> *</span></span
            ><input
              v-model.number="componentForm.AgeTo"
              type="number"
              min="0"
              :required="componentForm.ApplicationObject === 2"
          /></label>
        </div>
        <label class="field"
          ><span>Операция *</span
          ><select v-model.number="componentForm.Operation">
            <option v-for="x in operations" :key="x.value" :value="x.value">{{ x.label }}</option>
          </select></label
        ><label class="field"
          ><span>Объект применения *</span
          ><select v-model.number="componentForm.ApplicationObject">
            <option v-for="x in applicationObjects" :key="x.value" :value="x.value">{{ x.label }}</option>
          </select></label
        ><label class="field"
          ><span>Период применения *</span
          ><select v-model.number="componentForm.ApplicationPeriod">
            <option v-for="x in applicationPeriods" :key="x.value" :value="x.value">{{ x.label }}</option>
          </select></label
        >
        <template v-if="isPercent(componentForm.Operation)"
          ><label class="field"
            ><span>Процент *</span
            ><input v-model.number="componentForm.Percent" type="number" min="0.01" step="0.01" required /></label
          ><label class="field"
            ><span>База процента *</span
            ><select v-model.number="componentForm.PercentageBase" required>
              <option :value="1">Цена взрослого на основном месте</option>
              <option :value="2">Базовая цена гостя</option>
              <option :value="3">Базовая цена номера</option>
              <option :value="4">Итого до компонента</option>
            </select></label
          ></template
        >
        <div v-else class="form-grid">
          <label class="field"
            ><span>Нетто</span
            ><input v-model.number="componentForm.NettoAmount" type="number" min="0" step="0.01" /></label
          ><label class="field"
            ><span>Брутто</span
            ><input v-model.number="componentForm.BruttoAmount" type="number" min="0" step="0.01"
          /></label>
        </div>
      </div>
      <ErrorBanner v-if="editorError" :message="editorError" compact />
      <div class="modal-actions">
        <button class="secondary-button" type="button" @click="componentOpen = false">Отмена</button
        ><button class="primary-button" :disabled="saving">Сохранить</button>
      </div>
    </form></AppModal
  >

  <AppModal
    v-if="mealOpen"
    wide
    :title="editingMealId ? 'Редактировать цену питания' : 'Новая цена питания'"
    @close="mealOpen = false"
    ><form @submit.prevent="saveMeal">
      <div class="form-grid">
        <label class="field"
          ><span>Страна *</span
          ><select v-model.number="mealCountryId" required @change="changeMealCountry">
            <option disabled :value="0">Выберите страну</option>
            <option v-for="x in countries" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        ><label class="field"
          ><span>Город *</span
          ><select v-model.number="mealCityId" required :disabled="!mealCountryId" @change="changeMealCity">
            <option disabled :value="0">Выберите город</option>
            <option v-for="x in mealCities" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field wide"
          ><span>Отель *</span
          ><select v-model.number="mealForm.HotelId" required :disabled="!mealCityId || hotelLoading">
            <option disabled :value="0">
              {{ hotelLoading ? 'Загружаем отели…' : mealCityId ? 'Выберите отель' : 'Сначала выберите город' }}
            </option>
            <option v-for="x in mealHotels" :key="x.Id" :value="x.Id">{{ x.Name }} ({{ x.Code }})</option></select
          ><small v-if="mealCityId && !hotelLoading && !mealHotels.length"
            >В выбранном городе отелей нет.</small
          ></label
        ><label class="field"
          ><span>Исходное питание</span
          ><select v-model.number="mealForm.FromMealTypeId">
            <option :value="null">Отдельная стоимость</option>
            <option v-for="x in mealTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        ><label class="field"
          ><span>Новое питание *</span
          ><select v-model.number="mealForm.ToMealTypeId" required>
            <option v-for="x in mealTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Тип номера</span
          ><select v-model.number="mealForm.RoomTypeId">
            <option :value="null">Любой</option>
            <option v-for="x in roomTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        ><label class="field"
          ><span>Категория</span
          ><select v-model.number="mealForm.RoomCategoryId">
            <option :value="null">Любая</option>
            <option v-for="x in roomCategories" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        ><label class="field"
          ><span>Размещение</span
          ><select v-model.number="mealForm.AccommodationTypeId">
            <option :value="null">Любое</option>
            <option v-for="x in accommodationTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        ><label class="field"
          ><span>Гость<span v-if="mealForm.ApplicationObject === 2"> *</span></span
          ><select v-model.number="mealForm.GuestType" :required="mealForm.ApplicationObject === 2">
            <option :value="null" :disabled="mealForm.ApplicationObject === 2">Любой</option>
            <option :value="1">Взрослый</option>
            <option :value="2">Ребёнок</option>
            <option :value="3">Младенец</option>
          </select></label
        >
        <label class="field"
          ><span>Тип места</span
          ><select v-model.number="mealForm.PlacementType">
            <option :value="0">Любое</option>
            <option :value="1">Основное</option>
            <option :value="2">Дополнительное</option>
            <option :value="3">Без места</option>
          </select></label
        >
        <div class="form-grid">
          <label class="field"
            ><span>Возраст от<span v-if="mealForm.ApplicationObject === 2"> *</span></span
            ><input
              v-model.number="mealForm.AgeFrom"
              type="number"
              min="0"
              :required="mealForm.ApplicationObject === 2" /></label
          ><label class="field"
            ><span>Возраст до<span v-if="mealForm.ApplicationObject === 2"> *</span></span
            ><input
              v-model.number="mealForm.AgeTo"
              type="number"
              min="0"
              :required="mealForm.ApplicationObject === 2"
          /></label>
        </div>
        <label class="field"
          ><span>Проживание с *</span><input v-model="mealForm.StayDateFrom" type="date" required /></label
        ><label class="field"
          ><span>Проживание до *</span><input v-model="mealForm.StayDateTo" type="date" required /></label
        ><label class="field"><span>Заезд с</span><input v-model="mealForm.CheckInDateFrom" type="date" /></label
        ><label class="field"><span>Заезд до</span><input v-model="mealForm.CheckInDateTo" type="date" /></label>
        <div class="field wide">
          <span>Дни недели *</span>
          <div class="day-picker">
            <label v-for="day in dayOptions" :key="day.value"
              ><input
                type="checkbox"
                :checked="Boolean(mealForm.DaysOfWeekMask & day.value)"
                @change="toggleDay(mealForm, day.value, ($event.target as HTMLInputElement).checked)"
              />{{ day.label }}</label
            >
          </div>
        </div>
        <label class="field"
          ><span>Операция *</span
          ><select v-model.number="mealForm.Operation">
            <option v-for="x in operations" :key="x.value" :value="x.value">{{ x.label }}</option>
          </select></label
        ><label class="field"
          ><span>Объект применения *</span
          ><select v-model.number="mealForm.ApplicationObject">
            <option v-for="x in applicationObjects" :key="x.value" :value="x.value">{{ x.label }}</option>
          </select></label
        ><label class="field"
          ><span>Период применения *</span
          ><select v-model.number="mealForm.ApplicationPeriod">
            <option v-for="x in applicationPeriods" :key="x.value" :value="x.value">{{ x.label }}</option>
          </select></label
        >
        <template v-if="isPercent(mealForm.Operation)"
          ><label class="field"
            ><span>Процент *</span
            ><input v-model.number="mealForm.Percent" type="number" min="0.01" step="0.01" required /></label
          ><label class="field"
            ><span>База процента *</span
            ><select v-model.number="mealForm.PercentageBase" required>
              <option :value="1">Цена взрослого</option>
              <option :value="2">Цена гостя</option>
              <option :value="3">Цена номера</option>
              <option :value="4">Итого до правила</option>
            </select></label
          ></template
        ><template v-else
          ><label class="field"
            ><span>Нетто</span
            ><input v-model.number="mealForm.NettoAmount" type="number" min="0" step="0.01" /></label
          ><label class="field"
            ><span>Брутто</span
            ><input v-model.number="mealForm.BruttoAmount" type="number" min="0" step="0.01" /></label></template
        ><label class="field"
          ><span>Приоритет</span><input v-model.number="mealForm.Priority" type="number" min="0" /></label
        ><label class="field"
          ><span>Валюта</span
          ><select v-model.number="mealForm.CurrencyId">
            <option :value="null">Валюта блока</option>
            <option v-for="x in currencies" :key="x.Id" :value="x.Id">{{ x.Code || x.Name }}</option>
          </select></label
        >
      </div>
      <ErrorBanner v-if="editorError" :message="editorError" compact />
      <div class="modal-actions">
        <button class="secondary-button" type="button" @click="mealOpen = false">Отмена</button
        ><button class="primary-button" :disabled="saving">Сохранить питание</button>
      </div>
    </form></AppModal
  >
</template>
