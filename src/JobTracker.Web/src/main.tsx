import { MutationCache, QueryCache, QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router'
import { ErroDaApi } from '@/api/cliente'
import { chaveDaContaAtual } from '@/api/conta'
import { AvisoDeServidorAcordando } from '@/layout/AvisoDeServidorAcordando'
import { App } from './App.tsx'
import './index.css'

/** Sessão expirada ou encerrada em outro lugar: a rota protegida leva ao login. */
function aoFalhar(erro: unknown) {
  if (erro instanceof ErroDaApi && erro.status === 401) {
    queryClient.setQueryData(chaveDaContaAtual, null)
  }
}

const queryClient = new QueryClient({
  queryCache: new QueryCache({ onError: aoFalhar }),
  mutationCache: new MutationCache({ onError: aoFalhar }),
  defaultOptions: {
    queries: {
      // As leituras já retentam falhas transitórias dentro de obterJson (política de "acordando").
      retry: false,
    },
  },
})

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <AvisoDeServidorAcordando />
        <App />
      </BrowserRouter>
    </QueryClientProvider>
  </StrictMode>,
)
