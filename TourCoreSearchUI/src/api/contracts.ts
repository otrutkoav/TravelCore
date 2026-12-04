export interface PagedResponse<T>{Items:T[];Page:number;PageSize:number;TotalCount:number}
export interface LookupItem{Id:number;Name:string;CountryId?:number;ParentId?:number;Code?:string}
export interface TourListItem{Id:number;Name:string;Status:number}
export interface TourTypeItem{Id:number;Name:string;ParentId?:number}
export interface TokenResponse{access_token:string;token_type:string;expires_in:number;username:string;roles:string[]}
export interface ApiError{Code?:string;Message?:string;Details?:Record<string,string[]>;TraceId?:string}
export interface SearchRequest{Departure:{CityIds:number[];IncludeToursWithoutRouteServices:boolean};Destination:{Countries:{CountryId:number;CityIds:number[]}[]};TourTypeIds:number[];TourIds:number[];StartDates:string[];DurationsInNights:number[];Tourists:{Adults:number;Children:{Age:number}[]};Page:number;PageSize:number}
export interface NamedReference{Id:number;Name:string}
export interface CityReference extends NamedReference{CountryId:number}
export interface CodeReference{Id?:number;Code:string;Name?:string}
export interface Money{Amount:number;CurrencyId:number;CurrencyCode?:string;CurrencyName?:string}
export interface RoutePoint{Country:NamedReference;City:CityReference;Airport:CodeReference}
export interface FlightSegment{CharterId:number;FlightNumber:string;Airline:CodeReference;Departure:RoutePoint;Arrival:RoutePoint}
export interface SearchService{TourServiceId:number;ServiceType:{Id:number;Code:string;Name:string};Name:string;Price:Money;Flight?:{Segments:FlightSegment[]};Hotel?:{Id:number;Code:string;Name:string;Country:NamedReference;City:CityReference;CheckIn:string;CheckOut:string;Nights:number;RoomType?:NamedReference;RoomCategory?:NamedReference;Accommodation?:NamedReference;Meal?:NamedReference}}
export interface SearchOffer{OfferId:string;Tour:{Id:number;Name:string;Types:NamedReference[]};StartDate:string;EndDate:string;Nights:number;Tourists:{Adults:number;Children:{Age:number;Category:string}[]};Destination:{Country:NamedReference;City:NamedReference};Price:Money;Services:SearchService[]}
export interface SearchResponse{Items:SearchOffer[];Page:number;PageSize:number;TotalCount:number}
