import { useStatusDoSistema } from '@/api/sistema'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { produto } from '@/config/produto'

/** Página provisória: mostra que o SPA está no ar e conversando com a Api. */
export function PaginaInicial() {
  const status = useStatusDoSistema()

  return (
    <main className="flex min-h-svh items-center justify-center bg-muted p-6">
      <Card className="w-full max-w-sm">
        <CardHeader>
          <CardTitle>
            <h1 className="text-2xl">{produto.nome}</h1>
          </CardTitle>
          <CardDescription>Em construção.</CardDescription>
        </CardHeader>
        <CardContent>
          <p role="status">{textoDoStatus(status)}</p>
        </CardContent>
      </Card>
    </main>
  )
}

function textoDoStatus(status: ReturnType<typeof useStatusDoSistema>) {
  if (status.isPending) return 'Verificando o servidor…'
  if (status.isError) return 'Não foi possível falar com o servidor.'
  return status.data.situacao === 'no-ar' ? 'Servidor no ar.' : `Servidor: ${status.data.situacao}`
}
