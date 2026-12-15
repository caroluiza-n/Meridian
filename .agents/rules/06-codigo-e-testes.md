# 06: Código e Testes

> Conexão: ponto de entrada em [AGENTS.md](../../AGENTS.md).

## Estilo C#

- `Nullable` habilitado; nada de `!` para silenciar aviso sem justificar em comentário
- `PascalCase` para tipos, métodos e propriedades; `camelCase` para variáveis locais e parâmetros; `_camelCase` para campos privados
- métodos assíncronos terminam em `Async` e recebem `CancellationToken` quando fazem I/O
- I/O sempre assíncrono; cálculos puros do Core são síncronos
- tipos imutáveis por padrão: `record` / `readonly record struct` para valores (coordenadas, ângulos, resultados)
- file-scoped namespaces e `using` no topo; nada de nome totalmente qualificado no meio do código
- sem números mágicos: constantes astronômicas com nome e fonte (`const double SynodicMonthDays = 29.530588861; // Meeus, ch. 49`)
- XML doc em todo tipo e método público do Core

## Testes

- projeto `Meridian.Core.Tests`, espelhando as pastas do Core (`Moon/`, `Sun/`...)
- nome: `Method_Scenario_ExpectedResult`
  - ex.: `Calculate_FullMoonOf2024Jan25_ReturnsIlluminationAbove99Percent`
- estrutura Arrange / Act / Assert
- `[Theory]` com `[InlineData]` para vários valores de referência do mesmo cálculo
- assertions do próprio xUnit (sem FluentAssertions, para não adicionar dependência)
- teste não depende de relógio, rede ou ordem de execução
- testes do Web (componentes ou integrações) só quando houver lógica que justifique; decidir caso a caso

## Comandos

```powershell
dotnet build
dotnet test
dotnet run --project src/Meridian.Web
```
