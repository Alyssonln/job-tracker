# Trilha is computed on demand; a majority of relevant Vagas overrides the Perfil de referência

The Trilha is never persisted: it is a pure Domain function of (Perfil de referência, Exigências of the relevant Vagas, Repertório, catalog), recomputed on every read. The only stored user input on top of it is the per-Competência "estudando" mark. This keeps the Trilha always consistent with the Repertório and lets rule changes take effect on deploy without recomputation jobs; at our scale (~250 Competências, tens of Vagas per user) the cost is negligible.

The Objetivo's Exigências start from the curated Perfil de referência. Relevant Vagas override a Competência's Nível or Importância only when **more than half** of them agree, and only once there are at least **3** relevant Vagas; below that they contribute frequency only. This keeps one exaggerated job ad from reshaping the Trilha while still adapting it to the user's real market.

## Considered Options

- Persisted Trilha recomputed on events — rejected: stale-state bugs and migrations on every rule change.
- Union with maximum Nível — rejected: a single outlier Vaga inflates requirements.
- Weighted numeric score for ordering — rejected in favour of a lexicographic order (Importância → frequency → distance → name) whose position can always be explained in one sentence.
