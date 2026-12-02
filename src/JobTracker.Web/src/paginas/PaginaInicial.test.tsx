import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { render, screen } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import { produto } from '@/config/produto'
import { PaginaInicial } from './PaginaInicial'

function renderizar() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={queryClient}>
      <PaginaInicial />
    </QueryClientProvider>,
  )
}

describe('PaginaInicial', () => {
  it('mostra o nome do produto e que o servidor está no ar', async () => {
    const fetchFalso = vi.fn().mockResolvedValue(Response.json({ situacao: 'no-ar' }))
    vi.stubGlobal('fetch', fetchFalso)

    renderizar()

    expect(screen.getByRole('heading', { name: produto.nome })).toBeInTheDocument()
    expect(await screen.findByText('Servidor no ar.')).toBeInTheDocument()
    expect(fetchFalso).toHaveBeenCalledWith('/api/sistema/status', expect.anything())
  })

  it('avisa quando não consegue falar com o servidor', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, { status: 503 })))

    renderizar()

    expect(await screen.findByText('Não foi possível falar com o servidor.')).toBeInTheDocument()
  })
})
