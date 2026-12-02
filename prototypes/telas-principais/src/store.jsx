// PROTÓTIPO DESCARTÁVEL — dados em memória da persona "Ana" e regras simplificadas.
// Nada aqui é código de produção: só alimenta as variantes de tela.
import { createContext, useContext, useMemo, useReducer } from 'react';

const DIA = 24 * 60 * 60 * 1000;
const hoje = new Date();
hoje.setHours(12, 0, 0, 0);
export const diasAtras = (n) => new Date(hoje.getTime() - n * DIA);
export const diasAFrente = (n) => new Date(hoje.getTime() + n * DIA);
export const diasDesde = (d) => Math.round((hoje - d) / DIA);
export const fmt = (d) => d.toLocaleDateString('pt-BR', { day: '2-digit', month: '2-digit' });

export const STATUS = ['Candidatada', 'Em processo', 'Proposta', 'Contratada', 'Reprovada', 'Desistência', 'Sem resposta'];
export const FINAIS = ['Contratada', 'Reprovada', 'Desistência', 'Sem resposta'];
export const TRANSICOES = {
  Candidatada: ['Em processo', 'Reprovada', 'Desistência', 'Sem resposta'],
  'Em processo': ['Proposta', 'Reprovada', 'Desistência', 'Sem resposta'],
  Proposta: ['Contratada', 'Desistência', 'Reprovada'],
  'Sem resposta': ['Em processo'],
  Contratada: [],
  Reprovada: [],
  Desistência: [],
};
export const NIVEIS = ['Básico', 'Intermediário', 'Avançado'];

let id = 0;
const cand = (empresa, titulo, canal, historico, extra = {}) => ({
  id: ++id,
  empresa,
  titulo,
  canal,
  historico, // [{ status, data }]
  etapas: [],
  notas: '',
  aderencia: { obrig: [5, 7], dif: [1, 4] },
  ...extra,
});

const candidaturasIniciais = [
  cand('Nimbus Tech', 'Dev Backend .NET Pleno', 'LinkedIn', [{ status: 'Candidatada', data: diasAtras(11) }], { aderencia: { obrig: [6, 7], dif: [2, 4] } }),
  cand('Ponto Pay', 'Desenvolvedor C# Pleno', 'Gupy', [{ status: 'Candidatada', data: diasAtras(12) }], { aderencia: { obrig: [4, 8], dif: [0, 3] } }),
  cand('Agro Lumen', 'Backend Developer (.NET)', 'Site da empresa', [{ status: 'Candidatada', data: diasAtras(31) }]),
  cand('EduMais', 'Dev .NET Pleno — remoto', 'Indeed', [{ status: 'Candidatada', data: diasAtras(2) }], { aderencia: { obrig: [7, 7], dif: [1, 3] } }),
  cand('Saúde+ Digital', 'Engenheiro(a) de Software .NET', 'LinkedIn', [
    { status: 'Candidatada', data: diasAtras(20) },
    { status: 'Em processo', data: diasAtras(9) },
  ], {
    etapas: [
      { nome: 'Triagem com RH', data: diasAtras(9), resultado: 'Aprovado' },
      { nome: 'Teste técnico', data: diasAtras(5), resultado: 'Aprovado' },
      { nome: 'Entrevista técnica', data: diasAFrente(1), resultado: 'Pendente' },
    ],
    notas: 'Perguntaram muito sobre EF Core e transações. Revisar isolamento antes da entrevista.',
    aderencia: { obrig: [6, 8], dif: [2, 5] },
  }),
  cand('Frete Já', 'Dev Backend Pleno', 'Gupy', [
    { status: 'Candidatada', data: diasAtras(30) },
    { status: 'Em processo', data: diasAtras(16) },
  ], { etapas: [{ nome: 'Fit cultural', data: diasAtras(16), resultado: 'Aprovado' }] }),
  cand('Banco Trilho', 'Analista Desenvolvedor .NET', 'Indicação', [
    { status: 'Candidatada', data: diasAtras(25) },
    { status: 'Em processo', data: diasAtras(18) },
    { status: 'Proposta', data: diasAtras(4) },
  ], {
    etapas: [
      { nome: 'Entrevista com gestor', data: diasAtras(18), resultado: 'Aprovado' },
      { nome: 'Case técnico', data: diasAtras(10), resultado: 'Aprovado' },
    ],
    notas: 'Proposta CLT, híbrido 2x. Pedir prazo até sexta.',
    aderencia: { obrig: [7, 8], dif: [3, 4] },
  }),
  cand('Casa Clara', 'Dev C# Júnior/Pleno', 'LinkedIn', [
    { status: 'Candidatada', data: diasAtras(40) },
    { status: 'Em processo', data: diasAtras(33) },
    { status: 'Reprovada', data: diasAtras(21) },
  ], { etapas: [{ nome: 'Teste técnico', data: diasAtras(26), resultado: 'Reprovado' }] }),
  cand('Vetor Seguros', 'Backend .NET Pleno', 'Gupy', [
    { status: 'Candidatada', data: diasAtras(35) },
    { status: 'Reprovada', data: diasAtras(30) },
  ]),
  cand('Orbe Games', 'Dev Backend C#', 'Site da empresa', [
    { status: 'Candidatada', data: diasAtras(28) },
    { status: 'Em processo', data: diasAtras(24) },
    { status: 'Desistência', data: diasAtras(19) },
  ], { notas: 'Salário abaixo da faixa. Desisti após conversa com RH.' }),
  cand('DataNorte', 'Desenvolvedor .NET', 'LinkedIn', [
    { status: 'Candidatada', data: diasAtras(60) },
    { status: 'Sem resposta', data: diasAtras(29) },
  ]),
  cand('Lojinha Online', 'Fullstack .NET + React', 'Indeed', [{ status: 'Candidatada', data: diasAtras(5) }], { aderencia: { obrig: [3, 6], dif: [1, 2] } }),
];

