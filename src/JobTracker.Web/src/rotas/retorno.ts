export const ROTA_INICIAL = '/candidaturas'

/** Parâmetro de consulta com a página interna que a pessoa queria abrir antes do login. */
export const PARAMETRO_DE_RETORNO = 'voltarPara'

/**
 * Caminho para onde voltar depois de entrar. Só aceita caminhos internos do app
 * ("/algo"), para que um link malicioso não leve a pessoa a outro site.
 */
export function caminhoDeRetornoSeguro(valor: string | null | undefined): string {
  if (!valor || !valor.startsWith('/') || valor.startsWith('//') || valor.startsWith('/\\')) {
    return ROTA_INICIAL
  }
  return valor
}

export function caminhoDoLogin(retorno: string): string {
  return `/entrar?${new URLSearchParams({ [PARAMETRO_DE_RETORNO]: retorno })}`
}
