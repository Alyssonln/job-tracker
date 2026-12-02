import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { ErroDaApi, enviar, obterJson, renovarTokenAntiforgery } from './cliente'

export type ContaAtual = { nome: string; email: string; emailConfirmado: boolean }

export const chaveDaContaAtual = ['conta'] as const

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
