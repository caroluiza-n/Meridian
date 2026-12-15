# Specs

> Conexão: ponto de entrada em [AGENTS.md](../../AGENTS.md). Regra em [02-forma-de-trabalhar.md](../../.agents/rules/02-forma-de-trabalhar.md), Regra 2.

Uma spec por funcionalidade do [roadmap](../ROADMAP.md), com o nome `NN-nome-curto.md` (ex.: `01-moon-phase.md`), escrita **antes** do código e revisada com a usuária.

## Template

```markdown
# NN: Nome da funcionalidade

Status: rascunho | aprovada | implementada

## O que faz
O que a pessoa usando o app vê e consegue fazer.

## Conceito de astronomia
Explicação simples do fenômeno, como para quem nunca estudou o assunto.

## Algoritmo e fonte
Qual método será usado, de onde vem (livro e capítulo ou URL) e a precisão esperada.

## Entradas e saídas
Tipos de entrada (data, localização) e o que o cálculo devolve, incluindo casos sem resposta.

## Critérios de aceite
- [ ] critério verificável 1
- [ ] critério verificável 2

## Valores de referência para testes
| Entrada | Esperado | Tolerância | Fonte |
| --- | --- | --- | --- |

## Fora do escopo
O que fica para depois.

## Notas da implementação
Preenchido no final: o que mudou em relação ao plano e por quê.
```
