// PROTÓTIPO DESCARTÁVEL — Variante A: barra lateral, kanban por Status, detalhe em gaveta lateral, Trilha como lista numerada.
import { useState } from 'react';
import { FINAIS, diasDesde, fmt, statusAtual, useStore } from './store.jsx';
import { Aderencia, Chip, ConcluirPasso, MudarStatus, ResponderNaoAvaliada, corStatus } from './shared.jsx';

const COLUNAS = ['Candidatada', 'Em processo', 'Proposta', 'Encerradas'];

export default function VariantA() {
  const [tela, setTela] = useState('kanban');
  const [aberta, setAberta] = useState(null);
  const [sino, setSino] = useState(false);
  const { alertas, candidaturas } = useStore();
  const nAlertas = alertas.reduce((n, g) => n + g.itens.length, 0);
  return (
    <div className="a-shell">
      <aside className="a-side">
        <div className="logo">JobTracker</div>
        <button className={tela === 'kanban' ? 'nav sel' : 'nav'} onClick={() => setTela('kanban')}>📋 Candidaturas</button>
        <button className={tela === 'trilha' ? 'nav sel' : 'nav'} onClick={() => setTela('trilha')}>🧭 Minha trilha</button>
        <button className="nav" disabled>🧠 Repertório</button>
        <button className="nav" disabled>📊 Painel</button>
        <div className="side-foot">Ana · Backend .NET → Pleno</div>
      </aside>
      <main className="a-main">
        <header className="a-top">
          <h1>{tela === 'kanban' ? 'Candidaturas' : 'Minha trilha'}</h1>
          <div className="row gap">
            <button>+ Nova candidatura</button>
            <button className="bell" onClick={() => setSino(!sino)}>🔔 {nAlertas}</button>
          </div>
          {sino && <PainelAlertas onAbrir={(c) => { setAberta(c.id); setSino(false); }} />}
        </header>
        {tela === 'kanban' ? <Kanban onAbrir={setAberta} /> : <TrilhaLista />}
      </main>
      {aberta && <Gaveta c={candidaturas.find((c) => c.id === aberta)} onClose={() => setAberta(null)} />}
    </div>
  );
}

function PainelAlertas({ onAbrir }) {
  const { alertas, dispatch } = useStore();
  return (
    <div className="a-pop">
      {alertas.length === 0 && <p className="muted">Nada pendente 🎉</p>}
      {alertas.map((g) => (
        <div key={g.regra} className="a-grupo">
          <div className="row between"><b>{g.titulo} ({g.itens.length})</b>
            <button className="mini ghost" onClick={() => dispatch({ type: 'adiar', chaves: g.itens.map((i) => `${g.regra}:${i.c.id}`) })}>Adiar todos 7 dias</button></div>
          {g.itens.map((i) => <div key={i.c.id} className="a-item" onClick={() => onAbrir(i.c)}>{i.c.empresa} — {i.texto}</div>)}
        </div>
      ))}
    </div>
  );
}

function Kanban({ onAbrir }) {
  const { candidaturas, alertas } = useStore();
  const comAlerta = new Set(alertas.flatMap((g) => g.itens.map((i) => i.c.id)));
  const col = (c) => { const s = statusAtual(c).status; return FINAIS.includes(s) ? 'Encerradas' : s; };
  return (
    <div className="kanban">
      {COLUNAS.map((k) => {
        const itens = candidaturas.filter((c) => col(c) === k);
        return (
          <section key={k} className={'col' + (k === 'Encerradas' ? ' fechada' : '')}>
            <h2>{k} <span className="muted">{itens.length}</span></h2>
            {itens.map((c) => {
              const st = statusAtual(c);
              return (
                <article key={c.id} className="card" style={{ borderLeftColor: corStatus(st.status) }} onClick={() => onAbrir(c.id)}>
                  <div className="row between"><b>{c.empresa}</b>{comAlerta.has(c.id) && <span title="Tem alerta">⚠️</span>}</div>
                  <div className="muted">{c.titulo}</div>
                  <div className="row between small">
                    <span>{c.canal} · há {diasDesde(st.data)}d</span>
                    {k === 'Encerradas' ? <Chip status={st.status} /> : <Aderencia a={c.aderencia} compacto />}
                  </div>
                </article>
              );
            })}
          </section>
        );
      })}
    </div>
  );
}

