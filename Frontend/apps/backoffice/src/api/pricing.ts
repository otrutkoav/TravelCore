import { packagesApi } from '@/modules/pricing/api/pricing'
import { pricingHttp } from './http'
import type { FlightPriceAvailability,HotelPriceAvailability } from './contracts'

export const pricingApi={
 packages: () => packagesApi.list({ isDisabled: false }),
 async flightAvailability(packageId:number){return (await pricingHttp.get<FlightPriceAvailability>(`/api/pricing/packages/${packageId}/availability/flights`)).data},
 async hotelAvailability(packageId:number){return (await pricingHttp.get<HotelPriceAvailability>(`/api/pricing/packages/${packageId}/availability/hotels`)).data},
}
