import { http } from '@/api/http'
import type { PagedResponse } from '@/api/contracts'

export type CatalogRecord = Record<string, unknown>

export const catalogApi = {
    async list(endpoint: string, params: CatalogRecord) {
        return (await http.get<PagedResponse<CatalogRecord>>(endpoint, { params })).data
    },
    async get(endpoint: string, id: number) {
        return (await http.get<CatalogRecord>(endpoint + '/' + id)).data
    },
    async save(endpoint: string, id: number | undefined, data: CatalogRecord) {
        if (id) await http.put(endpoint + '/' + id, data)
        else await http.post(endpoint, data)
    },
    async remove(endpoint: string, id: number, revision: number) {
        await http.delete(endpoint + '/' + id, { params: { revision } })
    },
}
