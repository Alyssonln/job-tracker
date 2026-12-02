import type { ReactNode } from 'react'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { produto } from '@/config/produto'

/** Moldura das telas públicas: nome do produto e um cartão centralizado. */
export function MolduraDeAcesso({
  titulo,
  descricao,
  children,
}: {
  titulo: string
  descricao?: string
  children: ReactNode
}) {
  return (
    <main className="flex min-h-svh items-center justify-center bg-muted p-4">
      <div className="w-full max-w-sm">
        <p className="mb-4 text-center text-xl font-semibold">{produto.nome}</p>
        <Card>
          <CardHeader>
            <CardTitle>
              <h1 className="text-xl">{titulo}</h1>
            </CardTitle>
            {descricao && <CardDescription>{descricao}</CardDescription>}
          </CardHeader>
          <CardContent>{children}</CardContent>
        </Card>
      </div>
    </main>
  )
}
