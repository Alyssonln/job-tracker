import { useSyncExternalStore } from 'react'
import { criarMonitorDeDemora } from './acordar'

let acordando = false
const ouvintes = new Set<() => void>()

/** Monitor único das requisições à Api: liga o aviso "Acordando o servidor…". */
export const monitorDeDemora = criarMonitorDeDemora((demorando) => {
  acordando = demorando
  ouvintes.forEach((ouvinte) => ouvinte())
})

function assinar(ouvinte: () => void) {
  ouvintes.add(ouvinte)
  return () => ouvintes.delete(ouvinte)
}

/** true enquanto alguma requisição à Api está demorando (servidor ou banco acordando). */
export function useServidorAcordando(): boolean {
  return useSyncExternalStore(assinar, () => acordando)
}