const vagasDeInteresse = [{ id: 'v1', empresa: 'Rota Azul', titulo: 'Backend .NET Pleno (Kafka)', canal: 'LinkedIn' }];

const lembretesIniciais = [
  { id: 1, texto: 'Mandar e-mail de agradecimento para Saúde+ Digital', data: diasAtras(0), candidaturaId: 5, feito: false },
  { id: 2, texto: 'Atualizar currículo com projeto de mensageria', data: diasAFrente(3), feito: false },
];

// Trilha "já calculada" para o Objetivo Backend .NET – Pleno (o motor real vive no Domain).
const repertorioInicial = {
  'C#': 'Intermediário',
  'ASP.NET Core': 'Intermediário',
  SQL: 'Básico',
  Docker: 'Básico',
  'Entity Framework Core': null, // "não tenho"
  Azure: null,
  'Testes automatizados': undefined, // não avaliada
  Git: undefined,
  Inglês: undefined,
};

const exigencias = [
  { competencia: 'SQL', nivel: 'Intermediário', importancia: 'Obrigatória', freq: [5, 5], categoria: 'Bancos de dados' },
  { competencia: 'Entity Framework Core', nivel: 'Intermediário', importancia: 'Obrigatória', freq: [4, 5], prereq: ['SQL', 'C#'], categoria: 'Frameworks e bibliotecas' },
  { competencia: 'Docker', nivel: 'Intermediário', importancia: 'Obrigatória', freq: [4, 5], nota: 'O perfil de referência sugere Básico; 3 das suas 5 vagas pedem Intermediário.', categoria: 'Cloud e infraestrutura' },
  { competencia: 'Azure', nivel: 'Básico', importancia: 'Diferencial', freq: [3, 5], categoria: 'Cloud e infraestrutura' },
  { competencia: 'Mensageria (RabbitMQ)', nivel: 'Básico', importancia: 'Diferencial', freq: [2, 5], categoria: 'Ferramentas' },
  { competencia: 'Testes automatizados', nivel: 'Intermediário', importancia: 'Obrigatória', freq: [4, 5], categoria: 'Práticas' },
  { competencia: 'Git', nivel: 'Intermediário', importancia: 'Obrigatória', freq: [5, 5], categoria: 'Ferramentas' },
  { competencia: 'Inglês', nivel: 'Intermediário', importancia: 'Diferencial', freq: [3, 5], categoria: 'Idiomas' },
];

const idx = (n) => (n == null ? -1 : NIVEIS.indexOf(n));

