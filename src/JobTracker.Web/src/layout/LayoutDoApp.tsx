import { useState } from 'react'
import { BarChart3, Brain, ClipboardList, Compass, LogOut, Menu, UserRound } from 'lucide-react'
import { NavLink, Outlet, useNavigate } from 'react-router'
import { useContaAtual, useSair } from '@/api/conta'
import { Button } from '@/components/ui/button'
import { Sheet, SheetContent, SheetDescription, SheetTitle } from '@/components/ui/sheet'
import { produto } from '@/config/produto'
import { cn } from '@/lib/utils'
import { AvisoDeEmailNaoConfirmado } from './AvisoDeEmailNaoConfirmado'

const secoes = [
  { para: '/candidaturas', rotulo: 'Candidaturas', Icone: ClipboardList },
  { para: '/minha-trilha', rotulo: 'Minha trilha', Icone: Compass },
  { para: '/repertorio', rotulo: 'Repertório', Icone: Brain },
  { para: '/painel', rotulo: 'Painel', Icone: BarChart3 },
] as const

/** Layout da Variante A: barra lateral fixa; em telas estreitas, vira uma gaveta. */
export function LayoutDoApp() {
  const [menuAberto, setMenuAberto] = useState(false)

  return (
    <div className="min-h-svh md:grid md:grid-cols-[15rem_1fr]">
      <aside className="hidden border-r bg-muted/40 md:sticky md:top-0 md:flex md:h-svh md:flex-col">
        <BarraLateral />
      </aside>

      <header className="flex items-center gap-2 border-b px-4 py-2 md:hidden">
        <Button variant="ghost" size="icon" aria-label="Abrir menu" onClick={() => setMenuAberto(true)}>
          <Menu />
        </Button>
        <span className="font-semibold">{produto.nome}</span>
      </header>
      <Sheet open={menuAberto} onOpenChange={setMenuAberto}>
        <SheetContent side="left" className="w-64 gap-0 p-0">
          <SheetTitle className="sr-only">Menu</SheetTitle>
          <SheetDescription className="sr-only">Seções do {produto.nome}</SheetDescription>
          <BarraLateral aoNavegar={() => setMenuAberto(false)} />
        </SheetContent>
      </Sheet>

      <main className="min-w-0">
        <AvisoDeEmailNaoConfirmado />
        <Outlet />
      </main>
    </div>
  )
}

function BarraLateral({ aoNavegar }: { aoNavegar?: () => void }) {
  const conta = useContaAtual()
  const sair = useSair()
  const navegar = useNavigate()

  async function aoSair() {
    await sair.mutateAsync()
    aoNavegar?.()
    navegar('/entrar', { replace: true })
  }

  return (
    <div className="flex h-full flex-col">
      <div className="px-5 py-4 text-lg font-semibold">{produto.nome}</div>
      <nav className="flex flex-col gap-1 px-3" aria-label="Seções">
        {secoes.map(({ para, rotulo, Icone }) => (
          <NavLink key={para} to={para} onClick={aoNavegar} className={({ isActive }) => classeDoItem(isActive)}>
            <Icone className="size-4" aria-hidden />
            {rotulo}
          </NavLink>
        ))}
      </nav>

      <div className="mt-auto border-t px-3 py-3">
        <p className="truncate px-2 pb-2 text-sm font-medium" title={conta.data?.email}>
          {conta.data?.nome}
        </p>
        <NavLink to="/meu-perfil" onClick={aoNavegar} className={({ isActive }) => classeDoItem(isActive)}>
          <UserRound className="size-4" aria-hidden />
          Meu perfil
        </NavLink>
        <button type="button" className={classeDoItem(false)} onClick={aoSair} disabled={sair.isPending}>
          <LogOut className="size-4" aria-hidden />
          Sair
        </button>
      </div>
    </div>
  )
}

function classeDoItem(ativo: boolean) {
  return cn(
    'flex w-full items-center gap-2 rounded-md px-2 py-2 text-sm hover:bg-accent hover:text-accent-foreground',
    ativo && 'bg-accent font-medium text-accent-foreground',
  )
}
