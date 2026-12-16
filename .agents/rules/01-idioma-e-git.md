# 01: Idioma, Commits e Git

> Conexão: ponto de entrada em [AGENTS.md](../../AGENTS.md).

## Idioma

| Onde | Idioma |
| --- | --- |
| conversa com a usuária, resumos, perguntas | pt-BR |
| regras de agente, specs, roadmap e decisões (`AGENTS.md`, `.agents/`, `docs/`) | pt-BR |
| nomes de classes, métodos, variáveis, arquivos de código | inglês |
| comentários no código e XML docs | inglês |
| mensagens de commit, README, textos de PR | inglês |
| textos visíveis no app | inglês (o app é parte do portfólio internacional) |

- termos astronômicos na conversa: dar o termo em português e o original em inglês na primeira vez (ex.: "ascensão reta (*right ascension*)")
- comentários simples com `//`, sem blocos decorativos (`=====`, `-----`)

## Commits

Formato [Conventional Commits](https://www.conventionalcommits.org/): `type(scope): description`, em inglês e no imperativo.

| Tipo | Uso |
| --- | --- |
| `feat` | nova funcionalidade |
| `fix` | correção de bug |
| `test` | só testes |
| `refactor` | mudança sem alterar comportamento |
| `docs` | só documentação ou regras |
| `chore` | manutenção, configuração, dependências |
| `style` | formatação |

Escopos comuns: `core`, `web`, `ai`, `tests`, `rules`.
Exemplo: `feat(core): add Moon phase calculation`

Regras:

- **sem** trailer `Co-Authored-By` ou qualquer outra atribuição de IA
- um commit por grupo lógico; funcionalidade e seus testes podem ir juntos
- nunca commitar com build quebrado ou teste vermelho

## Staging seletivo

**PROIBIDO**: `git add .`, `git add -A`, `git commit -a`.

```bash
# ✅ correto
git add src/Meridian.Core/Moon/MoonPhaseCalculator.cs
git add tests/Meridian.Core.Tests/Moon/MoonPhaseCalculatorTests.cs
git diff --cached --stat
```

Antes de commitar, conferir que nada de `bin/`, `obj/`, `.env` ou `appsettings.*.local.json` entrou.

## Ações que exigem pedido explícito

- commit e push
- criar, renomear ou apagar branch, tag, release ou repositório
- qualquer ação no GitHub (issues, PRs, configurações)
- reescrever histórico (`rebase`, `reset --hard`, `push --force`)

Autorização vale só para o que foi pedido, não para as próximas vezes.

## Contas e remoto

- o repositório pertence à conta pessoal **caroluiza-n**
- remoto: `git@github.com-pessoal:caroluiza-n/Meridian.git` (alias SSH com a chave pessoal)
- `user.email` é configurado **localmente** no repositório com o e-mail pessoal
- **nunca** usar a conta de trabalho (`carolinenunes-pathbit`), o host SSH `github.com` padrão ou o `gh` logado nela para este projeto

## Branches

```text
main  ◄──  develop  ◄──  feature/<nome>
```

- `main`: versão estável, publicada; só recebe merge da `develop`
- `develop`: integração; recebe as features prontas
- `feature/<nome>`: uma por funcionalidade do roadmap, criada a partir da `develop` (ex.: `feature/moon-phase`); nome em inglês e kebab-case
- correções avulsas: `fix/<nome>`, também a partir da `develop`
- **nunca** commitar direto na `main`; na `develop`, só mudanças de regras e documentação
- feature só volta para a `develop` quando estiver pronta pela definição de pronto ([02-forma-de-trabalhar.md](02-forma-de-trabalhar.md), Regra 6)
- merge em `develop` ou `main` só com pedido explícito da usuária
