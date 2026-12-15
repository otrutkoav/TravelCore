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
