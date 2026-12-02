// PROTÓTIPO DESCARTÁVEL — barra flutuante para alternar variantes (?variant=A|B|C, teclas ← →).
import { useEffect } from 'react';

export function PrototypeSwitcher({ variants, names, current, onChange }) {
  const i = variants.indexOf(current);
  const go = (d) => onChange(variants[(i + d + variants.length) % variants.length]);
  useEffect(() => {
    const h = (e) => {
      const t = e.target;
      if (t.closest && t.closest('input, textarea, select, [contenteditable]')) return;
      if (e.key === 'ArrowLeft') go(-1);
      if (e.key === 'ArrowRight') go(1);
    };
    window.addEventListener('keydown', h);
    return () => window.removeEventListener('keydown', h);
  });
  if (import.meta.env.PROD) return null;
  return (
    <div className="switcher">
      <button onClick={() => go(-1)}>←</button>
      <span>PROTÓTIPO · {current} ({names[current]})</span>
      <button onClick={() => go(1)}>→</button>
    </div>
  );
}
