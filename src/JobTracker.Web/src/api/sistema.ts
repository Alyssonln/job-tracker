import { useQuery } from '@tanstack/react-query'
import { obterJson } from './cliente'

export type StatusDoSistema = { situacao: string }

export function useStatusDoSistema() {
  return useQuery({
    queryKey: ['sistema', 'status'],
    queryFn: ({ signal }) => obterJson<StatusDoSistema>('/api/sistema/status', signal),
  })
}
