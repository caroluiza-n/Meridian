# Decisões

> Conexão: ponto de entrada em [AGENTS.md](../AGENTS.md).

Registro curto de decisões já tomadas. Não rediscutir sem um motivo novo; para mudar, adicionar uma entrada nova que substitui a antiga.

Formato: data, decisão, motivo.

## 2026-12-15: Blazor Web App em modo Interactive Server

Motivo: demo publicável na web (fácil de mostrar a recrutadores) e chaves de API ficam no servidor quando a IA entrar.

## 2026-12-15: Cálculos astronômicos implementados no projeto, sem biblioteca de efemérides

Motivo: o projeto é de aprendizado; implementar os algoritmos (Meeus) é o que demonstra domínio e ensina astronomia.

## 2026-12-15: Core separado e sem dependências

Motivo: cálculos testáveis isoladamente e reaproveitáveis em um futuro app MAUI.

## 2026-12-15: Idiomas

Conversa, regras e specs em pt-BR; código, comentários, commits, README e textos do app em inglês.
Motivo: o repositório público é vitrine de portfólio; o material de processo é para uso próprio.

## 2026-12-15: Repositório na conta pessoal

`caroluiza-n/Meridian`, via alias SSH `github.com-pessoal` e e-mail pessoal configurado localmente.
Motivo: projeto pessoal, separado da conta de trabalho.

## 2026-12-15: Fluxo de branches main, develop e feature

`feature/<nome>` sai da `develop`, volta para a `develop` quando pronta, e a `develop` vai para a `main` quando houver uma versão estável.
Motivo: manter a `main` sempre estável e trabalhar uma funcionalidade por branch. Detalhes em [01-idioma-e-git.md](../.agents/rules/01-idioma-e-git.md).

## 2026-12-16: Nome da fase principal da Lua só no dia em que ela acontece

"Full Moon", "New Moon" e os quartos aparecem só no dia do calendário do usuário em que o instante cai; nos outros dias, a fase intermediária.
Motivo: é fiel ao que se vê no céu e segue a convenção do USNO. Exige que o Core receba o fuso para definir o dia (exceção na Regra 3 de [04-calculos-astronomicos.md](../.agents/rules/04-calculos-astronomicos.md)). Detalhes em [01-moon-phase.md](specs/01-moon-phase.md).
