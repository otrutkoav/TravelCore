<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import ErrorBanner from '../components/ErrorBanner.vue'
import { AppError } from '@/api/http'
import { catalogApi } from '../api/catalog'
import { blocksApi, hotelPricesApi, packagesApi } from '../api/pricing'
import type {
  CityLookup,
  HotelLookup,
  HotelPriceRule,
  LookupItem,
  PriceBlock,
  PricePackage,
} from '../api/contracts'
import '../styles/service-prices.css'

const router = useRouter()
const packages = ref<PricePackage[]>([])
const blocks = ref<PriceBlock[]>([])
const serviceTypes = ref<LookupItem[]>([])
const countries = ref<LookupItem[]>([])
const cities = ref<CityLookup[]>([])
const hotels = ref<HotelLookup[]>([])
const knownHotels = ref<HotelLookup[]>([])
const roomTypes = ref<LookupItem[]>([])
const roomCategories = ref<LookupItem[]>([])
const accommodationTypes = ref<LookupItem[]>([])
const mealTypes = ref<LookupItem[]>([])
const rules = ref<HotelPriceRule[]>([])
const packageId = ref(0)
const serviceTypeId = ref(0)
const blockId = ref(0)
const countryId = ref(0)
const cityId = ref(0)
const hotelId = ref(0)
const roomTypeId = ref(0)
const roomCategoryId = ref(0)
const accommodationTypeId = ref(0)
const mealTypeId = ref(0)
const loading = ref(true)
const searching = ref(false)
const error = ref('')
const searched = ref(false)

const serviceMap = computed(() => new Map(serviceTypes.value.map((x) => [x.Id, x.Name])))
const blockMap = computed(() => new Map(blocks.value.map((x) => [x.Id, x.Name])))
const roomMap = computed(() => new Map(roomTypes.value.map((x) => [x.Id, x.Name])))
const categoryMap = computed(() => new Map(roomCategories.value.map((x) => [x.Id, x.Name])))
const accommodationMap = computed(() => new Map(accommodationTypes.value.map((x) => [x.Id, x.Name])))
const mealMap = computed(() => new Map(mealTypes.value.map((x) => [x.Id, x.Name])))
const hotelMap = computed(() => new Map([...knownHotels.value, ...hotels.value].map((x) => [x.Id, x.Name])))
const currentPackage = computed(() => packages.value.find((x) => x.Id === packageId.value))
const availableBlocks = computed(() => blocks.value.filter((x) => x.State !== 4))
const packageServices = computed(() => {
  const ids = [...new Set(availableBlocks.value.map((x) => x.ServiceTypeId))]
  return ids.map((id) => serviceTypes.value.find((x) => x.Id === id) ?? { Id: id, Name: `Услуга #${id}` })
})
const serviceBlocks = computed(() => availableBlocks.value.filter((x) => x.ServiceTypeId === serviceTypeId.value))
const isHotel = computed(() => serviceTypeId.value === 3)
const filteredRules = computed(() =>
  rules.value.filter(
    (x) =>
      (!roomTypeId.value || x.RoomTypeId === roomTypeId.value) &&
      (!roomCategoryId.value || x.RoomCategoryId === roomCategoryId.value) &&
      (!accommodationTypeId.value || x.AccommodationTypeId === accommodationTypeId.value) &&
      (!mealTypeId.value || x.MealTypeId === mealTypeId.value),
  ),
)

function message(reason: unknown) {
  return reason instanceof AppError ? reason.message : 'Не удалось выполнить операцию.'
}
function money(rule: HotelPriceRule) {
  const parts: string[] = []
  if (rule.NettoAmount != null) parts.push(`Нетто ${rule.NettoAmount}`)
  if (rule.BruttoAmount != null) parts.push(`Брутто ${rule.BruttoAmount}`)
  return parts.join(' · ') || 'Формульная цена'
}
function serviceIcon(id: number) {
  return id === 3 ? '▣' : id === 1 ? '✈' : id === 14 ? '▤' : id === 15 ? '▥' : '◇'
}

