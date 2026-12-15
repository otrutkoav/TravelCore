import { pricingHttp } from '@/api/http'
import type {
  FlightPrice,
  FlightPriceCommand,
  HotelMealPriceRule,
  HotelMealPriceRuleCommand,
  HotelPriceComponent,
  HotelPriceComponentCommand,
  HotelPriceRule,
  HotelPriceRuleCommand,
  PriceBlock,
  PriceBlockCommand,
  PriceBlockPage,
  PricePackage,
  PricePackageCommand,
  Season,
  SPOType,
  SPOTypeCommand,
} from './contracts'

export const packagesApi = {
  list: async (params: { countryId?: number; isDisabled?: boolean; search?: string } = {}) =>
    (await pricingHttp.get<PricePackage[]>('/api/pricing/packages', { params })).data,
  get: async (id: number) => (await pricingHttp.get<PricePackage>(`/api/pricing/packages/${id}`)).data,
  create: async (command: PricePackageCommand) =>
    (await pricingHttp.post<PricePackage>('/api/pricing/packages', command)).data,
  update: async (id: number, command: PricePackageCommand) =>
    (await pricingHttp.put<PricePackage>(`/api/pricing/packages/${id}`, command)).data,
  remove: async (id: number) => {
    await pricingHttp.delete(`/api/pricing/packages/${id}`)
  },
}

export const blocksApi = {
  list: async (pricePackageId: number) =>
    (await pricingHttp.get<PriceBlock[]>('/api/pricing/blocks', { params: { pricePackageId } })).data,
  search: async (params: Record<string, unknown>) =>
    (await pricingHttp.get<PriceBlockPage>('/api/pricing/blocks/search', { params })).data,
  get: async (id: number) => (await pricingHttp.get<PriceBlock>(`/api/pricing/blocks/${id}`)).data,
  create: async (command: PriceBlockCommand) =>
    (await pricingHttp.post<PriceBlock>('/api/pricing/blocks', command)).data,
  update: async (id: number, command: PriceBlockCommand) =>
    (await pricingHttp.put<PriceBlock>(`/api/pricing/blocks/${id}`, command)).data,
  copy: async (id: number) => (await pricingHttp.post<PriceBlock>(`/api/pricing/blocks/${id}/copy`)).data,
  changeState: async (id: number, state: number) =>
    (await pricingHttp.put<PriceBlock>(`/api/pricing/blocks/${id}/state`, { State: state })).data,
  remove: async (id: number) => {
    await pricingHttp.delete(`/api/pricing/blocks/${id}`)
  },
}

export const hotelPricesApi = {
  rules: async (priceBlockId: number, hotelId?: number) =>
    (await pricingHttp.get<HotelPriceRule[]>('/api/pricing/hotel-rules', { params: { priceBlockId, hotelId } }))
      .data,
  createRule: async (command: HotelPriceRuleCommand) =>
    (await pricingHttp.post<HotelPriceRule>('/api/pricing/hotel-rules', command)).data,
  updateRule: async (id: number, command: HotelPriceRuleCommand) =>
    (await pricingHttp.put<HotelPriceRule>(`/api/pricing/hotel-rules/${id}`, command)).data,
  removeRule: async (id: number) => {
    await pricingHttp.delete(`/api/pricing/hotel-rules/${id}`)
  },
  components: async (ruleId: number) =>
    (await pricingHttp.get<HotelPriceComponent[]>(`/api/pricing/hotel-rules/${ruleId}/components`)).data,
  createComponent: async (ruleId: number, command: HotelPriceComponentCommand) =>
    (await pricingHttp.post<HotelPriceComponent>(`/api/pricing/hotel-rules/${ruleId}/components`, command)).data,
  updateComponent: async (id: number, command: HotelPriceComponentCommand) =>
    (await pricingHttp.put<HotelPriceComponent>(`/api/pricing/hotel-rules/components/${id}`, command)).data,
  removeComponent: async (id: number) => {
    await pricingHttp.delete(`/api/pricing/hotel-rules/components/${id}`)
  },
  mealRules: async (priceBlockId: number) =>
    (await pricingHttp.get<HotelMealPriceRule[]>('/api/pricing/hotel-meal-rules', { params: { priceBlockId } }))
      .data,
  createMealRule: async (command: HotelMealPriceRuleCommand) =>
    (await pricingHttp.post<HotelMealPriceRule>('/api/pricing/hotel-meal-rules', command)).data,
  updateMealRule: async (id: number, command: HotelMealPriceRuleCommand) =>
    (await pricingHttp.put<HotelMealPriceRule>(`/api/pricing/hotel-meal-rules/${id}`, command)).data,
  removeMealRule: async (id: number) => {
    await pricingHttp.delete(`/api/pricing/hotel-meal-rules/${id}`)
  },
}

export const flightPricesApi = {
  list: async (priceBlockId: number, charterId?: number, airClassId?: number) =>
    (
      await pricingHttp.get<FlightPrice[]>('/api/pricing/flight-prices', {
        params: { priceBlockId, charterId, airClassId },
      })
    ).data,
  create: async (command: FlightPriceCommand) =>
    (await pricingHttp.post<FlightPrice>('/api/pricing/flight-prices', command)).data,
  update: async (id: number, command: FlightPriceCommand) =>
    (await pricingHttp.put<FlightPrice>(`/api/pricing/flight-prices/${id}`, command)).data,
  remove: async (id: number) => {
    await pricingHttp.delete(`/api/pricing/flight-prices/${id}`)
  },
}

export const pricingLookupsApi = {
  spoTypes: async () => (await pricingHttp.get<SPOType[]>('/api/pricing/spo-types')).data,
  seasons: async () =>
    (await pricingHttp.get<Season[]>('/api/pricing/seasons', { params: { isActive: true } })).data,
}

export const spoTypesApi = {
  list: async () => (await pricingHttp.get<SPOType[]>('/api/pricing/spo-types')).data,
  create: async (command: SPOTypeCommand) =>
    (await pricingHttp.post<SPOType>('/api/pricing/spo-types', command)).data,
  update: async (id: number, command: SPOTypeCommand) =>
    (await pricingHttp.put<SPOType>(`/api/pricing/spo-types/${id}`, command)).data,
  remove: async (id: number) => {
    await pricingHttp.delete(`/api/pricing/spo-types/${id}`)
  },
}
