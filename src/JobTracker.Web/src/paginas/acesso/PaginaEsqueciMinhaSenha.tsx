import { useState } from 'react'
import { Link } from 'react-router'
import { ErroDaApi } from '@/api/cliente'
import { useSolicitarRecuperacaoDeSenha, VALIDADE_DOS_LINKS_POR_EMAIL } from '@/api/conta'
import { Button } from '@/components/ui/button'
import { AvisoDeErro, Campo, FormularioDeAcesso } from './FormularioDeAcesso'
import { MolduraDeAcesso } from './MolduraDeAcesso'

/** Pede o link de redefinição de senha. A resposta não revela se o e-mail tem conta. */
export function PaginaEsqueciMinhaSenha() {
  const solicitar = useSolicitarRecuperacaoDeSenha()
  const [email, setEmail] = useState('')

  if (solicitar.isSuccess) {
    return (
      <MolduraDeAcesso titulo="Verifique seu e-mail">
        <div className="flex flex-col gap-4 text-sm">
          <p>
            Se houver uma conta com o e-mail confirmado <strong className="wrap-break-word">{email}</strong>, enviamos um link
            para redefinir a senha. Ele vale por {VALIDADE_DOS_LINKS_POR_EMAIL}.
          </p>
          <p className="text-muted-foreground">
            Não chegou? Confira a caixa de spam. O link só é enviado para e-mails confirmados.
          </p>
          <Button asChild>
            <Link to="/entrar">Voltar para entrar</Link>
          </Button>
        </div>
      </MolduraDeAcesso>
    )
  }

  function aoEnviar(dados: FormData) {
    const informado = String(dados.get('email') ?? '')
    setEmail(informado.trim())
    solicitar.mutate({ email: informado })
  }

  const erro = solicitar.error
  const errosPorCampo = erro instanceof ErroDaApi ? erro.erros : {}
  const temErroDeCampo = Object.keys(errosPorCampo).length > 0

  return (
    <FormularioDeAcesso
      titulo="Esqueci minha senha"
      descricao="Informe o e-mail da sua conta e enviaremos um link para criar uma nova senha."
      aoEnviar={aoEnviar}
      rodape={
        <>
          Lembrou a senha?{' '}
          <Link className="underline" to="/entrar">
            Entrar
          </Link>
        </>
      }
    >
      {erro && !temErroDeCampo && (
        <AvisoDeErro>
          <p className="font-medium">{erro instanceof ErroDaApi ? erro.titulo : 'Não foi possível enviar o pedido. Tente novamente.'}</p>
          {erro instanceof ErroDaApi && erro.detalhe && <p>{erro.detalhe}</p>}
        </AvisoDeErro>
      )}
      <Campo nome="email" rotulo="E-mail" tipo="email" autoComplete="email" erros={errosPorCampo.email} />
      <Button type="submit" disabled={solicitar.isPending}>
        {solicitar.isPending ? 'Enviando…' : 'Enviar link'}
      </Button>
    </FormularioDeAcesso>
  )
}
