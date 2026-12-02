import { ErroDaApi } from './cliente'

/**
 * Política de "servidor acordando". No plano gratuito do Azure, o servidor e o banco dormem sem
 * uso e levam até cerca de um minuto para acordar: a interface avisa quando uma requisição demora
 * e retenta sozinha as falhas transitórias, em vez de mostrar erro.
 */

/** Requisição pendente por mais que isso mostra "Acordando o servidor…". */
const AVISO_DE_DEMORA_APOS_MS = 3_000

/** Tempo total de retentativas antes de desistir e oferecer "Tentar de novo". */
const PRAZO_PARA_ACORDAR_MS = 90_000

const PRIMEIRA_ESPERA_MS = 1_000
const ESPERA_MAXIMA_MS = 15_000

/** O servidor não respondeu dentro do prazo. */
export class ServidorIndisponivel extends Error {
  constructor() {
    super('O servidor não respondeu a tempo.')
    this.name = 'ServidorIndisponivel'
  }
}

/** A requisição nem chegou a ter resposta (sem conexão, servidor fora do ar). */
export class FalhaDeRede extends Error {
  constructor(causa: unknown) {
    super('Não foi possível conectar ao servidor.', { cause: causa })
    this.name = 'FalhaDeRede'
  }
}

/** Falhas de rede, 408 e 5xx; as demais respostas 4xx não melhoram com nova tentativa. */
function ehFalhaTransitoria(erro: unknown): boolean {
  return erro instanceof FalhaDeRede || (erro instanceof ErroDaApi && (erro.status === 408 || erro.status >= 500))
}

/** Espera crescente antes de cada nova tentativa: 1, 2, 4, 8 e depois 15 s. */
function esperaAntesDaTentativa(falhas: number): number {
  return Math.min(PRIMEIRA_ESPERA_MS * 2 ** (falhas - 1), ESPERA_MAXIMA_MS)
}

/**
 * Executa `tentar`, retentando falhas transitórias com espera crescente até o prazo. Esgotado o
 * prazo, cancela a tentativa em andamento e lança {@link ServidorIndisponivel}. Só para operações
 * que podem ser repetidas sem efeito colateral (leituras).
 */
export async function comRetentativas<T>(tentar: (signal: AbortSignal) => Promise<T>, signal?: AbortSignal): Promise<T> {
  signal?.throwIfAborted()

  const controle = new AbortController()
  const cancelarPorFora = () => controle.abort(signal?.reason)
  signal?.addEventListener('abort', cancelarPorFora, { once: true })

  let prazoEsgotado = false
  const prazo = setTimeout(() => {
    prazoEsgotado = true
    controle.abort(new ServidorIndisponivel())
  }, PRAZO_PARA_ACORDAR_MS)

  try {
    for (let falhas = 1; ; falhas++) {
      try {
        return await tentar(controle.signal)
      } catch (erro) {
        if (controle.signal.aborted || !ehFalhaTransitoria(erro)) throw erro
      }
      await esperar(esperaAntesDaTentativa(falhas), controle.signal)
    }
  } catch (erro) {
    throw prazoEsgotado ? new ServidorIndisponivel() : erro
  } finally {
    clearTimeout(prazo)
    signal?.removeEventListener('abort', cancelarPorFora)
  }
}

function esperar(ms: number, signal: AbortSignal): Promise<void> {
  return new Promise((resolver, rejeitar) => {
    const aoCancelar = () => {
      clearTimeout(temporizador)
      rejeitar(signal.reason)
    }
    const temporizador = setTimeout(() => {
      signal.removeEventListener('abort', aoCancelar)
      resolver()
    }, ms)
    signal.addEventListener('abort', aoCancelar, { once: true })
  })
}

/**
 * Acompanha as requisições pendentes e avisa (`aoMudar(true)`) quando alguma passa de
 * {@link AVISO_DE_DEMORA_APOS_MS}; avisa `false` quando nenhuma demorada continua pendente.
 */
export function criarMonitorDeDemora(aoMudar: (demorando: boolean) => void) {
  let demoradas = 0
  let avisando = false

  const atualizar = () => {
    if (demoradas > 0 !== avisando) {
      avisando = demoradas > 0
      aoMudar(avisando)
    }
  }

  return {
    /** Marca o início de uma requisição; devolve a função que marca o fim. */
    comecar(): () => void {
      let demorada = false
      let terminou = false
      const temporizador = setTimeout(() => {
        demorada = true
        demoradas++
        atualizar()
      }, AVISO_DE_DEMORA_APOS_MS)

      return () => {
        if (terminou) return
        terminou = true
        clearTimeout(temporizador)
        if (demorada) {
          demoradas--
          atualizar()
        }
      }
    },
  }
}
