/** Faz um GET na Api (mesma origem) e devolve o JSON; lança erro em respostas não 2xx. */
export async function obterJson<T>(caminho: string, signal?: AbortSignal): Promise<T> {
  const resposta = await fetch(caminho, { headers: { Accept: 'application/json' }, signal })
  if (!resposta.ok) {
    throw new Error(`Falha ao chamar ${caminho}: HTTP ${resposta.status}`)
  }
  return (await resposta.json()) as T
}
