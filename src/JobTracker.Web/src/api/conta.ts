import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ErroDaApi, enviar, obterJson, renovarTokenAntiforgery } from './cliente'

export type ContaAtual = { nome: string; email: string; emailConfirmado: boolean }

export const chaveDaContaAtual = ['conta'] as const

/** Validade dos links enviados por e-mail (RegrasDaConta.ValidadeDosLinksPorEmail na Api). */
export const VALIDADE_DOS_LINKS_POR_EMAIL = '1 hora'

/** Conta da sessão atual; null quando não há sessão (a Api responde 401). */
export function useContaAtual() {
  return useQuery({
    queryKey: chaveDaContaAtual,
    queryFn: async ({ signal }) => {
      try {
        return await obterJson<ContaAtual>('/api/conta', signal)
      } catch (erro) {
        if (erro instanceof ErroDaApi && erro.status === 401) return null
        throw erro
      }
    },
    staleTime: Infinity,
  })
}

/** Depois de entrar, cadastrar ou sair: novo token antiforgery e conta recarregada. */
function useAoMudarDeSessao() {
  const queryClient = useQueryClient()
  return async () => {
    await renovarTokenAntiforgery()
    await queryClient.invalidateQueries({ queryKey: chaveDaContaAtual })
  }
}

export function useEntrar() {
  const aoMudarDeSessao = useAoMudarDeSessao()
  return useMutation({
    mutationFn: (dados: { email: string; senha: string }) => enviar('POST', '/api/conta/entrar', dados),
    onSuccess: aoMudarDeSessao,
  })
}

export function useCadastrar() {
  const aoMudarDeSessao = useAoMudarDeSessao()
  return useMutation({
    mutationFn: (dados: { nome: string; email: string; senha: string }) =>
      enviar('POST', '/api/conta/cadastrar', dados),
    onSuccess: aoMudarDeSessao,
  })
}

export function useSair() {
  const queryClient = useQueryClient()
  const aoMudarDeSessao = useAoMudarDeSessao()
  return useMutation({
    mutationFn: () => enviar('POST', '/api/conta/sair'),
    onSuccess: async () => {
      // Esquece tudo o que era da pessoa antes de recarregar a conta (agora sem sessão).
      queryClient.removeQueries()
      await aoMudarDeSessao()
    },
  })
}

/** Confirma o e-mail com o usuário e o token do link; vale com ou sem sessão. */
export function useConfirmarEmail() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (dados: { usuario: string; token: string }) => enviar('POST', '/api/conta/confirmar-email', dados),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: chaveDaContaAtual }),
  })
}

/** Envia um novo link de confirmação para o e-mail da conta da sessão. */
export function useReenviarConfirmacao() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: () => enviar('POST', '/api/conta/reenviar-confirmacao'),
    onError: async (erro) => {
      // 409: o e-mail já foi confirmado (talvez em outro navegador); a conta em cache está velha.
      if (erro instanceof ErroDaApi && erro.status === 409) {
        await queryClient.invalidateQueries({ queryKey: chaveDaContaAtual })
      }
    },
  })
}

/** Pede o link de redefinição de senha; a resposta é a mesma exista ou não a conta. */
export function useSolicitarRecuperacaoDeSenha() {
  return useMutation({
    mutationFn: (dados: { email: string }) => enviar('POST', '/api/conta/recuperar-senha', dados),
  })
}

/** Redefine a senha com o link do e-mail; a Api já abre a sessão neste navegador. */
export function useRedefinirSenha() {
  const aoMudarDeSessao = useAoMudarDeSessao()
  return useMutation({
    mutationFn: (dados: { usuario: string; token: string; novaSenha: string }) =>
      enviar('POST', '/api/conta/redefinir-senha', dados),
    onSuccess: aoMudarDeSessao,
  })
}
