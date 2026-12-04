import { fileURLToPath, URL } from 'node:url'
import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [vue()],
  resolve: { alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) } },
  server: {
    port: 5174,
    proxy: {
      '/identity-api': {
        target: process.env.TOURCORE_IDENTITY_PROXY ?? 'https://localhost:7180',
        changeOrigin: true,
        secure: false,
        rewrite: path => path.replace(/^\/identity-api/, ''),
      },
      '/pricing-api': {
        target: process.env.TOURCORE_PRICING_PROXY ?? 'https://localhost:7282',
        changeOrigin: true,
        secure: false,
        rewrite: path => path.replace(/^\/pricing-api/, ''),
      },
      '/catalog-api': {
        target: process.env.TOURCORE_CATALOG_PROXY ?? 'https://localhost:7079',
        changeOrigin: true,
        secure: false,
        rewrite: path => path.replace(/^\/catalog-api/, ''),
      },
    },
  },
})
