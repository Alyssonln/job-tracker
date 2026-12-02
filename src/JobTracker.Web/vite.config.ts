/// <reference types="vitest/config" />
import { readFileSync } from 'node:fs'
import { fileURLToPath, URL } from 'node:url'
import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig, type Plugin } from 'vite'

const raizDoRepositorio = fileURLToPath(new URL('../..', import.meta.url))
const produto = JSON.parse(readFileSync(new URL('../../produto.json', import.meta.url), 'utf-8')) as {
  nome: string
}

/** Troca %NOME_DO_PRODUTO% no index.html pelo nome da configuração central. */
function nomeDoProdutoNoHtml(): Plugin {
  return {
    name: 'nome-do-produto-no-html',
    transformIndexHtml: (html) => html.replaceAll('%NOME_DO_PRODUTO%', produto.nome),
  }
}

export default defineConfig({
  plugins: [react(), tailwindcss(), nomeDoProdutoNoHtml()],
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
      // A Api roda em HTTPS no desenvolvimento: os cookies de sessão e antiforgery são Secure.
      '/api': { target: 'https://localhost:7286', secure: false },
    },
  },
  test: {
    environment: 'jsdom',
    setupFiles: ['./src/testes/setup.ts'],
    restoreMocks: true,
  },
})
