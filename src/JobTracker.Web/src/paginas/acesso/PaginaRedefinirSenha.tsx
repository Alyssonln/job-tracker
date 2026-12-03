import { Link, useNavigate, useSearchParams } from 'react-router'
import { ErroDaApi } from '@/api/cliente'
import { useRedefinirSenha, VALIDADE_DOS_LINKS_POR_EMAIL } from '@/api/conta'
import { Button } from '@/components/ui/button'
import { ROTA_INICIAL } from '@/rotas/retorno'
import { AvisoDeErro, Campo, FormularioDeAcesso } from './FormularioDeAcesso'
import { MolduraDeAcesso } from './MolduraDeAcesso'

/** Destino do link de recuperação: cria a nova senha e entra no app. */
export function PaginaRedefinirSenha() {
  const [parametros] = useSearchParams()
  const usuario = parametros.get('usuario') ?? ''
  const token = parametros.get('token') ?? ''
  const redefinir = useRedefinirSenha()
  const navegar = useNavigate()

  const erro = redefinir.error instanceof ErroDaApi ? redefinir.error : undefined
  const errosPorCampo = erro?.erros ?? {}
  const temErroDeCampo = Object.keys(errosPorCampo).length > 0
  // 400 sem erro na nova senha: o link foi recusado (expirado, já usado ou adulterado).
  const linkRecusado = erro?.status === 400 && !errosPorCampo.novaSenha

  if (usuario === '' || token === '' || linkRecusado) {
    return <LinkInvalido mensagem={linkRecusado ? erro.titulo : undefined} />
  }

  function aoEnviar(dados: FormData) {
    redefinir.mutate(
      { usuario, token, novaSenha: String(dados.get('novaSenha') ?? '') },
      { onSuccess: () => navegar(ROTA_INICIAL, { replace: true }) },
    )
  }

  return (
    <FormularioDeAcesso
      titulo="Redefinir senha"
      descricao="Crie uma nova senha. Ao salvar, você entra no app e as sessões em outros aparelhos são encerradas."
      aoEnviar={aoEnviar}
      rodape={
        <Link className="underline" to="/entrar">
          Voltar para entrar
        </Link>
      }
    >
      {redefinir.isError && !temErroDeCampo && !linkRecusado && (
        <AvisoDeErro>
          <p className="font-medium">{erro?.titulo ?? 'Não foi possível redefinir a senha. Tente novamente.'}</p>
          {erro?.detalhe && <p>{erro.detalhe}</p>}
        </AvisoDeErro>
      )}
      <Campo
        nome="novaSenha"
        rotulo="Nova senha"
        tipo="password"
        autoComplete="new-password"
        erros={errosPorCampo.novaSenha}
        dica="Pelo menos 8 caracteres. Uma frase longa é fácil de lembrar e segura."
      />
      <Button type="submit" disabled={redefinir.isPending}>
        {redefinir.isPending ? 'Salvando…' : 'Salvar nova senha'}
      </Button>
    </FormularioDeAcesso>
  )
}

function LinkInvalido({ mensagem }: { mensagem?: string }) {
  return (
    <MolduraDeAcesso titulo="Link inválido">
      <div className="flex flex-col gap-4 text-sm">
        <p>
          {mensagem ?? 'Este link de redefinição está incompleto.'} Cada link vale por {VALIDADE_DOS_LINKS_POR_EMAIL} e
          só pode ser usado uma vez.
        </p>
        <Button asChild>
          <Link to="/esqueci-minha-senha">Pedir outro link</Link>
        </Button>
      </div>
    </MolduraDeAcesso>
  )
}
