import type { ReactNode } from 'react'

/** Seção ainda não construída: título e um estado vazio explicando o que ela fará. */
export function SecaoVazia({ titulo, children }: { titulo: string; children: ReactNode }) {
  return (
    <div className="mx-auto max-w-3xl p-6">
      <h1 className="text-2xl font-semibold">{titulo}</h1>
      <div className="mt-8 rounded-lg border border-dashed p-8 text-center text-muted-foreground">{children}</div>
    </div>
  )
}

export function PaginaCandidaturas() {
  return (
    <SecaoVazia titulo="Candidaturas">
      <p>Aqui ficará o quadro das suas candidaturas, organizado por status: da vaga em que você se candidatou até a resposta da empresa.</p>
      <p className="mt-2">Você também verá lembretes e alertas, como candidaturas sem resposta há muitos dias.</p>
    </SecaoVazia>
  )
}

export function PaginaMinhaTrilha() {
  return (
    <SecaoVazia titulo="Minha trilha">
      <p>Depois de definir seu objetivo de carreira, aqui aparecerá a lista, em ordem, das competências que faltam para chegar lá, com o motivo de cada uma.</p>
    </SecaoVazia>
  )
}

export function PaginaRepertorio() {
  return (
    <SecaoVazia titulo="Repertório">
      <p>Aqui você vai registrar as competências que já tem e em que nível. É com base nisso que a trilha mostra só o que falta.</p>
    </SecaoVazia>
  )
}

export function PaginaPainel() {
  return (
    <SecaoVazia titulo="Painel">
      <p>Aqui você vai acompanhar sua busca em números: funil das candidaturas, taxa de resposta por canal, tempo até a resposta e competências que você desenvolveu.</p>
    </SecaoVazia>
  )
}

export function PaginaMeuPerfil() {
  return (
    <SecaoVazia titulo="Meu perfil">
      <p>Em breve você poderá alterar aqui seu nome, sua senha e seu e-mail.</p>
    </SecaoVazia>
  )
}

export function PaginaTermosDeUso() {
  return (
    <SecaoVazia titulo="Termos de uso">
      <p>Os termos de uso serão publicados aqui antes do lançamento.</p>
    </SecaoVazia>
  )
}

export function PaginaPoliticaDePrivacidade() {
  return (
    <SecaoVazia titulo="Política de privacidade">
      <p>A política de privacidade será publicada aqui antes do lançamento.</p>
    </SecaoVazia>
  )
}
