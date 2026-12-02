// PROTÓTIPO DESCARTÁVEL — três variantes das telas principais, alternáveis por ?variant=.
// Pergunta: qual estrutura de navegação/telas usar para kanban, detalhe da Candidatura e Trilha?
import { useState } from 'react';
import { createRoot } from 'react-dom/client';
import { StoreProvider } from './store.jsx';
import { PrototypeSwitcher } from './Switcher.jsx';
import VariantA from './VariantA.jsx';
import VariantB from './VariantB.jsx';
import VariantC from './VariantC.jsx';
import './styles.css';

const NOMES = { A: 'Kanban + gaveta lateral', B: 'Painel "Hoje"', C: 'Lista + detalhe e roadmap' };

function App() {
  const [variant, setVariant] = useState(new URLSearchParams(location.search).get('variant') ?? 'A');
  const change = (v) => {
    const u = new URL(location.href);
    u.searchParams.set('variant', v);
    history.replaceState(null, '', u);
    setVariant(v);
  };
  return (
    <StoreProvider>
      {variant === 'A' && <VariantA />}
      {variant === 'B' && <VariantB />}
      {variant === 'C' && <VariantC />}
      <PrototypeSwitcher variants={['A', 'B', 'C']} names={NOMES} current={variant} onChange={change} />
    </StoreProvider>
  );
}

createRoot(document.getElementById('root')).render(<App />);
