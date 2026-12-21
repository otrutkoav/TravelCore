import { ref, watch, type Ref } from 'vue'
import { catalogApi } from './api/catalog'
import type { PartnerLookup, PriceBlock } from './api/contracts'

export function useBlockSuppliers(items: Ref<PriceBlock[]>) {
    const partners = ref(new Map<number, PartnerLookup>())
    const state = ref<'loading' | 'ready' | 'failed'>('loading')

    watch(items, async (blocks, _, onCleanup) => {
        const controller = new AbortController()
        onCleanup(() => controller.abort())
        state.value = 'loading'
        partners.value.clear()
        const ids = [...new Set(blocks.map(block => block.PartnerId))]
        try {
            const rows = await catalogApi.partnersByIds(ids, controller.signal)
            if (controller.signal.aborted) return
            partners.value = new Map(rows.map(row => [row.Id, row]))
            state.value = 'ready'
        } catch {
            if (!controller.signal.aborted) state.value = 'failed'
        }
    }, { immediate: true })

    function supplierLabel(id: number) {
        if (state.value === 'loading') return '№ ' + id
        if (state.value === 'failed') return '№ ' + id + ' · Справочник недоступен'
        const partner = partners.value.get(id)
        if (!partner) return '№ ' + id + ' · Не сопоставлен'
        const title = partner.Name + ' · № ' + id
        if (partner.IsDisabled) return title + ' (в архиве)'
        if (!partner.RoleCodes.includes('Supplier')) return title + ' (нет роли поставщика)'
        return title
    }

    return { supplierLabel }
}
