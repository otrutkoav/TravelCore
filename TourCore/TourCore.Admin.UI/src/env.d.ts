/// <reference types="vite/client" />

interface TourCoreRuntimeConfig {
  apiBaseUrl: string
  identityBaseUrl?: string
  identityAuthority?: string
  pricingBaseUrl?: string
  environmentName?: string
}

interface Window {
  __TOURCORE_CONFIG__?: TourCoreRuntimeConfig
}
