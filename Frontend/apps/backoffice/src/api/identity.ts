import { shallowRef } from 'vue'
import { UserManager, WebStorageStateStore, type User } from 'oidc-client-ts'

const authority = window.__TOURCORE_CONFIG__?.identityAuthority ??
  (import.meta.env.DEV ? 'https://localhost:7180' : '')
const redirect = location.origin + location.pathname
const storage = new WebStorageStateStore({ store: sessionStorage })
const manager = authority.startsWith('https://') ? new UserManager({
  authority,
  client_id: 'admin-ui',
  redirect_uri: redirect,
  post_logout_redirect_uri: redirect,
  scope: 'openid offline_access tourcore.admin identity.manage',
  response_type: 'code',
  userStore: storage,
  stateStore: storage,
  automaticSilentRenew: false,
  accessTokenExpiringNotificationTimeInSeconds: 30,
  loadUserInfo: false,
  revokeTokensOnSignout: true,
  revokeTokenTypes: ['refresh_token', 'access_token'],
}) : undefined

export const currentUser = shallowRef<User | null>(null)
const channel = new BroadcastChannel('tourcore.admin.session')
let renewing: Promise<User> | undefined
let generation = 0

function safeRoute(value: unknown) {
  return typeof value === 'string' && /^\/(?![\/\\])/.test(value) && !value.startsWith('/login') ? value : '/'
}

export async function beginLogin(returnUrl: unknown) {
  if (!manager) throw new Error('Укажите HTTPS-адрес identityAuthority в app-config.js.')
  await manager.clearStaleState()
  await manager.signinRedirect({ state: { returnUrl: safeRoute(returnUrl) } })
}

export async function clearSession() {
  generation++
  currentUser.value = null
  await manager?.removeUser()
}

async function expired() {
  window.dispatchEvent(new CustomEvent('tourcore:unauthorized'))
}

window.addEventListener('tourcore:unauthorized', () => void clearSession())

channel.onmessage = event => {
  if (event.data === currentUser.value?.profile.sub) void expired()
}

async function refresh() {
  if (renewing) return renewing
  if (!manager || !currentUser.value?.refresh_token) {
    await expired()
    throw new Error('Требуется вход.')
  }
  const start = generation
  const subject = currentUser.value.profile.sub
  renewing = manager.signinSilent().then(async user => {
    if (!user || start !== generation || user.profile.sub !== subject) {
      await manager.removeUser()
      throw new Error('Сеанс завершён.')
    }
    currentUser.value = user
    return user
  }).catch(async reason => {
    if (start === generation) await expired()
    throw reason
  }).finally(() => { renewing = undefined })
  return renewing
}

manager?.events.addAccessTokenExpiring(async () => {
  if (currentUser.value) await refresh().catch(() => undefined)
})

export async function accessToken() {
  const user = currentUser.value
  if (!user) throw new Error('Требуется вход.')
  if (renewing || (user.expires_in ?? 0) <= 30) return (await refresh()).access_token
  return user.access_token
}

export async function logout(reason = 'logout') {
  const user = currentUser.value
  if (!user || !manager) {
    await clearSession()
    return
  }
  channel.postMessage(user.profile.sub)
  try {
    await renewing
    await manager.signoutRedirect({ state: { reason } })
  } catch {
    await clearSession()
    location.replace(redirect + '#/login?reason=local')
  }
}

export async function initializeSession() {
  sessionStorage.removeItem('tourcore.admin.access-token')
  sessionStorage.removeItem('tourcore.admin.user')
  if (!manager) return
  const url = location.href
  const query = new URLSearchParams(location.search)
  const callback = query.has('state')
  if (callback) history.replaceState(null, '', redirect)
  try {
    if (callback && (query.has('code') || query.has('error'))) {
      const user = await manager.signinRedirectCallback(url)
      currentUser.value = user
      const state = user.state as { returnUrl?: string } | undefined
      history.replaceState(null, '', redirect + '#' + safeRoute(state?.returnUrl))
    } else if (callback) {
      const response = await manager.signoutRedirectCallback(url)
      const state = response.userState as { reason?: string } | undefined
      history.replaceState(null, '', redirect + '#/login?reason=' + (state?.reason === 'changed' ? 'changed' : 'logout'))
    } else {
      currentUser.value = await manager.getUser(true)
      if (currentUser.value?.expired) await refresh()
    }
  } catch {
    await clearSession()
    history.replaceState(null, '', redirect + '#/login?reason=expired')
  }
}
