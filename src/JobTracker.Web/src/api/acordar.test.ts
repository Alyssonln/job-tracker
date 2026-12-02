import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { ErroDaApi } from './cliente'
import { comRetentativas, criarMonitorDeDemora, FalhaDeRede, ServidorIndisponivel } from './acordar'

beforeEach(() => {
  vi.useFakeTimers()
})

afterEach(() => {
  vi.useRealTimers()
})

const erro503 = () => new ErroDaApi(503, undefined)
const erroDeRede = () => new FalhaDeRede(new TypeError('Failed to fetch'))

describe('criarMonitorDeDemora', () => {
  it('não avisa enquanto a requisição pendente tem menos de 3 segundos', () => {
    const aoMudar = vi.fn()
    const monitor = criarMonitorDeDemora(aoMudar)

    const terminar = monitor.comecar()
    vi.advanceTimersByTime(2_999)
    terminar()
    vi.advanceTimersByTime(10_000)

    expect(aoMudar).not.toHaveBeenCalled()
  })

  it('avisa quando uma requisição fica pendente por 3 segundos e para de avisar quando ela termina', () => {
    const aoMudar = vi.fn()
    const monitor = criarMonitorDeDemora(aoMudar)

    const terminar = monitor.comecar()
    vi.advanceTimersByTime(3_000)
    expect(aoMudar).toHaveBeenLastCalledWith(true)

    terminar()
    expect(aoMudar).toHaveBeenLastCalledWith(false)
  })

  it('continua avisando enquanto alguma requisição demorada estiver pendente', () => {
    const aoMudar = vi.fn()
    const monitor = criarMonitorDeDemora(aoMudar)

    const terminarPrimeira = monitor.comecar()
    vi.advanceTimersByTime(1_000)
    const terminarSegunda = monitor.comecar()
    vi.advanceTimersByTime(3_000)
    terminarPrimeira()

    expect(aoMudar).toHaveBeenLastCalledWith(true)
    terminarSegunda()
    expect(aoMudar).toHaveBeenLastCalledWith(false)
  })
})

describe('comRetentativas', () => {
  it('devolve a resposta sem esperar quando a primeira tentativa dá certo', async () => {
    const tentar = vi.fn().mockResolvedValue('ok')

    await expect(comRetentativas(tentar)).resolves.toBe('ok')
    expect(tentar).toHaveBeenCalledTimes(1)
  })

  it('retenta 408 como falha transitória', async () => {
    const tentar = vi.fn().mockRejectedValueOnce(new ErroDaApi(408, undefined)).mockResolvedValue('ok')

    const resultado = comRetentativas(tentar)
    await vi.advanceTimersByTimeAsync(1_000)

    await expect(resultado).resolves.toBe('ok')
    expect(tentar).toHaveBeenCalledTimes(2)
  })

  it('não retenta erro de programação (exceção que não veio da rede nem da Api)', async () => {
    const erro = new TypeError('x is not a function')
    const tentar = vi.fn().mockRejectedValue(erro)

    await expect(comRetentativas(tentar)).rejects.toBe(erro)
    expect(tentar).toHaveBeenCalledTimes(1)
  })

  it('retenta erros de rede e 5xx com espera crescente até dar certo', async () => {
    const tentar = vi
      .fn()
      .mockRejectedValueOnce(erroDeRede())
      .mockRejectedValueOnce(erro503())
      .mockRejectedValueOnce(erro503())
      .mockResolvedValue('ok')

    const resultado = comRetentativas(tentar)

    await vi.advanceTimersByTimeAsync(0)
    expect(tentar).toHaveBeenCalledTimes(1)
    await vi.advanceTimersByTimeAsync(999)
    expect(tentar).toHaveBeenCalledTimes(1)
    await vi.advanceTimersByTimeAsync(1)
    expect(tentar).toHaveBeenCalledTimes(2) // depois de 1 s
    await vi.advanceTimersByTimeAsync(1_999)
    expect(tentar).toHaveBeenCalledTimes(2)
    await vi.advanceTimersByTimeAsync(1)
    expect(tentar).toHaveBeenCalledTimes(3) // depois de mais 2 s
    await vi.advanceTimersByTimeAsync(4_000)
    expect(tentar).toHaveBeenCalledTimes(4) // depois de mais 4 s
    await expect(resultado).resolves.toBe('ok')
  })

  it.each([400, 401, 403, 404, 409, 422, 429])('não retenta resposta %i', async (status) => {
    const erro = new ErroDaApi(status, undefined)
    const tentar = vi.fn().mockRejectedValue(erro)

    await expect(comRetentativas(tentar)).rejects.toBe(erro)
    expect(tentar).toHaveBeenCalledTimes(1)
  })

  it('desiste depois de cerca de 90 segundos de falhas transitórias', async () => {
    const tentar = vi.fn().mockRejectedValue(erro503())
    let desistiu = false
    const resultado = comRetentativas(tentar).finally(() => {
      desistiu = true
    })
    const falha = expect(resultado).rejects.toBeInstanceOf(ServidorIndisponivel)

    await vi.advanceTimersByTimeAsync(89_999)
    expect(desistiu).toBe(false)
    // Espera crescente: tentativas em 0, 1, 3, 7, 15 s e depois a cada 15 s.
    expect(tentar).toHaveBeenCalledTimes(9)
    await vi.advanceTimersByTimeAsync(1)

    await falha
    expect(vi.getTimerCount()).toBe(0)
  })

  it('cancela a requisição que fica pendurada e desiste ao fim do prazo', async () => {
    let sinalDaTentativa: AbortSignal | undefined
    const tentar = vi.fn((signal: AbortSignal) => {
      sinalDaTentativa = signal
      return new Promise<never>((_, rejeitar) =>
        signal.addEventListener('abort', () => rejeitar(signal.reason), { once: true }),
      )
    })
    const resultado = comRetentativas(tentar)
    const falha = expect(resultado).rejects.toBeInstanceOf(ServidorIndisponivel)

    await vi.advanceTimersByTimeAsync(89_999)
    expect(sinalDaTentativa?.aborted).toBe(false)
    await vi.advanceTimersByTimeAsync(1)

    await falha
    expect(sinalDaTentativa?.aborted).toBe(true)
    expect(tentar).toHaveBeenCalledTimes(1)
  })

  it('para sem retentar quando quem pediu cancela', async () => {
    const quemPediu = new AbortController()
    const tentar = vi.fn().mockRejectedValue(erro503())
    const resultado = comRetentativas(tentar, quemPediu.signal)
    const falha = expect(resultado).rejects.not.toBeInstanceOf(ServidorIndisponivel)

    await vi.advanceTimersByTimeAsync(500)
    quemPediu.abort()

    await falha
    await vi.advanceTimersByTimeAsync(90_000)
    expect(tentar).toHaveBeenCalledTimes(1)
  })
})
