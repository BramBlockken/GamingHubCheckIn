import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

const apiUrl = 'http://localhost:5015' // ← de http-poort van je API

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': apiUrl,
    },
  },
})
