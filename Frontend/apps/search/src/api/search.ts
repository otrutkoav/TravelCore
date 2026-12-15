import {searchHttp} from './http'
import type {LookupItem,SearchRequest,SearchResponse} from './contracts'
export async function searchTours(request:SearchRequest){return(await searchHttp.post<SearchResponse>('/api/search/tours',request)).data}
export interface SearchFilters{DepartureCities:LookupItem[];Countries:LookupItem[];DestinationCities:LookupItem[];TourTypes:LookupItem[];Tours:LookupItem[]}
export async function loadSearchFilters(countryIds:number[]=[]){return(await searchHttp.get<SearchFilters>('/api/search/filters',{params:{countryIds},paramsSerializer:{indexes:null}})).data}
