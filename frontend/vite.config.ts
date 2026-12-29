
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': {
        target: 'https://localhost:7047',
        changeOrigin: true,
        secure: false,
      },
      '/hubs': {
        target: 'https://localhost:7047',
        changeOrigin: true,
        secure: false,
        ws: true,
      },
    },
  },
})
