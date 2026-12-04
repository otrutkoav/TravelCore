import axios, { AxiosError } from 'axios'
import type { PricingApiError } from './contracts'

const config = window.__TOURCORE_PRICING_CONFIG__
const tokenKey = 'tourcore.pricing.access-token'

export class AppError extends Error {
  constructor(
    message: string,
    public readonly code = 'unknown_error',
    public readonly status?: number,
    public readonly fieldErrors: Record<string, string[]> = {},
  ) { super(message) }
}

function createClient(baseURL: string) {
  const client = axios.create({ baseURL: baseURL.replace(/\/$/, ''), timeout: 30_000, headers: { Accept: 'application/json' } })
  client.interceptors.request.use(request => {
    const token = sessionStorage.getItem(tokenKey)
    if (token) request.headers.Authorization = `Bearer ${token}`
    return request
  })
  client.interceptors.response.use(undefined, (error: AxiosError<PricingApiError>) => {
    if (!error.response) return Promise.reject(new AppError('Не удалось подключиться к API.', 'network_error'))
    if (error.response.status === 401) {
      window.dispatchEvent(new CustomEvent('tourcore:unauthorized'))
      return Promise.reject(new AppError('Сеанс авторизации истёк. Войдите снова.', 'unauthorized', 401))
    }
    const body = error.response.data
    return Promise.reject(new AppError(
      body?.Message || (error.response.status === 403 ? 'Недостаточно прав для операции.' : 'API вернул ошибку.'),
      body?.Code || 'http_error',
      error.response.status,
      body?.Details ?? {},
    ))
  })
  return client
}

export const identityHttp = createClient(config?.identityBaseUrl ?? '/identity-api')
export const pricingHttp = createClient(config?.pricingBaseUrl ?? '/pricing-api')
export const catalogHttp = createClient(config?.catalogBaseUrl ?? '/catalog-api')
export const accessTokenStorage = {
  get: () => sessionStorage.getItem(tokenKey),
  set: (token: string) => sessionStorage.setItem(tokenKey, token),
  clear: () => sessionStorage.removeItem(tokenKey),
}
