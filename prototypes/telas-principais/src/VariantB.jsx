// PROTÓTIPO DESCARTÁVEL — Variante B: uma página "Hoje" orientada a ações (caixa de entrada de Alertas/Lembretes),
// candidaturas em tabela compacta, Trilha resumida na coluna direita; detalhe abre como página inteira.
import { useState } from 'react';
import { FINAIS, TRANSICOES, diasDesde, fmt, statusAtual, useStore } from './store.jsx';
import { Aderencia, Chip, ConcluirPasso, ResponderNaoAvaliada } from './shared.jsx';

export default function VariantB() {
  const [aberta, setAberta] = useState(null);
  const [trilhaCompleta, setTrilhaCompleta] = useState(false);
  const { candidaturas } = useStore();
  return (
    <div className="b-shell">
      <header className="b-top">
        <b className="logo">JobTracker</b>
        <span className="muted">Olá, Ana — {new Date().toLocaleDateString('pt-BR', { weekday: 'long', day: 'numeric', month: 'long' })}</span>
        <button>+ Registrar candidatura</button>
      </header>
      {aberta ? (
        <DetalhePagina c={candidaturas.find((c) => c.id === aberta)} onVoltar={() => setAberta(null)} />
      ) : trilhaCompleta ? (
        <TrilhaPagina onVoltar={() => setTrilhaCompleta(false)} />
      ) : (
        <div className="b-grid">
          <div>
            <CaixaHoje onAbrir={setAberta} />
            <Tabela onAbrir={setAberta} />
          </div>
          <TrilhaResumo onVerTudo={() => setTrilhaCompleta(true)} />
        </div>
      )}
    </div>
  );
}

function CaixaHoje({ onAbrir }) {
  const { alertas, lembretes, dispatch } = useStore();
  return (
    <section className="b-card">
      <h2>Hoje</h2>
      {alertas.map((g) => (
        <div key={g.regra} className="b-inbox">
          <div className="row between">
            <b>{g.titulo} · {g.itens.length}</b>
            <span className="row gap">
              {g.regra === '30d' && <button className="mini" onClick={() => g.itens.forEach((i) => dispatch({ type: 'status', id: i.c.id, status: 'Sem resposta' }))}>Marcar todas Sem resposta</button>}
              <button className="mini ghost" onClick={() => dispatch({ type: 'adiar', chaves: g.itens.map((i) => `${g.regra}:${i.c.id}`) })}>Adiar 7 dias</button>
            </span>
          </div>
          <ul>{g.itens.map((i) => <li key={i.c.id}><a onClick={() => onAbrir(i.c.id)}>{i.c.empresa}</a> — {i.texto}</li>)}</ul>
        </div>
      ))}
      <div className="b-inbox">
        <b>Seus lembretes</b>
        <ul>{lembretes.map((l) => (
          <li key={l.id} className={l.feito ? 'feito' : ''}>
            <label><input type="checkbox" checked={l.feito} onChange={() => dispatch({ type: 'lembrete', id: l.id })} /> {l.texto} <span className="muted">({fmt(l.data)})</span></label>
          </li>
        ))}</ul>
      </div>
    </section>
  );
}

function Tabela({ onAbrir }) {
  const { candidaturas, dispatch } = useStore();
  const [verEncerradas, setVerEncerradas] = useState(false);
  const ativas = candidaturas.filter((c) => !FINAIS.includes(statusAtual(c).status));
  const encerradas = candidaturas.filter((c) => FINAIS.includes(statusAtual(c).status));
  const linha = (c) => {
    const st = statusAtual(c);
    return (
      <tr key={c.id}>
        <td><a onClick={() => onAbrir(c.id)}><b>{c.empresa}</b></a><div className="small muted">{c.titulo}</div></td>
        <td>{c.canal}</td>
        <td>
          <select value={st.status} onChange={(e) => dispatch({ type: 'status', id: c.id, status: e.target.value })}>
            <option>{st.status}</option>
            {TRANSICOES[st.status].map((s) => <option key={s}>{s}</option>)}
          </select>
        </td>
        <td className="small">há {diasDesde(st.data)}d</td>
        <td><Aderencia a={c.aderencia} compacto /></td>
      </tr>
    );
  };
  return (
    <section className="b-card">
      <h2>Candidaturas ativas · {ativas.length}</h2>
      <table className="b-table">
        <thead><tr><th>Empresa</th><th>Canal</th><th>Status</th><th>Última mudança</th><th>Aderência</th></tr></thead>
        <tbody>{ativas.map(linha)}</tbody>
      </table>
      <button className="ghost mt" onClick={() => setVerEncerradas(!verEncerradas)}>{verEncerradas ? 'Ocultar' : 'Mostrar'} encerradas ({encerradas.length})</button>
      {verEncerradas && <table className="b-table"><tbody>{encerradas.map(linha)}</tbody></table>}
    </section>
  );
}

