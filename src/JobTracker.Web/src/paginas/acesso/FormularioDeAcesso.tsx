import type { FormEvent, ReactNode } from 'react'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { MolduraDeAcesso } from './MolduraDeAcesso'

/** Formulário das telas públicas de acesso (entrar, cadastrar). */
export function FormularioDeAcesso({
  titulo,
  descricao,
  aoEnviar,
  children,
  rodape,
}: {
  titulo: string
  descricao: string
  aoEnviar: (dados: FormData) => void
  children: ReactNode
  rodape: ReactNode
}) {
  function enviar(evento: FormEvent<HTMLFormElement>) {
    evento.preventDefault()
    aoEnviar(new FormData(evento.currentTarget))
  }

  return (
    <MolduraDeAcesso titulo={titulo} descricao={descricao}>
      <form className="flex flex-col gap-4" onSubmit={enviar} noValidate>
        {children}
      </form>
      <div className="mt-4 text-center text-sm text-muted-foreground">{rodape}</div>
    </MolduraDeAcesso>
  )
}

export function Campo({
  nome,
  rotulo,
  tipo = 'text',
  autoComplete,
  erros,
  dica,
}: {
  nome: string
  rotulo: string
  tipo?: string
  autoComplete?: string
  erros?: string[]
  dica?: string
}) {
  const idDaMensagem = `${nome}-mensagem`
  const temErro = !!erros?.length
  return (
    <div className="flex flex-col gap-2">
      <Label htmlFor={nome}>{rotulo}</Label>
      <Input
        id={nome}
        name={nome}
        type={tipo}
        autoComplete={autoComplete}
        aria-invalid={temErro}
        aria-describedby={temErro || dica ? idDaMensagem : undefined}
      />
      {temErro ? (
        <p id={idDaMensagem} className="text-sm text-destructive">
          {erros.join(' ')}
        </p>
      ) : (
        dica && (
          <p id={idDaMensagem} className="text-sm text-muted-foreground">
            {dica}
          </p>
        )
      )}
    </div>
  )
}

/** Mensagem de erro geral do formulário (não ligada a um campo). */
export function AvisoDeErro({ children }: { children: ReactNode }) {
  return (
    <div role="alert" className="rounded-md border border-destructive/40 bg-destructive/5 p-3 text-sm text-destructive">
      {children}
    </div>
  )
}
