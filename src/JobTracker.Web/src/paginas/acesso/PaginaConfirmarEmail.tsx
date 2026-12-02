import { useEffect, useRef } from 'react'
import { Link, useSearchParams } from 'react-router'
import { ErroDaApi } from '@/api/cliente'
import { useConfirmarEmail, useContaAtual, VALIDADE_DOS_LINKS_POR_EMAIL } from '@/api/conta'
import { Button } from '@/components/ui/button'
import { caminhoDoLogin, ROTA_INICIAL } from '@/rotas/retorno'
import { AvisoDeErro } from './FormularioDeAcesso'
import { MolduraDeAcesso } from './MolduraDeAcesso'
import { ReenviarConfirmacao } from './ReenviarConfirmacao'

/** Destino do link enviado por e-mail: confirma assim que abre, com ou sem sessão. */
export function PaginaConfirmarEmail() {
  const [parametros] = useSearchParams()
  const usuario = parametros.get('usuario') ?? ''
  const token = parametros.get('token') ?? ''
  const linkCompleto = usuario !== '' && token !== ''

  const confirmar = useConfirmarEmail()
  const { mutate } = confirmar
  const jaEnviado = useRef(false)

  useEffect(() => {
    // Uma tentativa só, mesmo com o efeito executado duas vezes em desenvolvimento.
    if (!linkCompleto || jaEnviado.current) return
    jaEnviado.current = true
    mutate({ usuario, token })
  }, [linkCompleto, mutate, usuario, token])

  if (confirmar.isSuccess) {
    return (
      <MolduraDeAcesso titulo="E-mail confirmado!" descricao="Se um dia esquecer a senha, poderá recuperá-la por este e-mail.">
        <Button asChild className="w-full">
          <Link to={ROTA_INICIAL}>Ir para o app</Link>
        </Button>
      </MolduraDeAcesso>
    )
  }

  const erro = confirmar.error
  const linkInvalido = !linkCompleto || (erro instanceof ErroDaApi && erro.status === 400)
  if (linkInvalido) {
    return <LinkInvalido mensagem={erro instanceof ErroDaApi ? erro.titulo : undefined} />
  }

  if (erro) {
    return (
      <MolduraDeAcesso titulo="Confirmar e-mail">
        <div className="flex flex-col gap-4">
          <AvisoDeErro>Não foi possível confirmar seu e-mail agora.</AvisoDeErro>
          <Button type="button" onClick={() => mutate({ usuario, token })}>
            Tentar de novo
          </Button>
        </div>
      </MolduraDeAcesso>
    )
  }

  return (
    <MolduraDeAcesso titulo="Confirmar e-mail">
      <p role="status" className="text-sm text-muted-foreground">
        Confirmando seu e-mail…
      </p>
    </MolduraDeAcesso>
  )
}

function LinkInvalido({ mensagem }: { mensagem?: string }) {
  const conta = useContaAtual()

  return (
    <MolduraDeAcesso titulo="Link expirado ou inválido">
      <div className="flex flex-col gap-4 text-sm">
        <p>{mensagem ?? 'Este link de confirmação está incompleto.'} Os links valem por {VALIDADE_DOS_LINKS_POR_EMAIL} e você pode pedir outro.</p>
        {conta.data ? (
          conta.data.emailConfirmado ? (
            <>
              <p>Seu e-mail já está confirmado.</p>
              <Button asChild>
                <Link to={ROTA_INICIAL}>Ir para o app</Link>
              </Button>
            </>
          ) : (
            <ReenviarConfirmacao email={conta.data.email} />
          )
        ) : (
          <p>
            <Link className="underline" to={caminhoDoLogin(ROTA_INICIAL)}>
              Entre na sua conta
            </Link>{' '}
            e use “Reenviar confirmação” no aviso do topo para receber um novo link.
          </p>
        )}
      </div>
    </MolduraDeAcesso>
  )
}
