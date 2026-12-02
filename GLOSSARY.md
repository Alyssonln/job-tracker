# Glossary

## Vaga (Job Posting)

Um anúncio de emprego publicado por uma empresa em algum canal (LinkedIn, Gupy, Indeed, site da empresa…). Existe independentemente de o usuário se candidatar. Pode ser salva como "de interesse" antes de qualquer candidatura.

## Candidatura (Application)

A relação do usuário com uma Vaga específica: quando se candidatou, em que etapa está, notas privadas e lembretes. Uma Vaga pode ter zero ou mais Candidaturas do mesmo usuário.

## Status da Candidatura (Application Status)

A situação geral de uma Candidatura, num conjunto fixo de valores comuns a todas. Usado para visão geral e métricas.

- **Candidatada**: enviada, aguardando o primeiro retorno.
- **Em processo**: a empresa respondeu e há Etapas em andamento.
- **Proposta**: o usuário recebeu uma oferta.
- **Contratada** *(final)*: o usuário aceitou a proposta.
- **Reprovada** *(final)*: a empresa encerrou o processo.
- **Desistência** *(final)*: o usuário encerrou o processo, inclusive recusando uma proposta.
- **Sem resposta** *(final)*: a empresa nunca respondeu.

Uma Vaga apenas salva não tem Candidatura — não existe Status "Salva". Uma Vaga sem Candidatura é uma **Vaga de interesse**.

## Resposta da empresa (Company Response)

Uma Candidatura **teve resposta** quando seu histórico passou alguma vez por Em processo, Proposta, Contratada ou Reprovada (ser reprovado também é resposta). Não teve resposta quando foi de Candidatada direto para Sem resposta ou Desistência. Uma Candidatura em Candidatada há menos de 30 dias está **aguardando** e ainda não conta nem como resposta nem como falta dela.

## Etapa (Stage)

Um passo concreto do processo seletivo de uma Candidatura específica, nomeado livremente pelo usuário (ex.: "Teste técnico", "Entrevista com gestor"), com data e resultado (**Pendente**, **Aprovado** ou **Reprovado**). Forma o histórico detalhado da Candidatura; não substitui o Status.

## Lembrete (Reminder)

Um aviso criado pelo próprio usuário: texto, data e, opcionalmente, a Candidatura a que se refere (ex.: "ligar para o RH na sexta"). Pode ser marcado como feito.

## Alerta (Alert)

Um aviso gerado pelo sistema a partir de regras sobre as Candidaturas (ex.: "10 dias sem retorno da empresa X", "entrevista amanhã"). Não é criado pelo usuário; ele pode apenas adiá-lo ou dispensá-lo. Candidaturas em Status final não geram Alertas.

## Competência (Skill)

Um conhecimento ou habilidade de um vocabulário padronizado e curado (ex.: "C#", "SQL", "Testes automatizados", "Comunicação"). É a unidade comum para descrever tanto o que o usuário sabe quanto o que um alvo exige. Tem a granularidade de uma linha de requisito de vaga ("ASP.NET Core", "SQL", "Docker"), não de um tópico de estudo ("Middleware") nem de uma área inteira ("Cloud"). Pode ter sinônimos (".NET Core", "EF") que apontam para ela.

## Categoria (Skill Category)

Agrupamento fixo e pequeno ao qual cada Competência pertence (ex.: Linguagens, Frameworks e bibliotecas, Bancos de dados, Cloud e infraestrutura, Ferramentas, Práticas, Comportamentais, Idiomas). Serve para organizar, não para hierarquia: uma Competência tem exatamente uma Categoria e Categorias não se aninham.

## Nível (Proficiency Level)

Quão bem alguém domina uma Competência, numa escala única usada tanto para o que o usuário tem quanto para o que um alvo exige:

- **Básico**: estudou ou usou em projetos pessoais e tutoriais.
- **Intermediário**: usou em projeto real e resolve problemas comuns com autonomia.
- **Avançado**: toma decisões, resolve casos difíceis e consegue ensinar.

