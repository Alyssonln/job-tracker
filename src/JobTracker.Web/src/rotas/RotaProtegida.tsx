import { Navigate, Outlet, useLocation } from 'react-router'
import { useContaAtual } from '@/api/conta'
import { caminhoDoLogin } from './retorno'

/** Só mostra as páginas internas com sessão; sem ela, leva ao login guardando a página pedida. */
export function RotaProtegida() {
  const conta = useContaAtual()
  const local = useLocation()

  if (conta.isPending) {
    return <p className="p-6 text-muted-foreground">Carregando…</p>
  }
  if (conta.isError) {
    return <p className="p-6">Não foi possível falar com o servidor. Recarregue a página.</p>
  }
  if (conta.data === null) {
    return <Navigate to={caminhoDoLogin(local.pathname + local.search)} replace />
  }
  return <Outlet />
}
