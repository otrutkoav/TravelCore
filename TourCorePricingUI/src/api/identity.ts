import { identityHttp } from './http'
import type { TokenResponse } from './contracts'

export async function login(username: string, password: string) {
  return (await identityHttp.post<TokenResponse>('/api/v1/auth/login', { username, password })).data
}
