export interface TokenResponse {
  access_token: string
  token_type: string
  expires_in: number
  username: string
  roles: string[]
}

export interface PricingApiError {
  Code: string
  Message: string
  Details?: Record<string, string[]> | null
  TraceId?: string
}

export interface PagedResponse<T> {
  Items: T[]
  Page: number
  PageSize: number
  TotalCount: number
}

export interface LookupItem {
  Id: number
  Name: string
  Code?: string
}

export interface PricePackage {
  Id: number
  Name: string
  CountryId: number
  Deleted: boolean
  IsDisabled: boolean
  CreatedByUserId: string
  CreatedAt: string
  UpdatedAt?: string | null
}

export interface PricePackageCommand {
  Name: string
  CountryId: number
  IsDisabled: boolean
}

export interface PriceBlock {
  Id: number
  PricePackageId: number
  SPOTypeId: number
  SeasonId: number
  ServiceTypeId: number
  PartnerId: number
  CurrencyId: number
  Name: string
  Code: string
  Description: string
  Comment?: string | null
  OnlineInfoText?: string | null
  SaleStartsAt?: string | null
  SaleEndsAt?: string | null
  DaysBeforeCheckInFrom?: number | null
  DaysBeforeCheckInTo?: number | null
  ExcludeFromRecalculation: boolean
  State: number
  CreatedAt: string
  UpdatedAt?: string | null
  ActivatedAt?: string | null
  DeactivatedAt?: string | null
  ActivatedForNetAt?: string | null
  CreatedByUserId: string
}

export interface PriceBlockCommand {
  PricePackageId: number
  SPOTypeId: number
  SeasonId: number
  ServiceTypeId: number
  PartnerId: number
  CurrencyId: number
  Name: string
  Code?: string | null
  Description?: string | null
  Comment?: string | null
  OnlineInfoText?: string | null
  SaleStartsAt?: string | null
  SaleEndsAt?: string | null
  DaysBeforeCheckInFrom?: number | null
  DaysBeforeCheckInTo?: number | null
  ExcludeFromRecalculation: boolean
}
export interface PriceBlockPage { Items: PriceBlock[]; Page: number; PageSize: number; TotalCount: number }

export interface SPOType {
  Id: number
  Name: string
  NameLat: string
  CreatedByUserId: string
  CreatedAt: string
  UpdatedAt?: string | null
}
export interface SPOTypeCommand { Name: string; NameLat: string }
export interface Season { Id: number; Name: string; NameLat: string; IsActive: boolean; IsMain: boolean }

export interface HotelLookup extends LookupItem { CountryId: number; CityId: number; Stars?: string }
export interface CityLookup extends LookupItem { CountryId: number }

export interface CharterLookup {
  Id: number
  DepartureCityId: number
  DepartureAirportCode: string
  ArrivalCityId: number
  ArrivalAirportCode: string
  AirlineCode: string
  FlightNumber: string
  AircraftCode: string
  AirClassCode: string
  StopsCount?: number | null
  TimeChangesCode: string
}

export interface AirClassLookup extends LookupItem {
  NameEn: string
  Group: string
  SortOrder: number
}

export interface FlightPriceCommand {
  PriceBlockId: number
  CharterId: number
  AirClassId: number
  TravelDateFrom: string
  TravelDateTo: string
  DaysOfWeekMask: number
  SaleDateFrom?: string | null
  SaleDateTo?: string | null
  AgeFrom?: number | null
  AgeTo?: number | null
  NettoAmount?: number | null
  BruttoAmount?: number | null
  CurrencyId?: number | null
  Priority: number
}

export interface FlightPrice extends FlightPriceCommand {
  Id: number
  CreatedByUserId: string
  CreatedAt: string
  UpdatedAt?: string | null
}

export interface HotelPriceRuleCommand {
  PriceBlockId: number; HotelId: number; RoomTypeId: number; RoomCategoryId: number
  AccommodationTypeId?: number | null; MealTypeId?: number | null; Model: number; Priority: number
  StayDateFrom: string; StayDateTo: string; CheckInDateFrom?: string | null; CheckInDateTo?: string | null
  DaysOfWeekMask: number; MinNights?: number | null; MaxNights?: number | null
  AgeCalculationDate: number; ApplicationObject: number; ApplicationPeriod: number; NettoAmount?: number | null
  BruttoAmount?: number | null; CurrencyId?: number | null
}
export interface HotelPriceRule extends HotelPriceRuleCommand {
  Id: number; CreatedByUserId: string; CreatedAt: string; UpdatedAt?: string | null
}
export interface HotelPriceComponentCommand {
  Type: number; GuestType?: number | null; PlacementType: number; AgeFrom?: number | null
  AgeTo?: number | null; Operation: number; ApplicationObject: number; ApplicationPeriod: number; NettoAmount?: number | null
  BruttoAmount?: number | null; Percent?: number | null; PercentageBase?: number | null
}
export interface HotelPriceComponent extends HotelPriceComponentCommand {
  Id: number; HotelPriceRuleId: number; CreatedByUserId: string; CreatedAt: string; UpdatedAt?: string | null
}
export interface HotelMealPriceRuleCommand {
  PriceBlockId: number; HotelId: number; RoomTypeId?: number | null; RoomCategoryId?: number | null
  AccommodationTypeId?: number | null; FromMealTypeId?: number | null; ToMealTypeId: number
  StayDateFrom: string; StayDateTo: string; CheckInDateFrom?: string | null; CheckInDateTo?: string | null
  DaysOfWeekMask: number; GuestType?: number | null; PlacementType: number; AgeFrom?: number | null
  AgeTo?: number | null; ApplicationObject: number; ApplicationPeriod: number; Operation: number; NettoAmount?: number | null
  BruttoAmount?: number | null; Percent?: number | null; PercentageBase?: number | null
  CurrencyId?: number | null; Priority: number
}
export interface HotelMealPriceRule extends HotelMealPriceRuleCommand {
  Id: number; CreatedByUserId: string; CreatedAt: string; UpdatedAt?: string | null
}