function TrilhaResumo({ onVerTudo }) {
  const { trilha } = useStore();
  const total = trilha.passos.length + trilha.naoAvaliadas.length;
  return (
    <aside className="b-card b-side">
      <h2>Seu desenvolvimento</h2>
      <p className="small muted">Rumo a Backend .NET Pleno</p>
      <div className="barra"><div style={{ width: `${Math.max(8, 100 - total * 10)}%` }} /></div>
      <p className="small">{trilha.passos.length} lacunas{trilha.naoAvaliadas.length ? ` · até ${trilha.naoAvaliadas.length} a mais (não avaliadas)` : ''}</p>
      <h3>Próximos passos</h3>
      <ol>{trilha.passos.slice(0, 3).map((p) => <li key={p.competencia}><b>{p.competencia}</b> <span className="small muted">→ {p.nivel}</span>{p.estudando && ' 📖'}</li>)}</ol>
      <button onClick={onVerTudo}>Ver trilha completa</button>
    </aside>
  );
}

function TrilhaPagina({ onVoltar }) {
  const { trilha, dispatch } = useStore();
  const [concluir, setConcluir] = useState(null);
  return (
    <div className="b-page">
      <a onClick={onVoltar}>← Hoje</a>
      <h1>Trilha: Backend .NET Pleno</h1>
      {trilha.naoAvaliadas.map((e) => (
        <div key={e.competencia} className="aviso row between"><span>Você sabe <b>{e.competencia}</b>?</span><ResponderNaoAvaliada e={e} /></div>
      ))}
      <table className="b-table">
        <thead><tr><th>#</th><th>Competência</th><th>Você → pedido</th><th>Por quê</th><th></th></tr></thead>
        <tbody>{trilha.passos.map((p, i) => (
          <tr key={p.competencia}>
            <td>{i + 1}</td><td><b>{p.competencia}</b> {p.importancia === 'Diferencial' && <span className="tag">dif.</span>}</td>
            <td>{p.atual ?? '—'} → {p.nivel}</td><td className="small">{p.viaPrereq ?? p.motivo}</td>
            <td className="row gap">
              <button className="mini ghost" onClick={() => dispatch({ type: 'estudando', comp: p.competencia })}>{p.estudando ? '📖' : 'Estudar'}</button>
              <button className="mini" onClick={() => setConcluir(p)}>Concluir</button>
            </td>
          </tr>
        ))}</tbody>
      </table>
      {concluir && <ConcluirPasso passo={concluir} onClose={() => setConcluir(null)} />}
    </div>
  );
}

function DetalhePagina({ c, onVoltar }) {
  const { dispatch } = useStore();
  const st = statusAtual(c);
  return (
    <div className="b-page">
      <a onClick={onVoltar}>← Hoje</a>
      <div className="row between"><h1>{c.empresa}</h1><Chip status={st.status} /></div>
      <p className="muted">{c.titulo} · {c.canal} · <Aderencia a={c.aderencia} /></p>
      <div className="row gap">
        {TRANSICOES[st.status].map((s) => <button key={s} className="mini" onClick={() => dispatch({ type: 'status', id: c.id, status: s })}>→ {s}</button>)}
        {c.historico.length > 1 && <button className="mini ghost" onClick={() => dispatch({ type: 'desfazer', id: c.id })}>↶ Desfazer</button>}
      </div>
      <div className="b-2col mt">
        <section className="b-card">
          <h3>Linha do tempo</h3>
          <ul className="etapas">
            {[...c.historico.map((h) => ({ d: h.data, t: `Status → ${h.status}` })), ...c.etapas.map((e) => ({ d: e.data, t: `${e.nome} (${e.resultado})` }))]
              .sort((a, b) => a.d - b.d).map((x, i) => <li key={i}>{fmt(x.d)} — {x.t}</li>)}
          </ul>
          <button className="ghost">+ Etapa</button>
        </section>
        <section className="b-card">
          <h3>Notas privadas</h3>
          <textarea defaultValue={c.notas} rows={8} placeholder="Só você vê isto." />
        </section>
      </div>
    </div>
  );
}
