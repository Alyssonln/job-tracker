import { Button } from '@/components/ui/button'

/** Esgotado o prazo de retentativas: explica e deixa a pessoa recomeçar o ciclo. */
export function ServidorSemResposta({ tentando, aoTentarDeNovo }: { tentando: boolean; aoTentarDeNovo: () => void }) {
  return (
    <div role="alert" className="mx-auto flex max-w-md flex-col items-start gap-3 p-6">
      <h1 className="text-lg font-semibold">Não foi possível falar com o servidor.</h1>
      <p className="text-muted-foreground">Ele pode estar fora do ar ou demorando mais que o normal para acordar.</p>
      <Button onClick={aoTentarDeNovo} disabled={tentando}>
        {tentando ? 'Tentando…' : 'Tentar de novo'}
      </Button>
    </div>
  )
}