export function calcularTrilha(repertorio, estudando) {
  const naoAvaliadas = [];
  const lacunas = [];
  for (const e of exigencias) {
    const tem = repertorio[e.competencia];
    if (tem === undefined) { naoAvaliadas.push(e); continue; }
    if (idx(tem) >= idx(e.nivel)) continue;
    lacunas.push({ ...e, atual: tem, distancia: idx(e.nivel) - idx(tem), estudando: estudando.includes(e.competencia) });
  }
  lacunas.sort((a, b) =>
    (a.importancia === b.importancia ? 0 : a.importancia === 'Obrigatória' ? -1 : 1) ||
    b.freq[0] - a.freq[0] || a.distancia - b.distancia || a.competencia.localeCompare(b.competencia));
  // pré-requisito antes (topológico simplificado)
  const ordenada = [];
  const add = (l) => {
    if (ordenada.includes(l)) return;
    for (const p of l.prereq ?? []) { const pl = lacunas.find((x) => x.competencia === p); if (pl) add(pl); }
    ordenada.push(l);
  };
  lacunas.forEach(add);
  return {
    naoAvaliadas,
    passos: ordenada.map((l) => ({
      ...l,
      motivo: l.nota ?? `${l.importancia.toLowerCase()} e pedida em ${l.freq[0]} das suas ${l.freq[1]} vagas`,
      viaPrereq: lacunas.some((o) => o.prereq?.includes(l.competencia) && ordenada.indexOf(o) > ordenada.indexOf(l)) && !l.nota
        ? `pré-requisito de ${lacunas.find((o) => o.prereq?.includes(l.competencia)).competencia}` : null,
    })),
  };
}

export const statusAtual = (c) => c.historico[c.historico.length - 1];

export function calcularAlertas(candidaturas, adiados) {
  const regras = [];
  const add = (regra, c, texto) => {
    if (adiados.includes(`${regra}:${c.id}`)) return;
    let g = regras.find((r) => r.regra === regra);
    if (!g) regras.push((g = { regra, itens: [] }));
    g.itens.push({ c, texto });
  };
  for (const c of candidaturas) {
    const { status, data } = statusAtual(c);
    const d = diasDesde(data);
    if (status === 'Candidatada' && d >= 30) add('30d', c, `${d} dias sem retorno — marcar Sem resposta?`);
    else if (status === 'Candidatada' && d >= 10) add('10d', c, `${d} dias sem retorno — fazer follow-up?`);
    if (status === 'Em processo' && d >= 14 && !c.etapas.some((e) => diasDesde(e.data) < 14)) add('14d', c, `${d} dias sem novidade no processo`);
    if (status === 'Proposta' && d >= 3) add('proposta', c, `proposta aguardando resposta há ${d} dias`);
    if (!FINAIS.includes(status)) for (const e of c.etapas) {
      const f = -diasDesde(e.data);
      if (f === 1 || f === 0) add('etapa', c, `${e.nome} ${f === 1 ? 'amanhã' : 'hoje'}`);
    }
  }
  const titulos = { '10d': 'Sem retorno há 10+ dias', '30d': 'Candidaturas paradas há 30+ dias', '14d': 'Processos sem novidade', proposta: 'Propostas aguardando você', etapa: 'Etapas próximas' };
  return regras.map((r) => ({ ...r, titulo: titulos[r.regra] }));
}

function reducer(s, a) {
  switch (a.type) {
    case 'status': return {
      ...s,
      candidaturas: s.candidaturas.map((c) => c.id === a.id ? { ...c, historico: [...c.historico, { status: a.status, data: a.data ?? hoje }] } : c),
    };
    case 'desfazer': return {
      ...s,
      candidaturas: s.candidaturas.map((c) => c.id === a.id && c.historico.length > 1 ? { ...c, historico: c.historico.slice(0, -1) } : c),
    };
    case 'adiar': return { ...s, adiados: [...s.adiados, ...a.chaves] };
    case 'estudando': return { ...s, estudando: s.estudando.includes(a.comp) ? s.estudando.filter((x) => x !== a.comp) : [...s.estudando, a.comp] };
    case 'nivel': return { ...s, repertorio: { ...s.repertorio, [a.comp]: a.nivel } };
    case 'lembrete': return { ...s, lembretes: s.lembretes.map((l) => l.id === a.id ? { ...l, feito: !l.feito } : l) };
    default: return s;
  }
}

const Ctx = createContext(null);
export function StoreProvider({ children }) {
  const [s, dispatch] = useReducer(reducer, {
    candidaturas: candidaturasIniciais, lembretes: lembretesIniciais, repertorio: repertorioInicial, estudando: ['Docker'], adiados: [], vagasDeInteresse,
  });
  const derivados = useMemo(() => ({
    trilha: calcularTrilha(s.repertorio, s.estudando),
    alertas: calcularAlertas(s.candidaturas, s.adiados),
  }), [s]);
  return <Ctx.Provider value={{ ...s, ...derivados, dispatch }}>{children}</Ctx.Provider>;
}
export const useStore = () => useContext(Ctx);
