import { ref, watch } from 'vue'
import { catalogApi, type CatalogRecord } from './catalogApi'
import { catalogSchemas } from './catalogSchemas'

export function usePartnerMatches(name: () => string) {
    const matches = ref<CatalogRecord[]>([])
    watch(name, (value, _, onCleanup) => {
        matches.value = []
        const search = value.trim()
        const catalog = catalogSchemas.partners
        if (!search || !catalog) return
        let current = true
        const timer = window.setTimeout(async () => {
            try {
                const result = await catalogApi.list(catalog.endpoint, {
                    'filter.exactName': search,
                    page: 1,
                    pageSize: 3,
                })
                if (current) matches.value = result.Items
            } catch {
                // Suggestions are optional. Saving still uses normal API validation.
                if (current) matches.value = []
            }
        }, 300)
        onCleanup(() => {
            current = false
            window.clearTimeout(timer)
        })
    })
    return matches
}