async function selectPackage() {
  error.value = ''
  rules.value = []
  searched.value = false
  serviceTypeId.value = 0
  blockId.value = 0
  cityId.value = 0
  hotelId.value = 0
  cities.value = []
  hotels.value = []
  if (!packageId.value) {
    blocks.value = []
    return
  }
  try {
    blocks.value = await blocksApi.list(packageId.value)
    countryId.value = currentPackage.value?.CountryId ?? 0
    if (countryId.value) await selectCountry()
    const first = packageServices.value[0]
    if (first) await selectService(first.Id)
  } catch (reason) {
    error.value = message(reason)
  }
}
async function refreshBlocks() {
  if (!packageId.value) return
  error.value = ''
  try {
    blocks.value = await blocksApi.list(packageId.value)
    if (serviceTypeId.value && !packageServices.value.some((x) => x.Id === serviceTypeId.value)) {
      serviceTypeId.value = packageServices.value[0]?.Id ?? 0
    }
    if (blockId.value && !serviceBlocks.value.some((x) => x.Id === blockId.value)) blockId.value = 0
    rules.value = []
    searched.value = false
  } catch (reason) {
    error.value = message(reason)
  }
}
function refreshOnFocus() {
  if (packageId.value) void refreshBlocks()
}
async function selectService(id: number) {
  serviceTypeId.value = id
  blockId.value = 0
  rules.value = []
  searched.value = false
}
async function selectCountry() {
  cityId.value = 0
  hotelId.value = 0
  hotels.value = []
  rules.value = []
  searched.value = false
  cities.value = countryId.value ? await catalogApi.cities(countryId.value) : []
}
async function selectCity() {
  hotelId.value = 0
  rules.value = []
  searched.value = false
  hotels.value = countryId.value && cityId.value ? await catalogApi.hotels(countryId.value, cityId.value) : []
}
async function search() {
  error.value = ''
  rules.value = []
  searched.value = true
  if (!isHotel.value) return
  searching.value = true
  try {
    const targets = blockId.value ? [blockId.value] : serviceBlocks.value.map((x) => x.Id)
    let loaded = (
      await Promise.all(targets.map((id) => hotelPricesApi.rules(id, hotelId.value || undefined)))
    ).flat()
    const knownIds = new Set([...knownHotels.value, ...hotels.value].map((x) => x.Id))
    const missingIds = [...new Set(loaded.map((x) => x.HotelId))].filter((id) => !knownIds.has(id))
    if (missingIds.length)
      knownHotels.value.push(...(await Promise.all(missingIds.map((id) => catalogApi.hotel(id)))))
    const hotelGeography = new Map([...knownHotels.value, ...hotels.value].map((x) => [x.Id, x]))
    if (!hotelId.value && countryId.value) {
      loaded = loaded.filter((x) => hotelGeography.get(x.HotelId)?.CountryId === countryId.value)
    }
    if (!hotelId.value && cityId.value) {
      loaded = loaded.filter((x) => hotelGeography.get(x.HotelId)?.CityId === cityId.value)
    }
    rules.value = loaded
  } catch (reason) {
    error.value = message(reason)
  } finally {
    searching.value = false
  }
}
function openEditor(rule?: HotelPriceRule) {
  const targetBlock = rule?.PriceBlockId || blockId.value
  if (targetBlock) router.push(`/pricing/packages/${packageId.value}/blocks/${targetBlock}/hotel-prices`)
}
function openFlightEditor() {
  if (blockId.value) router.push(`/pricing/packages/${packageId.value}/blocks/${blockId.value}/flight-prices`)
}

onMounted(async () => {
  try {
    ;[
      packages.value,
      serviceTypes.value,
      countries.value,
      roomTypes.value,
      roomCategories.value,
      accommodationTypes.value,
      mealTypes.value,
    ] = await Promise.all([
      packagesApi.list({ isDisabled: false }),
      catalogApi.serviceTypes(),
      catalogApi.countries(),
      catalogApi.roomTypes(),
      catalogApi.roomCategories(),
      catalogApi.accommodationTypes(),
      catalogApi.mealTypes(),
    ])
    window.addEventListener('focus', refreshOnFocus)
  } catch (reason) {
    error.value = message(reason)
  } finally {
    loading.value = false
  }
})
onUnmounted(() => window.removeEventListener('focus', refreshOnFocus))
</script>

