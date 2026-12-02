import { useContaAtual } from '@/api/conta'
import { ReenviarConfirmacao } from '@/paginas/acesso/ReenviarConfirmacao'

/** Aviso discreto no topo do app enquanto o e-mail não for confirmado; não bloqueia nada. */
export function AvisoDeEmailNaoConfirmado() {
  const conta = useContaAtual()
  if (!conta.data || conta.data.emailConfirmado) return null

  return (
    <aside
      aria-label="E-mail não confirmado"
      className="flex flex-col gap-2 border-b bg-muted/40 px-4 py-3 text-sm md:flex-row md:items-center md:justify-between md:px-6"
    >
      <p className="text-muted-foreground">
        Confirme seu e-mail ({conta.data.email}) pelo link que enviamos. Só e-mails confirmados podem recuperar a senha.
      </p>
      <ReenviarConfirmacao email={conta.data.email} />
    </aside>
  )
}
