import { describe, expect, it } from 'vitest'
import { caminhoDeRetornoSeguro, caminhoDoLogin, ROTA_INICIAL } from './retorno'

describe('caminhoDeRetornoSeguro', () => {
  it('volta para a página interna pedida, com a busca', () => {
    expect(caminhoDeRetornoSeguro('/minha-trilha?aba=2')).toBe('/minha-trilha?aba=2')
  })

  it.each([null, '', 'https://site-malicioso.com', '//site-malicioso.com', '/\\site-malicioso.com', 'candidaturas'])(
    'cai em Candidaturas quando o retorno não é um caminho interno (%s)',
    (valor) => {
      expect(caminhoDeRetornoSeguro(valor)).toBe(ROTA_INICIAL)
    },
  )
})

describe('caminhoDoLogin', () => {
  it('leva ao login guardando a página pedida', () => {
    const url = new URL(caminhoDoLogin('/painel?periodo=30'), 'https://app')
    expect(url.pathname).toBe('/entrar')
    expect(caminhoDeRetornoSeguro(url.searchParams.get('voltarPara'))).toBe('/painel?periodo=30')
  })
})
