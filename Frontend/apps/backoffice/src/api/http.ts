import { accessToken, currentUser } from './identity'
import { watch } from 'vue'
import axios, { AxiosError } from 'axios'
import type { ApiErrorResponse } from './contracts'

export class AppError extends Error {
  constructor(message:string, public readonly code='unknown_error', public readonly status?:number, public readonly fieldErrors:Record<string,string[]>={}) { super(message) }
}
const config = window.__TOURCORE_CONFIG__
export const http = axios.create({ baseURL:config?.apiBaseUrl?.replace(/\/$/,'')??'', timeout:30000, headers:{Accept:'application/json'} })
http.interceptors.request.use(async request=>{
  request.headers.Authorization='Bearer ' + await accessToken()
  return request
})
http.interceptors.response.use(undefined,(error:AxiosError<ApiErrorResponse>)=>{
  if(!error.response) return Promise.reject(new AppError('Не удалось подключиться к API.','network_error'))
  if(error.response.status===401){
    if (error.config?.headers.Authorization === 'Bearer ' + currentUser.value?.access_token)
      window.dispatchEvent(new CustomEvent('tourcore:unauthorized'))
    return Promise.reject(new AppError('Сеанс авторизации истёк. Войдите снова.','unauthorized',401))
  }
  const body=error.response.data
  const fieldErrors:Record<string,string[]>={}
  if(body?.Details) for(const [field,errors] of Object.entries(body.Details)) fieldErrors[field]=errors.map(x=>x.Message)
  return Promise.reject(new AppError(body?.Message||'API вернул ошибку.',body?.Code||'http_error',error.response.status,fieldErrors))
})

export const identityHttp=axios.create({baseURL:(config?.identityBaseUrl??'/identity-api').replace(/\/$/,''),timeout:30000,headers:{Accept:'application/json'}})
export const pricingHttp=axios.create({baseURL:(config?.pricingBaseUrl??'/pricing-api').replace(/\/$/,''),timeout:30000,headers:{Accept:'application/json'}})

let pricing: { parent: string; token: Promise<string>; expires: number } | undefined
watch(currentUser, () => { pricing = undefined }, { flush: 'sync' })
pricingHttp.interceptors.request.use(async request => {
  const parent = await accessToken()
  if (!pricing || pricing.parent !== parent || pricing.expires <= Date.now()) {
    const token = identityHttp.post<{access_token:string}>('/api/v1/auth/development/pricing', null, {
      headers: { Authorization: 'Bearer ' + parent },
    }).then(response => response.data.access_token)
    pricing = { parent, token, expires: Date.now() + 240000 }
    token.catch(() => {
      if (pricing?.token === token) pricing = undefined
    })
  }
  request.headers.Authorization = 'Bearer ' + await pricing.token
  return request
})
pricingHttp.interceptors.response.use(undefined, (error: AxiosError<ApiErrorResponse>) => {
  if (error.response?.status === 401) pricing = undefined
  const body = error.response?.data
  const fields: Record<string, string[]> = {}
  for (const [field, details] of Object.entries(body?.Details ?? {})) {
    if (Array.isArray(details)) fields[field] = details.map(value => typeof value === 'string' ? value : value.Message)
  }
  const fallback = error.response?.status === 403 ? 'Недостаточно прав для операции.' : 'Не удалось получить данные Pricing.'
  return Promise.reject(new AppError(body?.Message || fallback, body?.Code || 'pricing_error', error.response?.status, fields))
})
