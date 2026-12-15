# AGENTS

Ponto de entrada único para agentes de código (Claude Code, Copilot, Codex, Gemini etc.) no Meridian.
Arquivos específicos de ferramenta, como `CLAUDE.md`, só apontam para este arquivo e não repetem regras.

## O que é o Meridian

Um guia do céu noturno com IA: mostra o que dá para ver no céu a partir da localização do usuário (Lua, planetas, ISS, eventos) e explica tudo em linguagem simples.
É um projeto de portfólio e de aprendizado de astronomia: clareza, testes e explicações valem mais que quantidade de funcionalidades.

## Ordem de leitura obrigatória

Antes de qualquer tarefa, leia nesta ordem:

1. [.agents/rules/01-idioma-e-git.md](.agents/rules/01-idioma-e-git.md): idioma, commits e Git
2. [.agents/rules/02-forma-de-trabalhar.md](.agents/rules/02-forma-de-trabalhar.md): como o agente trabalha, escopo e validação
3. [.agents/rules/03-arquitetura.md](.agents/rules/03-arquitetura.md): projetos, dependências e serviços externos
4. [.agents/rules/04-calculos-astronomicos.md](.agents/rules/04-calculos-astronomicos.md): unidades, tempo, precisão e fontes
5. [.agents/rules/05-ia.md](.agents/rules/05-ia.md): o que a IA pode e não pode fazer no app
6. [.agents/rules/06-codigo-e-testes.md](.agents/rules/06-codigo-e-testes.md): estilo de C# e testes
7. [.agents/rules/07-blazor-ui.md](.agents/rules/07-blazor-ui.md): componentes e interface
8. [docs/ROADMAP.md](docs/ROADMAP.md): funcionalidades planejadas e a atual
9. [docs/DECISIONS.md](docs/DECISIONS.md): decisões já tomadas (não rediscutir sem motivo novo)

## Resumo das regras

- conversa com a usuária em **pt-BR**; código, comentários, commits e README em **inglês**
- commits em Conventional Commits, **sem** trailer `Co-Authored-By`, com staging seletivo (nunca `git add .` ou `-A`)
- commit, push e qualquer ação no GitHub só com pedido explícito
- uma funcionalidade por vez, seguindo o [ROADMAP](docs/ROADMAP.md); toda funcionalidade começa com uma spec em `docs/specs/`
- `Meridian.Core` é C# puro: sem ASP.NET, sem HTTP, sem IA
- todo cálculo astronômico cita a fonte do algoritmo e tem teste contra valores de referência conhecidos
- a IA **explica** dados calculados; ela **nunca calcula** posições, horários ou fases
- segredos (chaves de API) nunca no código nem no `appsettings.json` versionado
- pronto = `dotnet build` com 0 erros e 0 avisos + `dotnet test` verde + validação no navegador quando houver UI

## Estrutura

```text
AGENTS.md                 este arquivo
CLAUDE.md                 fachada para o Claude Code
.agents/rules/            regras obrigatórias
docs/ROADMAP.md           funcionalidades e ordem de implementação
docs/DECISIONS.md         registro de decisões
docs/specs/               uma spec por funcionalidade
src/Meridian.Core/        cálculos astronômicos (C# puro)
src/Meridian.Web/         app Blazor (UI, integrações, IA)
tests/Meridian.Core.Tests/ testes do Core
```

## Manutenção destas regras

- regra nova ou alterada entra em `.agents/rules/` e, se for central, no resumo acima
- decisão durável tomada durante a implementação vai para `docs/DECISIONS.md`
- quando uma regra atrapalhar mais do que ajuda, propor a mudança à usuária em vez de ignorá-la
