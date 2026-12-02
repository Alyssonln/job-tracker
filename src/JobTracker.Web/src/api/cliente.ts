import { comRetentativas, FalhaDeRede } from './acordar'
import { monitorDeDemora } from './servidorAcordando'

/** Erro devolvido pela Api em Problem Details (mensagens em pt-BR). */
export class ErroDaApi extends Error {
  readonly status: number
  readonly titulo: string
  readonly detalhe?: string
  /** Erros de validação por campo (camelCase), quando houver. */
  readonly erros: Record<string, string[]>

  constructor(status: number, problema: Problema | undefined) {
    const titulo = problema?.title ?? 'Algo deu errado. Tente novamente.'
    super(titulo)
    this.name = 'ErroDaApi'
    this.status = status
    this.titulo = titulo
    this.detalhe = problema?.detail
    this.erros = problema?.errors ?? {}
  }
}

type Problema = { title?: string; detail?: string; errors?: Record<string, string[]> }

const CABECALHO_ANTIFORGERY = 'X-XSRF-TOKEN'

let tokenAntiforgery: Promise<string> | undefined

/**
 * Pede um novo token antiforgery. O token é ligado à identidade, então deve ser
 * renovado depois de entrar, cadastrar ou sair.
 */
export function renovarTokenAntiforgery(): Promise<string> {
  tokenAntiforgery = obterJson<{ token: string }>('/api/antiforgery').then((r) => r.token)
  tokenAntiforgery.catch(() => {
    tokenAntiforgery = undefined
  })
  return tokenAntiforgery
}

/**
 * Faz um GET na Api (mesma origem) e devolve o JSON; lança ErroDaApi em respostas não 2xx.
 * Falhas transitórias (servidor ou banco acordando) são retentadas até o prazo da política.
 */
export async function obterJson<T>(caminho: string, signal?: AbortSignal): Promise<T> {
  return comAvisoDeDemora(() =>
    comRetentativas(async (signalDaTentativa) => {
      const resposta = await fetch(caminho, { headers: { Accept: 'application/json' }, signal: signalDaTentativa }).catch(
        (erro: unknown) => {
          // fetch rejeita com TypeError quando não há resposta; cancelamentos seguem como estão.
          throw erro instanceof TypeError ? new FalhaDeRede(erro) : erro
        },
      )
      return lerResposta<T>(resposta)
    }, signal),
  )
}

/**
 * Envia uma requisição que altera estado, com o token antiforgery no cabeçalho. Não é retentada
 * sozinha (o servidor pode já ter recebido o envio); só liga o aviso de demora.
 */
export async function enviar<T = void>(metodo: 'POST' | 'PUT' | 'PATCH' | 'DELETE', caminho: string, corpo?: unknown): Promise<T> {
  const token = await (tokenAntiforgery ?? renovarTokenAntiforgery())
  return comAvisoDeDemora(async () => {
    const resposta = await fetch(caminho, {
      method: metodo,
      headers: {
        Accept: 'application/json',
        'Content-Type': 'application/json',
        [CABECALHO_ANTIFORGERY]: token,
      },
      body: corpo === undefined ? undefined : JSON.stringify(corpo),
    })
    return lerResposta<T>(resposta)
  })
}

/** Liga o aviso "Acordando o servidor…" se a requisição demorar. */
async function comAvisoDeDemora<T>(requisicao: () => Promise<T>): Promise<T> {
  const terminar = monitorDeDemora.comecar()
  try {
    return await requisicao()
  } finally {
    terminar()
  }
}

async function lerResposta<T>(resposta: Response): Promise<T> {
  if (!resposta.ok) {
    if (resposta.status === 401) {
      // Sem sessão (expirou ou foi encerrada): o token antiforgery era da identidade antiga.
      tokenAntiforgery = undefined
    }
    const problema = (await resposta.json().catch(() => undefined)) as Problema | undefined
    throw new ErroDaApi(resposta.status, problema)
  }
  if (resposta.status === 204 || resposta.headers.get('Content-Length') === '0') {
    return undefined as T
  }
  const texto = await resposta.text()
  return (texto ? JSON.parse(texto) : undefined) as T
}
