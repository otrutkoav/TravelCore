import { OidcClient, WebStorageStateStore } from 'oidc-client-ts'
import { AxiosError } from 'axios'
import { identityHttp } from '@/api/http'

export interface Account {
  id: string
  username: string
  email: string
  isActive: boolean
  lockoutEnd: string | null
  roles: string[]
  version: string
}

export interface Page {
  items: Account[]
  totalCount: number
  totalPages: number
}

function client() {
  const authority = window.__TOURCORE_CONFIG__?.identityAuthority ??
    (import.meta.env.DEV ? 'https://localhost:7180' : '')
  if (!authority.startsWith('https://')) throw new Error('Проверьте настройку identityAuthority.')
  return new OidcClient({
    authority,
    client_id: 'identity-admin-ui',
    redirect_uri: location.origin + location.pathname,
    response_type: 'code',
    scope: 'openid identity.manage',
    loadUserInfo: false,
    stateStore: new WebStorageStateStore({ store: sessionStorage }),
  })
}

let login: { token: string; id: string } | undefined
let error = ''

export async function beginLogin(username: string) {
  const oidc = client()
  await oidc.clearStaleState()
  const request = await oidc.createSigninRequest({ prompt: 'login', login_hint: username })
  location.assign(request.url)
}

export async function finishLogin(callback: string, username: string) {
  try {
    const result = await client().processSigninResponse(callback)
    if (!result.profile.sub || !result.access_token) throw new Error()
    if (result.profile.name !== username) {
      error = 'Войдите под тем же логином, что и в Admin UI.'
      return
    }
    login = { token: result.access_token, id: result.profile.sub }
  } catch {
    error = 'Вход в Identity не завершён. Повторите попытку.'
  }
}

export function takeLogin() {
  const result = { login, error }
  login = undefined
  error = ''
  return result
}

export function message(reason: unknown) {
  if (reason instanceof AxiosError) {
    if (reason.response?.status === 429) return 'Слишком много попыток. Подождите минуту.'
    if (reason.response?.status === 401) return 'Срок доступа истёк. Подтвердите вход заново.'
    if (reason.response?.status === 409) return reason.response.data?.Message || 'Обновите данные.'
    return reason.response?.data?.Message ?? 'Не удалось выполнить запрос к Identity.'
  }
  return reason instanceof Error ? reason.message : 'Не удалось выполнить запрос.'
}

export async function reset(username: string, code: string, newPassword: string) {
  await identityHttp.post('/api/v1/auth/password/reset', { username, code, newPassword })
}
