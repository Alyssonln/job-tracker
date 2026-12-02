// PROTÓTIPO DESCARTÁVEL — peças pequenas reaproveitadas pelas variantes (diálogos, chips).
import { useState } from 'react';
import { FINAIS, NIVEIS, TRANSICOES, statusAtual, useStore } from './store.jsx';

const cores = {
  Candidatada: '#2563eb', 'Em processo': '#7c3aed', Proposta: '#d97706', Contratada: '#16a34a',
  Reprovada: '#dc2626', Desistência: '#64748b', 'Sem resposta': '#94a3b8',
};
export const corStatus = (s) => cores[s];

export function Chip({ status }) {
  return <span className="chip" style={{ background: corStatus(status) }}>{status}</span>;
}

export function Aderencia({ a, compacto }) {
  const ok = a.obrig[0] === a.obrig[1];
  return (
    <span className={'ader' + (ok ? ' ok' : '')} title="Exigências atendidas">
      {a.obrig[0]}/{a.obrig[1]} obrig.{compacto ? '' : ` · ${a.dif[0]}/${a.dif[1]} dif.`}
    </span>
  );
}

export function MudarStatus({ c, onClose }) {
  const { dispatch } = useStore();
  const atual = statusAtual(c).status;
  const [para, setPara] = useState(TRANSICOES[atual][0]);
  const [data, setData] = useState(new Date().toISOString().slice(0, 10));
  if (!TRANSICOES[atual].length) return (
    <div className="modal"><div className="modal-box"><p><b>{atual}</b> é um status final.</p><button onClick={onClose}>Fechar</button></div></div>
  );
  return (
    <div className="modal" onClick={onClose}>
      <div className="modal-box" onClick={(e) => e.stopPropagation()}>
        <h3>Mudar status — {c.empresa}</h3>
        <p className="muted">De <Chip status={atual} /> para:</p>
        <div className="opts">
          {TRANSICOES[atual].map((s) => (
            <label key={s} className={'opt' + (para === s ? ' sel' : '')}>
              <input type="radio" checked={para === s} onChange={() => setPara(s)} /> {s}{FINAIS.includes(s) && <small> (final)</small>}
            </label>
          ))}
        </div>
        <label className="field">Quando aconteceu <input type="date" value={data} max={new Date().toISOString().slice(0, 10)} onChange={(e) => setData(e.target.value)} /></label>
        <div className="row end">
          <button className="ghost" onClick={onClose}>Cancelar</button>
          <button onClick={() => { dispatch({ type: 'status', id: c.id, status: para, data: new Date(data + 'T12:00') }); onClose(); }}>Confirmar</button>
        </div>
      </div>
    </div>
  );
}

export function ConcluirPasso({ passo, onClose }) {
  const { dispatch } = useStore();
  const [nivel, setNivel] = useState(passo.nivel);
  return (
    <div className="modal" onClick={onClose}>
      <div className="modal-box" onClick={(e) => e.stopPropagation()}>
        <h3>Atualizar seu repertório</h3>
        <p>{passo.competencia}: hoje você tem <b>{passo.atual ?? 'nada'}</b>. A vaga pede <b>{passo.nivel}</b>. Qual é o seu nível agora?</p>
        <div className="opts">
          {NIVEIS.map((n) => (
            <label key={n} className={'opt' + (nivel === n ? ' sel' : '')}>
              <input type="radio" checked={nivel === n} onChange={() => setNivel(n)} /> {n}
            </label>
          ))}
        </div>
        <div className="row end">
          <button className="ghost" onClick={onClose}>Cancelar</button>
          <button onClick={() => { dispatch({ type: 'nivel', comp: passo.competencia, nivel }); onClose(); }}>Salvar</button>
        </div>
      </div>
    </div>
  );
}

export function ResponderNaoAvaliada({ e }) {
  const { dispatch } = useStore();
  return (
    <span className="row gap">
      {NIVEIS.map((n) => <button key={n} className="mini" onClick={() => dispatch({ type: 'nivel', comp: e.competencia, nivel: n })}>{n}</button>)}
      <button className="mini ghost" onClick={() => dispatch({ type: 'nivel', comp: e.competencia, nivel: null })}>Não tenho</button>
    </span>
  );
}