<template>
  <div class="page-heading">
    <div>
      <p class="eyebrow">Рабочее место</p>
      <h2>Цены услуг</h2>
      <p>Выберите ценовой пакет, затем услугу. Набор фильтров зависит от выбранной услуги.</p>
    </div>
  </div>
  <ErrorBanner v-if="error" :message="error" />
  <section class="price-workspace data-panel">
    <div class="price-context">
      <label class="field"
        ><span>Ценовой пакет</span
        ><select v-model.number="packageId" :disabled="loading" @change="selectPackage">
          <option :value="0">Выберите пакет</option>
          <option v-for="item in packages" :key="item.Id" :value="item.Id">{{ item.Name }}</option>
        </select></label
      >
      <div class="block-filter-field">
        <label class="field"
          ><span>Ценовой блок</span
          ><select v-model.number="blockId" :disabled="!serviceTypeId">
            <option :value="0">Все блоки услуги</option>
            <option v-for="item in serviceBlocks" :key="item.Id" :value="item.Id">{{ item.Name }}</option>
          </select></label
        ><button
          class="refresh-blocks-button"
          type="button"
          :disabled="!packageId"
          title="Обновить список блоков"
          aria-label="Обновить список ценовых блоков"
          @click="refreshBlocks"
        >
          ↻
        </button>
      </div>
    </div>

    <div v-if="packageId" class="service-selector">
      <p>Услуги в пакете</p>
      <button
        v-for="service in packageServices"
        :key="service.Id"
        type="button"
        :class="{ active: serviceTypeId === service.Id }"
        @click="selectService(service.Id)"
      >
        <span>{{ serviceIcon(service.Id) }}</span><strong>{{ service.Name }}</strong
        ><small>{{ availableBlocks.filter((x) => x.ServiceTypeId === service.Id).length }} блоков</small>
      </button>
      <div v-if="!packageServices.length" class="inline-empty">В этом пакете пока нет ценовых блоков.</div>
    </div>

    <div v-if="isHotel" class="service-filter-panel">
      <div class="filter-panel-title">
        <div>
          <span class="service-chip">Отель / круиз</span>
          <h3>Фильтры проживания</h3>
        </div>
        <button class="primary-button" :disabled="!blockId" @click="openEditor()">Добавить цену</button>
      </div>
      <div class="form-grid price-filter-grid">
        <label class="field"
          ><span>Страна</span
          ><select v-model.number="countryId" @change="selectCountry">
            <option :value="0">Все страны</option>
            <option v-for="x in countries" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Город</span
          ><select v-model.number="cityId" :disabled="!countryId" @change="selectCity">
            <option :value="0">Выберите город</option>
            <option v-for="x in cities" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field wide"
          ><span>Отель</span
          ><select v-model.number="hotelId" :disabled="!cityId">
            <option :value="0">Выберите отель</option>
            <option v-for="x in hotels" :key="x.Id" :value="x.Id">{{ x.Name }} ({{ x.Code }})</option>
          </select></label
        >
        <label class="field"
          ><span>Тип номера</span
          ><select v-model.number="roomTypeId">
            <option :value="0">Все типы</option>
            <option v-for="x in roomTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Категория</span
          ><select v-model.number="roomCategoryId">
            <option :value="0">Все категории</option>
            <option v-for="x in roomCategories" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Размещение</span
          ><select v-model.number="accommodationTypeId">
            <option :value="0">Все размещения</option>
            <option v-for="x in accommodationTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
        <label class="field"
          ><span>Питание</span
          ><select v-model.number="mealTypeId">
            <option :value="0">Все типы питания</option>
            <option v-for="x in mealTypes" :key="x.Id" :value="x.Id">{{ x.Name }}</option>
          </select></label
        >
      </div>
      <div class="filter-actions">
        <span>Без отеля поиск покажет цены по выбранному городу или всему пакету.</span
        ><button class="secondary-button" :disabled="searching" @click="search">
          {{ searching ? 'Ищем…' : 'Показать цены' }}
        </button>
      </div>
    </div>

    <div v-else-if="serviceTypeId === 1" class="service-filter-panel pending-service">
      <span class="pending-icon">✈</span>
      <div>
        <span class="service-chip">Авиаперелёт</span>
        <h3>Цены сегментов перелёта</h3>
        <p>
          Выберите конкретный ценовой блок и откройте редактор цен по маршрутам, классам и возрастам пассажиров.
        </p>
        <button class="primary-button" :disabled="!blockId" @click="openFlightEditor">
          Открыть цены перелётов
        </button>
      </div>
    </div>

    <div v-else-if="serviceTypeId" class="service-filter-panel pending-service">
      <span class="pending-icon">{{ serviceIcon(serviceTypeId) }}</span>
      <div>
        <span class="service-chip">{{ serviceMap.get(serviceTypeId) }}</span>
        <h3>Специализированные фильтры услуги</h3>
        <p>
          Для этой услуги редактор цен будет подключён отдельным модулем. Структура пакета и блоков уже доступна.
        </p>
      </div>
    </div>

    <div v-if="isHotel && searched" class="price-results">
      <div class="results-heading">
        <div>
          <span>Найдено</span><strong>{{ filteredRules.length }} цен</strong>
        </div>
      </div>
      <div v-if="filteredRules.length" class="price-result-grid">
        <article v-for="rule in filteredRules" :key="rule.Id" class="result-price-card">
          <div>
            <span class="service-chip">{{ blockMap.get(rule.PriceBlockId) }}</span>
            <h4>{{ hotelMap.get(rule.HotelId) || `Отель #${rule.HotelId}` }}</h4>
            <p>
              {{ roomMap.get(rule.RoomTypeId) }} · {{ categoryMap.get(rule.RoomCategoryId) }} ·
              {{ accommodationMap.get(rule.AccommodationTypeId || 0) || 'Любое размещение' }} ·
              {{ mealMap.get(rule.MealTypeId || 0) || 'Без питания' }}
            </p>
          </div>
          <div class="result-price">
            <strong>{{ money(rule) }}</strong
            ><span>{{ rule.StayDateFrom }} — {{ rule.StayDateTo }}</span>
          </div>
          <button class="secondary-button small" @click="openEditor(rule)">Открыть в редакторе</button>
        </article>
      </div>
      <div v-else class="empty-state compact-empty">
        <span>◇</span>
        <h3>Цены не найдены</h3>
        <p>Измените фильтры или добавьте первую цену в выбранный блок.</p>
      </div>
    </div>
  </section>
</template>
