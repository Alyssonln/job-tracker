// PROTÓTIPO DESCARTÁVEL — Variante C: abas no topo; Candidaturas em lista + detalhe lado a lado (com "stepper" de Status);
// Trilha como roadmap em colunas (Responder · Agora · Próximos · Diferenciais).
import { useState } from 'react';
import { FINAIS, STATUS, diasDesde, fmt, statusAtual, useStore } from './store.jsx';
import { Aderencia, Chip, ConcluirPasso, MudarStatus, ResponderNaoAvaliada, corStatus } from './shared.jsx';

export default function VariantC() {
  const [aba, setAba] = useState('cand');
  const { alertas } = useStore();
  const n = alertas.reduce((s, g) => s + g.itens.length, 0);
  return (
    <div className="c-shell">
      <header className="c-top">
        <b className="logo">JobTracker</b>
        <nav>
          <button className={aba === 'cand' ? 'tab sel' : 'tab'} onClick={() => setAba('cand')}>Candidaturas {n > 0 && <span className="badge">{n}</span>}</button>
          <button className={aba === 'trilha' ? 'tab sel' : 'tab'} onClick={() => setAba('trilha')}>Trilha</button>
          <button className="tab" disabled>Repertório</button>
        </nav>
      </header>
      {aba === 'cand' ? <MestreDetalhe /> : <Roadmap />}
    </div>
  );
}

function MestreDetalhe() {
  const { candidaturas, alertas } = useStore();
  const [filtro, setFiltro] = useState('Ativas');
  const [sel, setSel] = useState(candidaturas[4].id);
  const alertaDe = (id) => alertas.flatMap((g) => g.itens).find((i) => i.c.id === id);
  const lista = candidaturas.filter((c) => {
    const s = statusAtual(c).status;
    return filtro === 'Todas' || (filtro === 'Ativas' ? !FINAIS.includes(s) : filtro === 'Com alerta' ? alertaDe(c.id) : FINAIS.includes(s));
  });
  const c = candidaturas.find((x) => x.id === sel);
  return (
    <div className="c-split">
      <div className="c-list">
        <div className="row gap wrap">
          {['Ativas', 'Com alerta', 'Encerradas', 'Todas'].map((f) => <button key={f} className={'pill' + (filtro === f ? ' sel' : '')} onClick={() => setFiltro(f)}>{f}</button>)}
        </div>
        <input className="busca" placeholder="Buscar empresa…" />
        {lista.map((x) => {
          const st = statusAtual(x); const al = alertaDe(x.id);
          return (
            <div key={x.id} className={'c-row' + (x.id === sel ? ' sel' : '')} onClick={() => setSel(x.id)}>
              <span className="dot" style={{ background: corStatus(st.status) }} />
              <div className="grow">
                <div className="row between"><b>{x.empresa}</b><span className="small muted">{diasDesde(st.data)}d</span></div>
                <div className="small muted">{st.status} · {x.canal}</div>
                {al && <div className="small alerta">⚠️ {al.texto}</div>}
              </div>
            </div>
          );
        })}
        <button className="ghost mt">+ Nova candidatura</button>
      </div>
      {c && <Detalhe c={c} />}
    </div>
  );
}

function Stepper({ status }) {
  const caminho = ['Candidatada', 'Em processo', 'Proposta', 'Contratada'];
  const final = FINAIS.includes(status) && status !== 'Contratada';
  const idx = final ? -1 : caminho.indexOf(status);
  return (
    <div className="stepper">
      {caminho.map((s, i) => <div key={s} className={'step' + (i <= idx ? ' on' : '')}>{s}</div>)}
      {final && <div className="step fim" style={{ background: corStatus(status) }}>{status}</div>}
    </div>
  );
}

