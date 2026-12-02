import { ErroDaApi } from '@/api/cliente'
import { useReenviarConfirmacao, VALIDADE_DOS_LINKS_POR_EMAIL } from '@/api/conta'
import { Button } from '@/components/ui/button'

/** Botão "Reenviar confirmação" com o resultado logo ao lado. */
export function ReenviarConfirmacao({ email }: { email: string }) {
  const reenviar = useReenviarConfirmacao()
  const erro = reenviar.error

  return (
    <div className="flex flex-wrap items-center gap-x-3 gap-y-1">
      <Button
        type="button"
        variant="outline"
        size="sm"
        onClick={() => reenviar.mutate()}
        disabled={reenviar.isPending}
      >
        {reenviar.isPending ? 'Enviando…' : 'Reenviar confirmação'}
      </Button>
      <p role="status" className="text-sm text-muted-foreground">
        {reenviar.isSuccess && `Enviamos um novo link para ${email}. Ele vale por ${VALIDADE_DOS_LINKS_POR_EMAIL}.`}
        {erro && (erro instanceof ErroDaApi && erro.status === 409
          ? erro.titulo
          : 'Não foi possível reenviar agora. Tente novamente.')}
      </p>
    </div>
  )
}
