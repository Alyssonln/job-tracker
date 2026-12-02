/// <reference types="vitest/config" />
import { fileURLToPath, URL } from 'node:url'
import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

const raizDoRepositorio = fileURLToPath(new URL('../..', import.meta.url))

export default defineConfig({
  plugins: [react(), tailwindcss()],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  build: {
    // O SPA é servido pela própria Api, na mesma origem.
    outDir: '../JobTracker.Api/wwwroot',
    emptyOutDir: true,
  },
  server: {
    // produto.json (configuração central) fica na raiz do repositório.
    fs: { allow: [raizDoRepositorio] },
    proxy: {
      '/api': 'http://localhost:5146',
    },
  },
  test: {
    environment: 'jsdom',
    setupFiles: ['./src/testes/setup.ts'],
    restoreMocks: true,
  },
})
