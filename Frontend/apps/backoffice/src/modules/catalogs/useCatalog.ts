import { computed, onScopeDispose, reactive, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { AppError } from '@/api/http'
import { useServiceCatalogs } from '@/stores/serviceCatalogs'
import { catalogApi, type CatalogRecord } from './catalogApi'
import { catalogSchemas, type FieldKind } from './catalogSchemas'

export function useCatalog() {
    const route = useRoute()
    const resource = computed(() => String(route.params.resource))
    const catalogs = useServiceCatalogs()
    const serviceClass = computed(() => resource.value === 'service-items'
        ? catalogs.classes.find(item => item.Id === Number(route.params.serviceTypeId))
        : undefined)
    const isVisa = computed(() => serviceClass.value?.Id === 5)
    const calendar = computed(() => resource.value === 'visa-deadlines')
    const visaId = computed(() => Number(route.params.visaId))
    const visaName = ref('')
    const countryIds = ref<number[]>([])
    const schema = computed(() => {
        const base = catalogSchemas[resource.value]
        if (!base || !isVisa.value) return base
        return {
            ...base,
            filters: base.filters.filter(field => field.name !== 'CityId'),
            columns: ['Id', 'Name', 'Code', 'CountryName', 'NameEn', 'IsDisabled'],
        }
    })
    const items = ref<CatalogRecord[]>([])
    const page = ref(1)
    const total = ref(0)
    const loading = ref(false)
    const error = ref('')
    const filters = reactive<Record<string, string | number | null>>({})
    const sortBy = ref('id')
    const sortDirection = ref(0)
    const editorOpen = ref(false)
    const editingId = ref<number>()
    const roleCodes = ref<string[]>([])
    const startHotelIds = ref<number[]>([])
    const transportIds = ref<number[]>([])
    const isExcursion = computed(() => resource.value === 'excursions')
    const editingRecord = ref<CatalogRecord>()
    const editingRevision = ref<number>()
    const form = reactive<Record<string, string | number | boolean | null>>({})
    const saving = ref(false)
    const conflict = ref(false)
    const fieldErrors = ref<Record<string, string[]>>({})
    let listVersion = 0
    let editVersion = 0

    function query() {
        const params: CatalogRecord = {
            page: page.value,
            pageSize: 20,
            sortBy: sortBy.value,
            sortDirection: sortDirection.value,
        }
        for (const [key, value] of Object.entries(filters)) {
            if (value !== '' && value != null)
                params['filter.' + key.charAt(0).toLowerCase() + key.slice(1)] = value
        }
        if (serviceClass.value) params['filter.serviceTypeId'] = serviceClass.value.Id
        if (calendar.value) params['filter.serviceItemId'] = visaId.value
        return params
    }

    async function load() {
        const version = ++listVersion
        if (resource.value === 'service-items' && !serviceClass.value) {
            loading.value = catalogs.loading
            error.value = catalogs.loading ? '' : catalogs.error || 'Класс недоступен для общего справочника услуг.'
            return
        }
        if (!schema.value) {
            error.value = 'Раздел не настроен.'
            return
        }
        loading.value = true
        if (!editorOpen.value) error.value = ''
        try {
            if (calendar.value && !visaName.value) {
                const services = catalogSchemas['service-items']
                if (!visaId.value || !services) throw new Error('Откройте календарь из списка виз.')
                const visa = await catalogApi.get(services.endpoint, visaId.value)
                if (version !== listVersion) return
                if (visa.ServiceTypeId !== 5) throw new Error('Услуга не относится к визам.')
                visaName.value = String(visa.Name) + ' · ' + String(visa.CountryName)
            }
            const result = await catalogApi.list(schema.value.endpoint, query())
            if (version !== listVersion) return
            items.value = result.Items
            total.value = result.TotalCount
        } catch (e) {
            if (version !== listVersion) return
            items.value = []
            total.value = 0
            error.value = e instanceof Error ? e.message : 'Ошибка загрузки'
        } finally {
            if (version === listVersion) loading.value = false
        }
    }

    function resetErrors() {
        error.value = ''
        fieldErrors.value = {}
        conflict.value = false
    }

    function close() {
        if (saving.value) return
        editVersion++
        editorOpen.value = false
        resetErrors()
    }

    function openCreate() {
        if (!schema.value) return
        if (resource.value === 'service-items' && !serviceClass.value) return
        editVersion++
        resetErrors()
        editingRecord.value = undefined
        countryIds.value = []
        roleCodes.value = []
        editingId.value = undefined
        editingRevision.value = undefined
        for (const field of schema.value.fields)
            form[field.name] = field.kind === 'boolean' ? false : ''
        if (isExcursion.value) {
            form.AllowsWithoutTransport = true
            startHotelIds.value = []
            transportIds.value = []
        }
        editorOpen.value = true
    }

    async function openEdit(item: CatalogRecord) {
        if (!schema.value) return
        const id = Number(item.Id)
        const version = ++editVersion
        resetErrors()
        try {
            const data = await catalogApi.get(schema.value.endpoint, id)
            if (version !== editVersion) return
            if (resource.value === 'service-items' && data.ServiceTypeId !== serviceClass.value?.Id)
                throw new Error('Услуга относится к другому классу. Обновите список.')
            if (calendar.value && data.ServiceItemId !== visaId.value)
                throw new Error('Запись относится к другой визе.')
            countryIds.value = Array.isArray(data.CountryIds) ? [...data.CountryIds] : []
            editingRecord.value = data
            roleCodes.value = Array.isArray(data.RoleCodes) ? [...data.RoleCodes] : []
            startHotelIds.value = Array.isArray(data.StartHotelIds) ? [...data.StartHotelIds] : []
            transportIds.value = Array.isArray(data.TransportIds) ? [...data.TransportIds] : []
            editingId.value = id
            editingRevision.value = typeof data.Revision === 'number' ? data.Revision : undefined
            for (const field of schema.value.fields) {
                const rawTime = (serviceClass.value || isExcursion.value) && field.kind === 'time'
                form[field.name] = editorValue(data[field.name], rawTime ? 'text' : field.kind)
            }
            editorOpen.value = true
        } catch (e) {
            if (version === editVersion)
                error.value = e instanceof Error ? e.message : 'Ошибка загрузки записи'
        }
    }

    function payload() {
        const result: CatalogRecord = {}
        for (const field of schema.value?.fields ?? []) {
            const value = form[field.name]
            if ((value === '' || value == null) && field.nullable) result[field.name] = null
            else if (field.kind === 'number') result[field.name] = Number(value)
            else result[field.name] = value
        }
        if (editingRevision.value !== undefined) result.Revision = editingRevision.value
        if (resource.value === 'partners') result.RoleCodes = [...roleCodes.value]
        if (serviceClass.value) result.ServiceTypeId = serviceClass.value.Id
        if (calendar.value) result.ServiceItemId = visaId.value
        if (resource.value === 'visa-documents') result.CountryIds = [...countryIds.value]
        if (isExcursion.value) {
            result.StartHotelIds = [...startHotelIds.value]
            result.TransportIds = [...transportIds.value]
        }
        if (serviceClass.value || isExcursion.value) {
            for (const field of ['TimeFrom', 'TimeTo']) {
                const time = result[field]
                if (typeof time === 'string' && time.length === 5) result[field] = time + ':00'
            }
            result.EndDayOffset = result.TimeFrom || result.TimeTo ? Number(form.EndDayOffset || 0) : null
        }
        return result
    }

    async function save(remove = false) {
        if (saving.value || !schema.value) return
        const changesClasses = resource.value === 'service-types'
        if (resource.value === 'service-items' && !serviceClass.value) return
        const version = ++editVersion
        const id = editingId.value
        const revision = editingRevision.value
        resetErrors()
        saving.value = true
        try {
            if (remove) {
                if (!schema.value.removable || !id || !revision) return
                await catalogApi.remove(schema.value.endpoint, id, revision)
            } else {
                await catalogApi.save(schema.value.endpoint, id, payload())
            }
            if (changesClasses) void catalogs.refresh()
            if (version !== editVersion) return
            saving.value = false
            editorOpen.value = false
            if (remove && page.value > 1 && items.value.length === 1) page.value--
            await load()
        } catch (e) {
            if (version !== editVersion) return
            error.value = e instanceof Error ? e.message : 'Ошибка сохранения'
            if (e instanceof AppError) {
                fieldErrors.value = e.fieldErrors
                conflict.value = e.status === 409 && e.code.endsWith('revision_conflict')
            }
        } finally {
            if (version === editVersion) saving.value = false
        }
    }

    function sortKey(column: string) {
        const key = schema.value?.sortKeys?.[column] ?? column
        return key.charAt(0).toLowerCase() + key.slice(1)
    }

    function toggleSort(column: string) {
        if (column === 'RoleCodes' || column === 'CountryNames') return
        const value = sortKey(column)
        sortDirection.value = sortBy.value === value && sortDirection.value === 0 ? 1 : 0
        sortBy.value = value
        page.value = 1
        void load()
    }

    watch([resource, () => route.params.serviceTypeId, () => route.params.visaId, () => serviceClass.value?.Id,
        () => resource.value === 'service-items' && !serviceClass.value && catalogs.loading], () => {
        saving.value = false
        visaName.value = ''
        close()
        page.value = 1
        total.value = 0
        items.value = []
        for (const key of Object.keys(filters)) delete filters[key]
        for (const field of schema.value?.filters ?? []) filters[field.name] = ''
        sortBy.value = ['partners', 'partner-groups', 'service-items', 'excursions'].includes(resource.value) ? 'name' : 'id'
        sortDirection.value = 0
        void load()
    }, { immediate: true })

    if (resource.value === 'partners' && route.query?.create === 'supplier') {
        openCreate()
        roleCodes.value = ['Supplier']
    }

    onScopeDispose(() => {
        editVersion++
        listVersion++
    })

    return {
        resource, schema, items, page, total, loading, error, filters, sortBy, sortDirection,
        editorOpen, editingId, editingRecord, form, saving, conflict, fieldErrors, load, openEdit, openCreate,
        close, save, sortKey, toggleSort, roleCodes, serviceClass, catalogs,
        startHotelIds, transportIds, isExcursion, isVisa, calendar, visaName, countryIds,
    }
}

function editorValue(value:unknown,kind:FieldKind|undefined){
 if(value==null)return kind==='boolean'?false:''
 if(kind==='date'){
  const match=String(value).match(/\d{4}-\d{2}-\d{2}/)
  return match?.[0]??''
 }
 if(kind==='time'){
  const text=String(value)
  const match=text.match(/(?:T|^)(\d{2}:\d{2})(?::\d{2}(?:\.\d+)?)?(?:Z|[+-]\d{2}:?\d{2})?$/)
  return match?.[1]??''
 }
 return typeof value==='string'||typeof value==='number'||typeof value==='boolean'?value:String(value)
}
