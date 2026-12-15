import axios,{AxiosError} from 'axios'
import type {ApiError} from './contracts'
const config=window.__TOURCORE_SEARCH_CONFIG__
export class AppError extends Error{constructor(message:string,public readonly code='unknown_error',public readonly status?:number,public readonly fieldErrors:Record<string,string[]>={}){super(message)}}
function client(baseURL:string){const value=axios.create({baseURL:baseURL.replace(/\/$/,''),timeout:60_000,headers:{Accept:'application/json'}});value.interceptors.response.use(undefined,(error:AxiosError<ApiError>)=>{if(!error.response)return Promise.reject(new AppError('Не удалось подключиться к API.','network_error'));const body=error.response.data;return Promise.reject(new AppError(body?.Message??'API вернул ошибку.',body?.Code??'http_error',error.response.status,body?.Details??{}))});return value}
export const searchHttp=client(config?.searchBaseUrl??'/search-api')
