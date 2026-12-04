import axios, { AxiosError } from 'axios'
import type { ApiErrorResponse } from './contracts'

export class AppError extends Error {
  constructor(message:string, public readonly code='unknown_error', public readonly status?:number, public readonly fieldErrors:Record<string,string[]>={}) { super(message) }
}
const config = window.__TOURCORE_CONFIG__
const tokenKey = 'tourcore.admin.access-token'
export const http = axios.create({ baseURL:config?.apiBaseUrl?.replace(/\/$/,'')??'', timeout:30000, headers:{Accept:'application/json'} })
http.interceptors.request.use(request=>{
  const token=sessionStorage.getItem(tokenKey)
  if(token) request.headers.Authorization=`Bearer ${token}`
  return request
})
http.interceptors.response.use(undefined,(error:AxiosError<ApiErrorResponse>)=>{
  if(!error.response) return Promise.reject(new AppError('Не удалось подключиться к API.','network_error'))
  if(error.response.status===401){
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
pricingHttp.interceptors.request.use(request=>{const token=sessionStorage.getItem(tokenKey);if(token)request.headers.Authorization=`Bearer ${token}`;return request})
pricingHttp.interceptors.response.use(undefined,(error:AxiosError<ApiErrorResponse>)=>{
  if(!error.response)return Promise.reject(new AppError('Не удалось подключиться к Pricing API.','network_error'))
  if(error.response.status===401){window.dispatchEvent(new CustomEvent('tourcore:unauthorized'));return Promise.reject(new AppError('Сеанс авторизации истёк. Войдите снова.','unauthorized',401))}
  return Promise.reject(new AppError(error.response.data?.Message||'Pricing API вернул ошибку.',error.response.data?.Code||'http_error',error.response.status))
})
export const accessTokenStorage={
  get:()=>sessionStorage.getItem(tokenKey),
  set:(token:string)=>sessionStorage.setItem(tokenKey,token),
  clear:()=>sessionStorage.removeItem(tokenKey),
}
