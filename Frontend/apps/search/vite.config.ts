import { fileURLToPath, URL } from 'node:url'
import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [vue()],
  resolve: { alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) } },
  server: { port: 5175, proxy: {
    '/search-api': { target: process.env.TOURCORE_SEARCH_PROXY ?? 'https://localhost:7382', changeOrigin: true, secure: false, rewrite: path => path.replace(/^\/search-api/, '') },
  } },
})
