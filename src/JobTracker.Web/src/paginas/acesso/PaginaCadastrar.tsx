import { Link, Navigate, useNavigate, useSearchParams } from 'react-router'
import { ErroDaApi } from '@/api/cliente'
import { useCadastrar, useContaAtual } from '@/api/conta'
import { Button } from '@/components/ui/button'
import { caminhoDeRetornoSeguro, PARAMETRO_DE_RETORNO } from '@/rotas/retorno'
import { AvisoDeErro, Campo, FormularioDeAcesso } from './FormularioDeAcesso'

export function PaginaCadastrar() {
  const [parametros] = useSearchParams()
  const retorno = caminhoDeRetornoSeguro(parametros.get(PARAMETRO_DE_RETORNO))
  const conta = useContaAtual()
  const cadastrar = useCadastrar()
  const navegar = useNavigate()

  if (conta.data) {
    return <Navigate to={retorno} replace />
  }

  function aoEnviar(dados: FormData) {
    cadastrar.mutate(
      {
        nome: String(dados.get('nome') ?? ''),
        email: String(dados.get('email') ?? ''),
        senha: String(dados.get('senha') ?? ''),
      },
      { onSuccess: () => navegar(retorno, { replace: true }) },
    )
  }

  const erro = cadastrar.error instanceof ErroDaApi ? cadastrar.error : undefined
  const errosPorCampo = erro?.erros ?? {}
  const emailJaCadastrado = erro?.status === 409
  const temErroDeCampo = Object.keys(errosPorCampo).length > 0

  return (
    <FormularioDeAcesso
      titulo="Criar conta"
      descricao="Organize suas candidaturas e monte seu plano de estudo."
      aoEnviar={aoEnviar}
      rodape={
        <>
          Já tem conta?{' '}
          <Link className="underline" to={`/entrar?${parametros}`}>
            Entrar
          </Link>
        </>
      }
    >
      {emailJaCadastrado && (
        <AvisoDeErro>
          <p className="font-medium">{erro.titulo}</p>
          <p>
            <Link className="underline" to={`/entrar?${parametros}`}>
              Entrar com este e-mail
            </Link>
          </p>
        </AvisoDeErro>
      )}
      {cadastrar.isError && !emailJaCadastrado && !temErroDeCampo && (
        <AvisoDeErro>
          <p className="font-medium">{erro?.titulo ?? 'Não foi possível criar a conta. Tente novamente.'}</p>
          {erro?.detalhe && <p>{erro.detalhe}</p>}
        </AvisoDeErro>
      )}

      <Campo nome="nome" rotulo="Nome" autoComplete="name" erros={errosPorCampo.nome} />
      <Campo nome="email" rotulo="E-mail" tipo="email" autoComplete="email" erros={errosPorCampo.email} />
      <Campo
        nome="senha"
        rotulo="Senha"
        tipo="password"
        autoComplete="new-password"
        erros={errosPorCampo.senha}
        dica="Pelo menos 8 caracteres. Uma frase longa é fácil de lembrar e segura."
      />
      <p className="text-sm text-muted-foreground">
        Ao criar a conta, você concorda com os{' '}
        <Link className="underline" to="/termos-de-uso">
          termos de uso
        </Link>{' '}
        e a{' '}
        <Link className="underline" to="/politica-de-privacidade">
          política de privacidade
        </Link>
        .
      </p>
      <Button type="submit" disabled={cadastrar.isPending}>
        {cadastrar.isPending ? 'Criando conta…' : 'Criar conta'}
      </Button>
    </FormularioDeAcesso>
  )
}