function Gaveta({ c, onClose }) {
  const { dispatch } = useStore();
  const [mudar, setMudar] = useState(false);
  const st = statusAtual(c);
  return (
    <div className="drawer-bg" onClick={onClose}>
      <aside className="drawer" onClick={(e) => e.stopPropagation()}>
        <button className="ghost close" onClick={onClose}>✕</button>
        <h2>{c.empresa}</h2>
        <p className="muted">{c.titulo} · {c.canal}</p>
        <div className="row gap"><Chip status={st.status} /><span className="small">desde {fmt(st.data)}</span></div>
        <div className="row gap mt">
          <button onClick={() => setMudar(true)}>Mudar status</button>
          {c.historico.length > 1 && <button className="ghost" onClick={() => dispatch({ type: 'desfazer', id: c.id })}>↶ Desfazer última mudança</button>}
        </div>
        <h3>Aderência</h3>
        <Aderencia a={c.aderencia} />
        <h3>Etapas</h3>
        {c.etapas.length === 0 ? <p className="muted">Nenhuma etapa registrada.</p> : (
          <ul className="etapas">{c.etapas.map((e, i) => <li key={i}><b>{e.nome}</b> · {fmt(e.data)} · <i>{e.resultado}</i></li>)}</ul>
        )}
        <button className="ghost">+ Registrar etapa</button>
        <h3>Notas privadas</h3>
        <textarea defaultValue={c.notas} placeholder="Só você vê isto." rows={4} />
        <h3>Histórico</h3>
        <ul className="small">{c.historico.map((h, i) => <li key={i}>{fmt(h.data)} — {h.status}</li>)}</ul>
        {mudar && <MudarStatus c={c} onClose={() => setMudar(false)} />}
      </aside>
    </div>
  );
}

function TrilhaLista() {
  const { trilha, dispatch } = useStore();
  const [concluir, setConcluir] = useState(null);
  return (
    <div className="a-trilha">
      <p className="muted">Objetivo: <b>Desenvolvedor Backend .NET · Pleno · remoto</b> — baseado no perfil de referência + 5 vagas relevantes.</p>
      {trilha.naoAvaliadas.length > 0 && (
        <div className="aviso">
          <b>Antes de começar: responda {trilha.naoAvaliadas.length} itens para uma trilha precisa.</b>
          {trilha.naoAvaliadas.map((e) => (
            <div key={e.competencia} className="row between mt"><span>{e.competencia} <span className="muted">(pedida: {e.nivel})</span></span><ResponderNaoAvaliada e={e} /></div>
          ))}
        </div>
      )}
      <ol className="passos">
        {trilha.passos.map((p) => (
          <li key={p.competencia} className={p.estudando ? 'estudando' : ''}>
            <div className="row between">
              <div>
                <b>{p.competencia}</b> <span className="muted">{p.atual ?? 'não tem'} → {p.nivel}</span>
                {p.importancia === 'Diferencial' && <span className="tag">diferencial</span>}
                <div className="small muted">{p.viaPrereq ?? p.motivo}</div>
              </div>
              <div className="row gap">
                <button className="mini ghost" onClick={() => dispatch({ type: 'estudando', comp: p.competencia })}>{p.estudando ? '📖 Estudando' : 'Marcar estudando'}</button>
                <button className="mini" onClick={() => setConcluir(p)}>Concluir</button>
              </div>
            </div>
          </li>
        ))}
      </ol>
      {concluir && <ConcluirPasso passo={concluir} onClose={() => setConcluir(null)} />}
    </div>
  );
}
