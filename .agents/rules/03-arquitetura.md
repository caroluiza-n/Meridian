# 03: Arquitetura

> Conexão: ponto de entrada em [AGENTS.md](../../AGENTS.md).

## Stack

| Tecnologia | Status |
| --- | --- |
| .NET 10 / C# | obrigatório |
| Blazor Web App, modo Interactive Server | obrigatório |
| xUnit | obrigatório para testes |
| Bootstrap (já vem no template) | permitido |
| JavaScript | só quando o Blazor não resolver (ex.: geolocalização do navegador, canvas), via JS interop isolado |
| bibliotecas prontas de efemérides ou astronomia | **não** usar: os cálculos são implementados no projeto (é o objetivo de aprendizado) |
| banco de dados | não usar até uma funcionalidade exigir; decidir em `docs/DECISIONS.md` |
| MediatR, AutoMapper | não usar |

## Projetos e direção das dependências

```text
Meridian.Web  ──►  Meridian.Core
Meridian.Core.Tests  ──►  Meridian.Core
```

### Meridian.Core

- C# puro: **sem** referência a ASP.NET, Blazor, `HttpClient`, IA ou pacotes externos
- contém: tipos de domínio (coordenadas, ângulos, datas julianas), calculadoras astronômicas e as interfaces (ports) de serviços externos
- código determinístico: o "agora" é sempre um parâmetro (`DateTimeOffset` ou `TimeProvider`), nunca `DateTime.Now` dentro do Core
- organizado por assunto, não por tipo técnico:

```text
Meridian.Core/
  Time/          data juliana, tempo sideral
  Coordinates/   ângulos, coordenadas equatoriais e horizontais, localização do observador
  Moon/          fase e posição da Lua
  Sun/           posição do Sol, nascer, pôr, crepúsculos
  Planets/       posição dos planetas
```

### Meridian.Web

- UI (componentes Blazor), configuração, injeção de dependência
- adapters dos serviços externos (APIs da NASA, ISS, provedor de IA)
- nenhum cálculo astronômico aqui: a UI chama o Core e exibe o resultado

## Serviços externos (port e adapter)

Toda dependência externa (API HTTP, provedor de IA, geolocalização) segue:

1. interface no Core, descrevendo o que o app precisa (ex.: `IIssPositionProvider`)
2. implementação no Web, em `Meridian.Web/Integrations/<Serviço>/`
3. registro no DI pela interface
4. `HttpClient` via `IHttpClientFactory` (typed client), com timeout definido
5. falha do serviço externo não derruba a página: a UI mostra que o dado está indisponível

## Configuração e segredos

- configurações tipadas com `IOptions<T>` e validação na inicialização
- chaves de API **nunca** no código nem em `appsettings*.json` versionado
- em desenvolvimento: `dotnet user-secrets`; em produção: variáveis de ambiente
- ao adicionar uma configuração nova, documentar no README como configurá-la

## Limites de tamanho

- uma classe por arquivo (exceto records pequenos relacionados)
- arquivo `.cs` acima de ~300 linhas ou componente `.razor` acima de ~200 linhas: dividir
