import { http as catalogHttp } from '@/api/http'
import type { PagedResponse } from '@/api/contracts'
import type { PartnerLookup } from './contracts'
import type { AirClassLookup, CharterLookup, CityLookup, HotelLookup, LookupItem } from './contracts'

async function lookup(path: string) {
  const response = await catalogHttp.get<PagedResponse<LookupItem>>(path, { params: { page: 1, pageSize: 100 } })
  return response.data.Items
}

async function cityLookup(countryId: number) {
  const response = await catalogHttp.get<PagedResponse<CityLookup>>('/api/v1/geography/cities', {
    params: { Page: 1, PageSize: 100, 'Filter.CountryId': countryId },
  })
  return response.data.Items
}

async function hotelLookup(countryId: number, cityId: number) {
  const response = await catalogHttp.get<PagedResponse<HotelLookup>>('/api/v1/hotels', {
    params: { Page: 1, PageSize: 100, 'Filter.CountryId': countryId, 'Filter.CityId': cityId },
  })
  return response.data.Items
}

export const partnerEndpoint = '/api/v1/services/partners'

export const catalogApi = {
  async partnersByIds(ids: number[], signal: AbortSignal) {
    const partners: PartnerLookup[] = []
    for (let offset = 0; offset < ids.length; offset += 100) {
      const params = new URLSearchParams({ pageSize: '100' })
      for (const id of ids.slice(offset, offset + 100)) params.append('filter.ids', String(id))
      const response = await catalogHttp.get<PagedResponse<PartnerLookup>>(partnerEndpoint, { params, signal })
      partners.push(...response.data.Items)
    }
    return partners
  },
  countries: () => lookup('/api/v1/geography/countries'),
  cities: cityLookup,
  serviceTypes: () => lookup('/api/v1/services/service-types'),
  currencies: () => lookup('/api/v1/finance/rates'),
  hotels: hotelLookup,
  hotel: async (id: number) => (await catalogHttp.get<HotelLookup>(`/api/v1/hotels/${id}`)).data,
  roomTypes: () => lookup('/api/v1/hotels/room-types'),
  roomCategories: () => lookup('/api/v1/hotels/room-categories'),
  accommodationTypes: () => lookup('/api/v1/hotels/accommodation-types'),
  mealTypes: () => lookup('/api/v1/hotels/meal-types'),
  airClasses: async () =>
    (
      await catalogHttp.get<PagedResponse<AirClassLookup>>('/api/v1/avia/air-classes', {
        params: { page: 1, pageSize: 100 },
      })
    ).data.Items,
  charters: async (departureCityId?: number, arrivalCityId?: number) =>
    (
      await catalogHttp.get<PagedResponse<CharterLookup>>('/api/v1/avia/charters', {
        params: {
          page: 1,
          pageSize: 100,
          ...(departureCityId ? { 'Filter.DepartureCityId': departureCityId } : {}),
          ...(arrivalCityId ? { 'Filter.ArrivalCityId': arrivalCityId } : {}),
        },
      })
    ).data.Items,
  charter: async (id: number) => (await catalogHttp.get<CharterLookup>(`/api/v1/avia/charters/${id}`)).data,
}
