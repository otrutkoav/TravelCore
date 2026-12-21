import { computed, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { AppError } from '@/api/http'
import { optionsApi, type Coverage, type Definition, type OptionValue, type Variant } from './serviceOptionsApi'

export function newValue(order: number): OptionValue {
    return { Id: 0, Name: '', NameEn: null, Code: '', IsDisabled: false, SortOrder: order }
}

export function useServiceOptions() {
    const route = useRoute()
    const typeId = computed(() => Number(route.params.serviceTypeId))
    const itemId = computed(() => Number(route.params.itemId || 0))
    const api = computed(() => optionsApi(typeId.value, itemId.value))
    const definition = ref<Definition>()
    const title = ref('')
    const revision = ref(0)
    const archived = ref(false)
    const selected = ref<Record<number, number | ''>>({})
    const variants = ref<Variant[]>([])
    const coverageVariant = ref<Variant>()
    const disabled = ref('')
    const page = ref(1)
    const total = ref(0)
    const busy = ref(false)
    const error = ref('')
    const notice = ref('')
    const active = computed(() => definition.value?.Parameters.filter(p => !p.IsDisabled) ?? [])
    let sequence = 0

    async function run(action: (current: () => boolean) => Promise<void>) {
        const id = ++sequence
        busy.value = true
        error.value = ''
        notice.value = ''
        try {
            await action(() => sequence === id)
        } catch (e) {
            if (sequence !== id) return
            const details = e instanceof AppError ? Object.values(e.fieldErrors).flat().join(' ') : ''
            error.value = details || (e instanceof Error ? e.message : 'Ошибка загрузки')
        } finally {
            if (sequence === id) busy.value = false
        }
    }

    async function list(current: () => boolean, target: number, filter: string) {
        const { data } = await api.value.list(target, filter)
        if (!current()) return
        variants.value = data.Items
        total.value = data.TotalCount
        page.value = data.Page
        disabled.value = filter
    }

    function load() {
        return run(async current => {
            const client = api.value
            const [options, owner] = await Promise.all([
                client.loadDefinition(), itemId.value ? client.loadItem() : client.loadClass(),
            ])
            if (!current()) return
            if ('ServiceTypeId' in owner.data) {
                if (owner.data.ServiceTypeId !== typeId.value) throw new Error('Услуга относится к другому классу.')
                await list(current, 1, '')
                if (!current()) return
                revision.value = owner.data.Revision
                archived.value = owner.data.IsDisabled
            }
            definition.value = options.data
            coverageVariant.value = undefined
            title.value = owner.data.Name
            selected.value = Object.fromEntries(options.data.Parameters.map(p => [p.Id, '']))
        })
    }

    watch([typeId, itemId], () => {
        coverageVariant.value = undefined
        definition.value = undefined
        title.value = ''
        variants.value = []
        load()
    }, { immediate: true })

    function save() {
        return run(async current => {
            if (!definition.value) return
            const { data } = await api.value.save(definition.value)
            if (!current()) return
            definition.value = data
            notice.value = 'Параметры сохранены.'
        })
    }

    function saveCoverage(coverage: Coverage) {
        return run(async current => {
            const variant = coverageVariant.value
            if (!variant) return
            const { data } = await api.value.saveCoverage(revision.value, variant.Id, coverage)
            if (!current()) return
            revision.value = data.Revision
            variants.value = variants.value.map(row => row.Id === variant.Id ? data.Variant : row)
            coverageVariant.value = undefined
            notice.value = 'Покрытие варианта №' + variant.Id + ' сохранено.'
        })
    }

    function change(variant?: Variant) {
        return run(async current => {
            const choices = active.value.filter(p => selected.value[p.Id])
                .map(p => ({ ParameterId: p.Id, ValueId: Number(selected.value[p.Id]) }))
            const { data } = variant
                ? await api.value.toggle(revision.value, variant)
                : await api.value.resolve(revision.value, choices)
            if (!current()) return
            revision.value = data.Revision
            notice.value = 'Вариант №' + data.Variant.Id + (data.Variant.IsDisabled ? ' в архиве.' : ' доступен.')
            await list(current, variant ? page.value : 1, variant ? disabled.value : '')
            if (current() && !variants.value.length && page.value > 1) await list(current, page.value - 1, disabled.value)
        })
    }

    function describe(variant: Variant) {
        return definition.value?.Parameters.flatMap(p => {
            const choice = variant.Values.find(v => v.ParameterId === p.Id)
            if (!choice) return []
            const value = p.Values.find(v => v.Id === choice.ValueId)
            return [p.Name + ' — ' + (value?.Name ?? choice.ValueId)]
        }).join(', ') || 'Базовый вариант'
    }

    function show(target: number, filter = disabled.value) {
        return run(current => list(current, target, filter))
    }

    return { typeId, itemId, title, definition, archived, active, selected, variants, page, total, disabled,
        busy, error, notice, load, save, change, describe, show, coverageVariant, saveCoverage }
}
