/// <reference types="vite/client" />

interface TourCorePricingRuntimeConfig {
  identityBaseUrl: string
  pricingBaseUrl: string
  catalogBaseUrl: string
  environmentName?: string
}

interface Window {
  __TOURCORE_PRICING_CONFIG__?: TourCorePricingRuntimeConfig
}
