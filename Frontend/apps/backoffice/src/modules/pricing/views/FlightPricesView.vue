<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppModal from '../components/AppModal.vue'
import ErrorBanner from '../components/ErrorBanner.vue'
import { AppError } from '@/api/http'
import { catalogApi } from '../api/catalog'
import { blocksApi, flightPricesApi, packagesApi } from '../api/pricing'
import type {
  AirClassLookup,
  CharterLookup,
  CityLookup,
  FlightPrice,
  FlightPriceCommand,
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
const prices = ref<FlightPrice[]>([])
const countries = ref<LookupItem[]>([])
const departureCities = ref<CityLookup[]>([])
const arrivalCities = ref<CityLookup[]>([])
const knownCities = ref<CityLookup[]>([])
const charters = ref<CharterLookup[]>([])
const knownCharters = ref<CharterLookup[]>([])
const airClasses = ref<AirClassLookup[]>([])
const currencies = ref<LookupItem[]>([])
const departureCountryId = ref(0)
const arrivalCountryId = ref(0)
const departureCityId = ref(0)
const arrivalCityId = ref(0)
const filterDepartureCountryId = ref(0)
const filterArrivalCountryId = ref(0)
const filterDepartureCityId = ref(0)
const filterArrivalCityId = ref(0)
const charterId = ref(0)
const airClassId = ref(0)
const loading = ref(true)
const charterLoading = ref(false)
const saving = ref(false)
const error = ref('')
const editorError = ref('')
const editorOpen = ref(false)
const editingId = ref<number | null>(null)
const today = new Date().toISOString().slice(0, 10)
const form = reactive<FlightPriceCommand>(emptyForm())

const dayOptions = [
  { value: 1, label: 'Пн' },
  { value: 2, label: 'Вт' },
  { value: 4, label: 'Ср' },
  { value: 8, label: 'Чт' },
  { value: 16, label: 'Пт' },
  { value: 32, label: 'Сб' },
  { value: 64, label: 'Вс' },
]
const charterMap = computed(() => new Map([...knownCharters.value, ...charters.value].map((x) => [x.Id, x])))
const cityMap = computed(
  () =>
    new Map([...knownCities.value, ...departureCities.value, ...arrivalCities.value].map((x) => [x.Id, x.Name])),
)
const departureFilterCities = computed(() => [
  ...new Map(
    knownCharters.value
      .filter(
        (x) =>
          !filterDepartureCountryId.value ||
          knownCities.value.find((c) => c.Id === x.DepartureCityId)?.CountryId === filterDepartureCountryId.value,
      )
      .map((x) => [
        x.DepartureCityId,
        { Id: x.DepartureCityId, Name: cityMap.value.get(x.DepartureCityId) || `Город #${x.DepartureCityId}` },
      ]),
  ).values(),
])
const arrivalFilterCities = computed(() => [
  ...new Map(
    knownCharters.value
      .filter(
        (x) =>
          !filterArrivalCountryId.value ||
          knownCities.value.find((c) => c.Id === x.ArrivalCityId)?.CountryId === filterArrivalCountryId.value,
      )
      .map((x) => [
        x.ArrivalCityId,
        { Id: x.ArrivalCityId, Name: cityMap.value.get(x.ArrivalCityId) || `Город #${x.ArrivalCityId}` },
      ]),
  ).values(),
])
const airClassMap = computed(() => new Map(airClasses.value.map((x) => [x.Id, x])))
const currencyMap = computed(() => new Map(currencies.value.map((x) => [x.Id, x.Code || x.Name])))
const filterCharters = computed(() =>
  knownCharters.value.filter(
    (x) =>
      (!filterDepartureCountryId.value ||
        knownCities.value.find((c) => c.Id === x.DepartureCityId)?.CountryId === filterDepartureCountryId.value) &&
      (!filterArrivalCountryId.value ||
        knownCities.value.find((c) => c.Id === x.ArrivalCityId)?.CountryId === filterArrivalCountryId.value) &&
      (!filterDepartureCityId.value || x.DepartureCityId === filterDepartureCityId.value) &&
      (!filterArrivalCityId.value || x.ArrivalCityId === filterArrivalCityId.value),
  ),
)
const filteredPrices = computed(() =>
  prices.value.filter(
    (x) =>
      (!charterId.value || x.CharterId === charterId.value) &&
      (!airClassId.value || x.AirClassId === airClassId.value) &&
      (!filterDepartureCountryId.value ||
        knownCities.value.find((c) => c.Id === charterMap.value.get(x.CharterId)?.DepartureCityId)?.CountryId ===
          filterDepartureCountryId.value) &&
      (!filterArrivalCountryId.value ||
        knownCities.value.find((c) => c.Id === charterMap.value.get(x.CharterId)?.ArrivalCityId)?.CountryId ===
          filterArrivalCountryId.value) &&
      (!filterDepartureCityId.value ||
        charterMap.value.get(x.CharterId)?.DepartureCityId === filterDepartureCityId.value) &&
      (!filterArrivalCityId.value ||
        charterMap.value.get(x.CharterId)?.ArrivalCityId === filterArrivalCityId.value),
  ),
)

function emptyForm(): FlightPriceCommand {
  return {
    PriceBlockId: blockId,
    CharterId: 0,
    AirClassId: 0,
    TravelDateFrom: today,
    TravelDateTo: today,
    DaysOfWeekMask: 127,
    SaleDateFrom: null,
    SaleDateTo: null,
    AgeFrom: null,
    AgeTo: null,
    NettoAmount: null,
    BruttoAmount: null,
    CurrencyId: null,
    Priority: 0,
  }
}
function message(reason: unknown) {
  return reason instanceof AppError || reason instanceof Error ? reason.message : 'Не удалось выполнить операцию.'
}
function routeLabel(item?: CharterLookup) {
  if (!item) return 'Неизвестный сегмент'
  const from = cityMap.value.get(item.DepartureCityId) || `Город #${item.DepartureCityId}`
  const to = cityMap.value.get(item.ArrivalCityId) || `Город #${item.ArrivalCityId}`
  return `${from} (${item.DepartureAirportCode}) → ${to} (${item.ArrivalAirportCode})`
}
function flightLabel(item: CharterLookup) {
  return `${item.AirlineCode} ${item.FlightNumber} · ${routeLabel(item)}`
}
function money(item: FlightPrice) {
  const currency = currencyMap.value.get(item.CurrencyId || block.value?.CurrencyId || 0) || ''
  return (
    [
      item.NettoAmount != null ? `Нетто ${item.NettoAmount}` : '',
      item.BruttoAmount != null ? `Брутто ${item.BruttoAmount}` : '',
    ]
      .filter(Boolean)
      .join(' · ') + (currency ? ` ${currency}` : '')
  )
}
function ageLabel(item: FlightPrice) {
  if (item.AgeFrom == null && item.AgeTo == null) return 'Любой возраст'
  if (item.AgeFrom == null) return `до ${item.AgeTo} лет`
  if (item.AgeTo == null) return `от ${item.AgeFrom} лет`
  return `${item.AgeFrom}–${item.AgeTo} лет`
}
function toggleDay(value: number, checked: boolean) {
  form.DaysOfWeekMask = checked ? form.DaysOfWeekMask | value : form.DaysOfWeekMask & ~value
}
function copyForm(source: FlightPriceCommand) {
  Object.assign(form, source)
}
function optionalNumber(value: unknown) {
  return value === '' || value == null ? null : Number(value)
}
function changeDepartureFilterCountry() {
  filterDepartureCityId.value = 0
  charterId.value = 0
}
function changeArrivalFilterCountry() {
  filterArrivalCityId.value = 0
  charterId.value = 0
}

async function selectDepartureCountry() {
  departureCityId.value = 0
  form.CharterId = 0
  charters.value = []
  departureCities.value = departureCountryId.value ? await catalogApi.cities(departureCountryId.value) : []
}
async function selectArrivalCountry() {
  arrivalCityId.value = 0
  form.CharterId = 0
  charters.value = []
  arrivalCities.value = arrivalCountryId.value ? await catalogApi.cities(arrivalCountryId.value) : []
}
async function loadCharters() {
  form.CharterId = 0
  if (!departureCityId.value || !arrivalCityId.value) {
    charters.value = []
    return
  }
  charterLoading.value = true
  try {
    charters.value = await catalogApi.charters(departureCityId.value, arrivalCityId.value)
  } catch (reason) {
    editorError.value = message(reason)
  } finally {
    charterLoading.value = false
  }
}
async function ensureCharter(item: FlightPrice) {
  let charter = charterMap.value.get(item.CharterId)
  if (!charter) {
    charter = await catalogApi.charter(item.CharterId)
    knownCharters.value.push(charter)
  }
  const departure = await findCity(charter.DepartureCityId)
  const arrival = await findCity(charter.ArrivalCityId)
  departureCountryId.value = departure.CountryId
  arrivalCountryId.value = arrival.CountryId
  departureCities.value = await catalogApi.cities(departure.CountryId)
  arrivalCities.value =
    departure.CountryId === arrival.CountryId ? departureCities.value : await catalogApi.cities(arrival.CountryId)
  departureCityId.value = charter.DepartureCityId
  arrivalCityId.value = charter.ArrivalCityId
  charters.value = await catalogApi.charters(charter.DepartureCityId, charter.ArrivalCityId)
}
async function findCity(id: number) {
  const existing = [...departureCities.value, ...arrivalCities.value].find((x) => x.Id === id)
  if (existing) return existing
  for (const country of countries.value) {
    const items = await catalogApi.cities(country.Id)
    const city = items.find((x) => x.Id === id)
    if (city) {
      knownCities.value.push(city)
      return city
    }
  }
  throw new Error(`Город #${id} не найден в справочнике.`)
}
async function load() {
  prices.value = await flightPricesApi.list(blockId)
  const missing = [...new Set(prices.value.map((x) => x.CharterId))].filter((id) => !charterMap.value.has(id))
  if (missing.length) knownCharters.value.push(...(await Promise.all(missing.map((id) => catalogApi.charter(id)))))
  const cityIds = [...new Set(knownCharters.value.flatMap((x) => [x.DepartureCityId, x.ArrivalCityId]))]
  for (const id of cityIds) {
    if (!cityMap.value.has(id)) await findCity(id)
  }
}
function createPrice() {
  editingId.value = null
  editorError.value = ''
  copyForm(emptyForm())
  editorOpen.value = true
  departureCountryId.value = 0
  arrivalCountryId.value = 0
  departureCityId.value = 0
  arrivalCityId.value = 0
  departureCities.value = []
  arrivalCities.value = []
  charters.value = []
}
async function editPrice(item: FlightPrice) {
  editingId.value = item.Id
  editorError.value = ''
  copyForm(item)
  editorOpen.value = true
  try {
    await ensureCharter(item)
    form.CharterId = item.CharterId
  } catch (reason) {
    editorError.value = message(reason)
  }
}
async function save() {
  editorError.value = ''
  if (!form.DaysOfWeekMask) {
    editorError.value = 'Выберите хотя бы один день недели.'
    return
  }
  if (form.NettoAmount == null && form.BruttoAmount == null) {
    editorError.value = 'Укажите нетто или брутто.'
    return
  }
  saving.value = true
  try {
    const command = {
      ...form,
      CurrencyId: form.CurrencyId || null,
      AgeFrom: optionalNumber(form.AgeFrom),
      AgeTo: optionalNumber(form.AgeTo),
      NettoAmount: optionalNumber(form.NettoAmount),
      BruttoAmount: optionalNumber(form.BruttoAmount),
      SaleDateFrom: form.SaleDateFrom || null,
      SaleDateTo: form.SaleDateTo || null,
    }
    if (editingId.value) await flightPricesApi.update(editingId.value, command)
    else await flightPricesApi.create(command)
    editorOpen.value = false
    await load()
  } catch (reason) {
    editorError.value = message(reason)
  } finally {
    saving.value = false
  }
}
async function remove(item: FlightPrice) {
  if (!confirm(`Удалить цену рейса ${charterMap.value.get(item.CharterId)?.FlightNumber || item.CharterId}?`))
    return
  try {
    await flightPricesApi.remove(item.Id)
    await load()
  } catch (reason) {
    error.value = message(reason)
  }
}

onMounted(async () => {
  try {
    ;[pricePackage.value, block.value, countries.value, airClasses.value, currencies.value] = await Promise.all([
      packagesApi.get(packageId),
      blocksApi.get(blockId),
      catalogApi.countries(),
      catalogApi.airClasses(),
      catalogApi.currencies(),
    ])
    await load()
  } catch (reason) {
    error.value = message(reason)
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <button class="back-link" type="button" @click="router.push(`/pricing/packages/${packageId}/blocks`)">
    ‹ К ценовым блокам
  </button>
  <div class="page-heading compact-heading">
    <div>
      <p class="eyebrow">{{ pricePackage?.Name }} · {{ block?.Name }}</p>
      <h2>Цены авиаперелётов</h2>
      <p>Цена одного пассажира на отдельный сегмент перелёта.</p>
    </div>
    <button class="primary-button" @click="createPrice">Добавить цену</button>
  </div>
  <ErrorBanner v-if="error" :message="error" />
  <section class="data-panel flight-filter-panel">
    <div class="form-grid">
      <label class="field"
        ><span>Страна вылета</span
        ><select v-model.number="filterDepartureCountryId" @change="changeDepartureFilterCountry">
          <option :value="0">Все страны</option>
          <option v-for="x in countries" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
        </select></label
      >
      <label class="field"
        ><span>Город вылета</span
        ><select
          v-model.number="filterDepartureCityId"
          :disabled="!filterDepartureCountryId"
          @change="charterId = 0"
        >
          <option :value="0">Все города</option>
          <option v-for="x in departureFilterCities" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
        </select></label
      >
      <label class="field"
        ><span>Страна прилёта</span
        ><select v-model.number="filterArrivalCountryId" @change="changeArrivalFilterCountry">
          <option :value="0">Все страны</option>
          <option v-for="x in countries" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
        </select></label
      >
      <label class="field"
        ><span>Город прилёта</span
        ><select v-model.number="filterArrivalCityId" :disabled="!filterArrivalCountryId" @change="charterId = 0">
          <option :value="0">Все города</option>
          <option v-for="x in arrivalFilterCities" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
        </select></label
      >
      <label class="field"
        ><span>Сегмент</span
        ><select v-model.number="charterId">
          <option :value="0">Все сегменты</option>
          <option v-for="x in filterCharters" :key="x.Id" :value="x.Id">{{ flightLabel(x) }}</option>
        </select></label
      >
      <label class="field"
        ><span>Класс</span
        ><select v-model.number="airClassId">
          <option :value="0">Все классы</option>
          <option v-for="x in airClasses" :key="x.Id" :value="x.Id">{{ x.Code }} · {{ x.Name }}</option>
        </select></label
      >
    </div>
  </section>
  <div v-if="loading" class="data-panel loading-state">Загружаем цены перелётов…</div>
  <section v-else class="price-rule-list">
    <div v-if="!filteredPrices.length" class="data-panel empty-state">
      <span>✈</span>
      <h3>Цен перелётов пока нет</h3>
      <p>Добавьте цену пассажира на один сегмент маршрута.</p>
      <button class="primary-button" @click="createPrice">Добавить цену</button>
    </div>
    <article v-for="item in filteredPrices" :key="item.Id" class="price-rule-card flight-card">
      <header>
        <div>
          <span class="service-chip"
            >{{ charterMap.get(item.CharterId)?.AirlineCode }}
            {{ charterMap.get(item.CharterId)?.FlightNumber }}</span
          >
          <h3>{{ routeLabel(charterMap.get(item.CharterId)) }}</h3>
          <p>{{ airClassMap.get(item.AirClassId)?.Name || `Класс #${item.AirClassId}` }} · {{ ageLabel(item) }}</p>
        </div>
        <div class="rule-price">
          <strong>{{ money(item) }}</strong
          ><span>за пассажира</span>
        </div>
      </header>
      <div class="rule-meta">
        <span>Вылеты: {{ item.TravelDateFrom }} — {{ item.TravelDateTo }}</span
        ><span v-if="item.SaleDateFrom || item.SaleDateTo"
          >Продажи: {{ item.SaleDateFrom || 'без ограничения' }} — {{ item.SaleDateTo || 'без ограничения' }}</span
        ><span>Приоритет {{ item.Priority }}</span>
      </div>
      <footer>
        <button class="secondary-button small" @click="editPrice(item)">Редактировать</button
        ><button class="text-button danger-text" @click="remove(item)">Удалить</button>
      </footer>
    </article>
  </section>

  <AppModal
    v-if="editorOpen"
    wide
    :title="editingId ? 'Редактировать цену перелёта' : 'Новая цена перелёта'"
    @close="editorOpen = false"
  >
    <form @submit.prevent="save">
      <div class="form-grid">
        <label class="field"
          ><span>Страна вылета *</span
          ><select v-model.number="departureCountryId" required @change="selectDepartureCountry">
            <option disabled :value="0">Выберите страну</option>
            <option v-for="x in countries" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Город вылета *</span
          ><select
            v-model.number="departureCityId"
            required
            :disabled="!departureCountryId"
            @change="loadCharters"
          >
            <option disabled :value="0">Выберите город</option>
            <option v-for="x in departureCities" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Страна прилёта *</span
          ><select v-model.number="arrivalCountryId" required @change="selectArrivalCountry">
            <option disabled :value="0">Выберите страну</option>
            <option v-for="x in countries" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Город прилёта *</span
          ><select v-model.number="arrivalCityId" required :disabled="!arrivalCountryId" @change="loadCharters">
            <option disabled :value="0">Выберите город</option>
            <option v-for="x in arrivalCities" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field wide"
          ><span>Сегмент перелёта *</span
          ><select
            v-model.number="form.CharterId"
            required
            :disabled="!departureCityId || !arrivalCityId || charterLoading"
          >
            <option disabled :value="0">{{ charterLoading ? 'Загружаем сегменты…' : 'Выберите рейс' }}</option>
            <option v-for="x in charters" :key="x.Id" :value="x.Id">{{ flightLabel(x) }}</option></select
          ><small v-if="departureCityId && arrivalCityId && !charterLoading && !charters.length"
            >Для выбранного направления сегментов нет.</small
          ></label
        >
        <label class="field"
          ><span>Класс обслуживания *</span
          ><select v-model.number="form.AirClassId" required>
            <option disabled :value="0">Выберите класс</option>
            <option v-for="x in airClasses" :key="x.Id" :value="x.Id">{{ x.Code }} · {{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Валюта</span
          ><select v-model.number="form.CurrencyId">
            <option :value="null">Валюта блока</option>
            <option v-for="x in currencies" :key="x.Id" :value="x.Id">
              {{ x.Code || x.Name }} · {{ x.Name }}
            </option>
          </select></label
        >
        <label class="field"
          ><span>Дата вылета с *</span><input v-model="form.TravelDateFrom" type="date" required /></label
        ><label class="field"
          ><span>Дата вылета до *</span><input v-model="form.TravelDateTo" type="date" required
        /></label>
        <label class="field"><span>Продажи с</span><input v-model="form.SaleDateFrom" type="date" /></label
        ><label class="field"><span>Продажи до</span><input v-model="form.SaleDateTo" type="date" /></label>
        <div class="field wide">
          <span>Дни вылета *</span>
          <div class="day-picker">
            <label v-for="day in dayOptions" :key="day.value"
              ><input
                type="checkbox"
                :checked="Boolean(form.DaysOfWeekMask & day.value)"
                @change="toggleDay(day.value, ($event.target as HTMLInputElement).checked)"
              />{{ day.label }}</label
            >
          </div>
        </div>
        <label class="field"
          ><span>Возраст от</span><input v-model.number="form.AgeFrom" type="number" min="0" /></label
        ><label class="field"
          ><span>Возраст до</span><input v-model.number="form.AgeTo" type="number" min="0"
        /></label>
        <label class="field"
          ><span>Нетто *</span><input v-model.number="form.NettoAmount" type="number" min="0" step="0.01" /></label
        ><label class="field"
          ><span>Брутто *</span><input v-model.number="form.BruttoAmount" type="number" min="0" step="0.01"
        /></label>
        <label class="field wide"
          ><span>Приоритет</span><input v-model.number="form.Priority" type="number" min="0" /><small
            >При пересечении цен побеждает правило с большим приоритетом.</small
          ></label
        >
      </div>
      <ErrorBanner v-if="editorError" :message="editorError" compact />
      <div class="modal-actions">
        <button class="secondary-button" type="button" @click="editorOpen = false">Отмена</button
        ><button class="primary-button" :disabled="saving">{{ saving ? 'Сохраняем…' : 'Сохранить цену' }}</button>
      </div>
    </form>
  </AppModal>
</template>

<style scoped>
.flight-filter-panel {
  margin-bottom: 16px;
  padding: 18px;
}
.flight-filter-panel .form-grid {
  grid-template-columns: repeat(4, minmax(0, 1fr));
}
.flight-card h3 {
  margin-top: 8px;
}
@media (max-width: 1100px) {
  .flight-filter-panel .form-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}
@media (max-width: 700px) {
  .flight-filter-panel .form-grid {
    grid-template-columns: 1fr;
  }
}
</style>
