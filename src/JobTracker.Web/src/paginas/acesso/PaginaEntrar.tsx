import { Link, Navigate, useNavigate, useSearchParams } from 'react-router'
import { ErroDaApi } from '@/api/cliente'
import { useContaAtual, useEntrar } from '@/api/conta'
import { Button } from '@/components/ui/button'
import { caminhoDeRetornoSeguro, PARAMETRO_DE_RETORNO } from '@/rotas/retorno'
import { AvisoDeErro, Campo, FormularioDeAcesso } from './FormularioDeAcesso'

export function PaginaEntrar() {
  const [parametros] = useSearchParams()
  const retorno = caminhoDeRetornoSeguro(parametros.get(PARAMETRO_DE_RETORNO))
  const conta = useContaAtual()
  const entrar = useEntrar()
  const navegar = useNavigate()

  if (conta.data) {
    return <Navigate to={retorno} replace />
  }

  function aoEnviar(dados: FormData) {
    entrar.mutate(
      { email: String(dados.get('email') ?? ''), senha: String(dados.get('senha') ?? '') },
      { onSuccess: () => navegar(retorno, { replace: true }) },
    )
  }

  const erro = entrar.error
  return (
    <FormularioDeAcesso
      titulo="Entrar"
      descricao="Acesse suas candidaturas e seu plano de estudo."
      aoEnviar={aoEnviar}
      rodape={
        <>
          Ainda não tem conta?{' '}
          <Link className="underline" to={`/cadastrar?${parametros}`}>
            Cadastre-se
          </Link>
        </>
      }
    >
      {erro && (
        <AvisoDeErro>
          <p className="font-medium">{erro instanceof ErroDaApi ? erro.titulo : 'Não foi possível entrar. Tente novamente.'}</p>
          {erro instanceof ErroDaApi && erro.detalhe && <p>{erro.detalhe}</p>}
        </AvisoDeErro>
      )}
      <Campo nome="email" rotulo="E-mail" tipo="email" autoComplete="email" />
      <Campo nome="senha" rotulo="Senha" tipo="password" autoComplete="current-password" />
      <Link className="-mt-2 self-end text-sm underline" to="/esqueci-minha-senha">
        Esqueci minha senha
      </Link>
      <Button type="submit" disabled={entrar.isPending}>
        {entrar.isPending ? 'Entrando…' : 'Entrar'}
      </Button>
    </FormularioDeAcesso>
  )
}