function Detalhe({ c }) {
  const { dispatch } = useStore();
  const [mudar, setMudar] = useState(false);
  const st = statusAtual(c);
  return (
    <div className="c-detail">
      <div className="row between">
        <div><h1>{c.empresa}</h1><p className="muted">{c.titulo} · {c.canal}</p></div>
        <div className="row gap">
          <button onClick={() => setMudar(true)}>Mudar status</button>
          {c.historico.length > 1 && <button className="ghost" onClick={() => dispatch({ type: 'desfazer', id: c.id })}>↶</button>}
        </div>
      </div>
      <Stepper status={st.status} />
      <div className="c-cols">
        <section>
          <h3>Etapas</h3>
          <div className="timeline">
            {c.etapas.length === 0 && <p className="muted">Nenhuma etapa ainda.</p>}
            {c.etapas.map((e, i) => (
              <div key={i} className={'tl ' + e.resultado.toLowerCase()}>
                <span className="small">{fmt(e.data)}</span> <b>{e.nome}</b> <i className="small">{e.resultado}</i>
              </div>
            ))}
            <button className="ghost mini">+ Etapa</button>
          </div>
          <h3>Notas privadas</h3>
          <textarea defaultValue={c.notas} rows={5} placeholder="Só você vê isto." />
        </section>
        <section>
          <h3>Essa vaga x você</h3>
          <Aderencia a={c.aderencia} />
          <ul className="small">
            <li>❌ Docker — pede Intermediário, você tem Básico</li>
            <li>❌ Entity Framework Core — obrigatória</li>
            <li>➖ Kafka — fora do catálogo</li>
          </ul>
          <h3>Status</h3>
          <ul className="small">{c.historico.map((h, i) => <li key={i}>{fmt(h.data)} — <Chip status={h.status} /></li>)}</ul>
        </section>
      </div>
      {mudar && <MudarStatus c={c} onClose={() => setMudar(false)} />}
    </div>
  );
}

function Roadmap() {
  const { trilha, dispatch } = useStore();
  const [concluir, setConcluir] = useState(null);
  const obrig = trilha.passos.filter((p) => p.importancia === 'Obrigatória');
  const cols = [
    { t: 'Responder', d: 'não avaliadas', itens: trilha.naoAvaliadas, tipo: 'resp' },
    { t: 'Agora', d: 'estudando + próximo', itens: obrig.filter((p, i) => p.estudando || i === 0) },
    { t: 'Próximos', d: 'obrigatórias', itens: obrig.filter((p, i) => !p.estudando && i !== 0) },
    { t: 'Diferenciais', d: 'depois', itens: trilha.passos.filter((p) => p.importancia === 'Diferencial') },
  ];
  return (
    <div className="roadmap">
      {cols.map((col) => (
        <section key={col.t} className="r-col">
          <h2>{col.t} <span className="small muted">{col.d}</span></h2>
          {col.itens.map((p) => col.tipo === 'resp' ? (
            <div key={p.competencia} className="r-card resp"><b>{p.competencia}</b><div className="small muted">pedida: {p.nivel}</div><ResponderNaoAvaliada e={p} /></div>
          ) : (
            <div key={p.competencia} className={'r-card' + (p.estudando ? ' estudando' : '')}>
              <b>{p.competencia}</b>
              <div className="nivel-bar">{['Básico', 'Intermediário', 'Avançado'].map((n) => (
                <span key={n} className={(p.atual && ['Básico', 'Intermediário', 'Avançado'].indexOf(n) <= ['Básico', 'Intermediário', 'Avançado'].indexOf(p.atual) ? 'tem ' : '') + (n === p.nivel ? 'alvo' : '')}>{n[0]}</span>
              ))}</div>
              <div className="small muted">{p.viaPrereq ?? p.motivo}</div>
              <div className="row gap mt">
                <button className="mini ghost" onClick={() => dispatch({ type: 'estudando', comp: p.competencia })}>{p.estudando ? '📖 estudando' : 'estudar'}</button>
                <button className="mini" onClick={() => setConcluir(p)}>concluir</button>
              </div>
            </div>
          ))}
        </section>
      ))}
      {concluir && <ConcluirPasso passo={concluir} onClose={() => setConcluir(null)} />}
    </div>
  );
}

void STATUS;
