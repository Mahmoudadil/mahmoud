import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api/Products': { 
        target: 'http://127.0.0.1:5002',
        changeOrigin: true,
      },
      '/api/Orders': { 
        target: 'http://127.0.0.1:5003',
        changeOrigin: true,
      },
      '/api/Account': { 
        target: 'http://127.0.0.1:5001',
        changeOrigin: true,
      }
    }
  }
})