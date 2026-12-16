# Roadmap

> Conexão: ponto de entrada em [AGENTS.md](../AGENTS.md). Uma funcionalidade por vez, na ordem abaixo (ver [02-forma-de-trabalhar.md](../.agents/rules/02-forma-de-trabalhar.md)).

Legenda: ⬜ não iniciada · 🔄 em andamento · ✅ pronta

## Fase 1: Fundamentos (só cálculo, sem dependências externas)

| # | Funcionalidade | Conceitos que se aprende | Status |
| --- | --- | --- | --- |
| 1 | Fase da Lua (nome da fase, % iluminada, próximas lua nova e cheia) | data juliana, mês sinódico | ✅ |
| 2 | Localização do observador (navegador ou cidade escolhida) | latitude, longitude, fuso horário | ⬜ |
| 3 | Sol: nascer, pôr e crepúsculos (civil, náutico, astronômico) | horizonte, refração, por que a noite "escura" começa depois do pôr do sol | ⬜ |
| 4 | Lua: nascer, pôr e posição no céu | coordenadas equatoriais e horizontais, tempo sideral | ⬜ |
| 5 | Planetas visíveis hoje e para onde olhar | órbitas, elongação, magnitude | ⬜ |

## Fase 2: Dados externos

| # | Funcionalidade | Conceitos que se aprende | Status |
| --- | --- | --- | --- |
| 6 | Passagens da ISS visíveis | órbita baixa, por que só dá para ver no crepúsculo | ⬜ |
| 7 | Imagem astronômica do dia (NASA APOD) | variado | ⬜ |
| 8 | Calendário de eventos (chuvas de meteoros, eclipses, oposições) | radiante, eclipses | ⬜ |

## Fase 3: IA

| # | Funcionalidade | Status |
| --- | --- | --- |
| 9 | "Céu de hoje" narrado: resumo em linguagem simples a partir dos dados calculados | ⬜ |
| 10 | Perguntas e respostas sobre o céu atual, ancoradas nos dados | ⬜ |

## Fase 4: Publicação

| # | Item | Status |
| --- | --- | --- |
| 11 | CI no GitHub Actions (build + testes) | ⬜ |
| 12 | Deploy público e demo no README (GIF, link) | ⬜ |

## Ideias (fora do escopo por enquanto)

- modo visão noturna em vermelho
- desenho da Lua orientado pelo hemisfério do usuário (do hemisfério sul a parte iluminada aparece espelhada)
- mapa do céu interativo (canvas)
- notificações de eventos
- versão mobile com MAUI reaproveitando o `Meridian.Core`
