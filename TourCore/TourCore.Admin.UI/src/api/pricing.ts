import { pricingHttp } from './http'
import type { FlightPriceAvailability,HotelPriceAvailability,PricePackage } from './contracts'

export const pricingApi={
 async packages(){return (await pricingHttp.get<PricePackage[]>('/api/pricing/packages',{params:{isDisabled:false}})).data},
 async flightAvailability(packageId:number){return (await pricingHttp.get<FlightPriceAvailability>(`/api/pricing/packages/${packageId}/availability/flights`)).data},
 async hotelAvailability(packageId:number){return (await pricingHttp.get<HotelPriceAvailability>(`/api/pricing/packages/${packageId}/availability/hotels`)).data},
}