Não possuir uma Competência é a ausência dela no perfil, não um nível.

## Profissão (Profession)

A área de atuação que alguém exerce ou almeja (ex.: "Desenvolvedor Backend .NET", "Desenvolvedor Frontend", "Analista de Dados", "QA").

## Senioridade (Seniority)

O estágio de carreira dentro de uma Profissão: Estágio, Júnior, Pleno, Sênior. Não confundir com Nível, que é sobre uma Competência.

## Perfil de referência (Reference Profile)

Combinação curada de Profissão × Senioridade que lista as Competências tipicamente exigidas e o Nível exigido de cada uma (ex.: "Backend .NET – Pleno" exige SQL Intermediário, Docker Básico…). Faz parte do catálogo e é o ponto de partida da Trilha.

## Objetivo de carreira (Career Goal)

O alvo de médio prazo do usuário: Profissão + Senioridade + tipo de vaga (ex.: "Desenvolvedor Backend .NET, Pleno, remoto"). Corresponde a um Perfil de referência, cujas exigências são reforçadas ou complementadas pelas Vagas que o usuário salvou. O tipo de vaga (remoto, CLT, PJ…) organiza e filtra Vagas, mas não altera as Competências exigidas.

## Competência declarada (Declared Skill)

Uma Competência que o usuário afirma ter, com o Nível que ele mesmo se atribui (ex.: "SQL, Intermediário"). Pertence ao usuário, não a um Objetivo de carreira.

## Repertório (Repertoire)

O conjunto das Competências declaradas de um usuário. É o lado "o que eu sei" da comparação que produz as Lacunas.

## Pré-requisito (Prerequisite)

Uma Competência que deve ser aprendida antes de outra (ex.: C# antes de Entity Framework Core). Faz parte do catálogo. Pré-requisitos só ordenam a Trilha; não criam Lacunas.

## Vaga relevante (Relevant Job Posting)

Uma Vaga salva cuja Profissão é a do Objetivo de carreira ativo (ou que o usuário incluiu manualmente, e não excluiu). Só Vagas relevantes influenciam as Exigências do Objetivo.

## Exigência (Requirement)

O que um alvo (Perfil de referência ou Vaga) pede sobre uma Competência: a Competência, o Nível exigido e a Importância — **Obrigatória** ou **Diferencial** (o "desejável" das vagas).

## Análise da Vaga (Job Posting Analysis)

A extração, a partir da descrição de uma Vaga, de suas Exigências, sua Profissão e seus Termos não reconhecidos. Uma Vaga está sempre em um destes estados de análise: **Sem descrição**, **Analisada** ou **Falhou**. Só Vagas analisadas contribuem para a Trilha.

## Ajuste do usuário (User Adjustment)

Uma correção feita pelo usuário sobre o resultado da Análise da Vaga (mudar Nível, Importância ou Profissão, remover ou acrescentar uma Exigência). Ajustes do usuário sempre prevalecem sobre a análise, inclusive quando a Vaga é reanalisada.

## Termo não reconhecido (Unrecognized Term)

Algo que uma Vaga pede mas que não corresponde a nenhuma Competência do catálogo (ex.: "Kafka" antes de entrar no catálogo). Fica registrado junto à Vaga e é mostrado ao usuário, mas não gera Lacuna. Serve de insumo para a curadoria do catálogo.

## Lacuna (Gap)

Uma Competência exigida por um alvo (um Objetivo de carreira ou uma Vaga específica) que o usuário ainda não tem, ou tem em nível abaixo do exigido.

## Trilha (Learning Path)

A sequência ordenada de Competências a desenvolver para fechar as Lacunas de um Objetivo de carreira.

## Sandbox de demonstração (Demo Sandbox)

Um usuário temporário criado quando um visitante clica em "Entrar como demo", já preenchido com dados de exemplo. Cada visitante tem o seu, isolado dos demais, e ele expira após um período fixo.

## Canal (Channel)

Onde a Vaga foi encontrada ou por onde a Candidatura foi feita (LinkedIn, Gupy, Indeed, site da empresa, indicação…).
