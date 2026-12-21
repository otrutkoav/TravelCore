import type { PagedResponse } from './contracts'
import { http } from './http'

export interface ServiceClass {
    Id: number
    Name: string
}

export async function listServiceClasses(signal: AbortSignal) {
    const classes: ServiceClass[] = []
    for (let page = 1; ; page++) {
        const { data } = await http.get<PagedResponse<ServiceClass>>('/api/v1/services/service-types', {
            params: { page, pageSize: 50, sortBy: 'name', 'filter.usesServiceItems': true },
            signal,
        })
        classes.push(...data.Items)
        if (!data.Items.length || classes.length >= data.TotalCount) return classes
    }
}
