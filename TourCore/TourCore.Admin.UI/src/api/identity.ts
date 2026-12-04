import { identityHttp } from './http'

export interface TokenResponse {
  access_token: string
  token_type: string
  expires_in: number
  username: string
  roles: string[]
}

export async function login(username: string, password: string) {
  return (await identityHttp.post<TokenResponse>('/api/v1/auth/login', { username, password })).data
}
