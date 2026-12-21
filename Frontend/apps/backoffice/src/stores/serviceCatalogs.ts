import { defineStore } from 'pinia'
import { ref } from 'vue'
import { listServiceClasses, type ServiceClass } from '@/api/serviceClasses'

export const useServiceCatalogs = defineStore('serviceCatalogs', () => {
    const classes = ref<ServiceClass[]>([])
    const loading = ref(false)
    const error = ref('')
    let request: AbortController | undefined

    function clear() {
        request?.abort()
        classes.value = []
        loading.value = false
        error.value = ''
    }

    async function refresh() {
        request?.abort()
        const current = new AbortController()
        request = current
        loading.value = true
        error.value = ''
        try {
            const result = await listServiceClasses(current.signal)
            if (!current.signal.aborted) classes.value = result
        } catch (e) {
            if (current.signal.aborted) return
            classes.value = []
            error.value = e instanceof Error ? e.message : 'Не удалось получить классы услуг'
        } finally {
            if (!current.signal.aborted) loading.value = false
        }
    }

    return { classes, loading, error, refresh, clear }
})
