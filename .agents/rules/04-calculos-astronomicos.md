# 04: Cálculos Astronômicos

> Conexão: ponto de entrada em [AGENTS.md](../../AGENTS.md).

Esta é a parte mais fácil de errar sem perceber: um sinal trocado ou graus no lugar de radianos produz um número plausível e errado. Estas regras existem para pegar esses erros.

## Regra 1: Fonte citada

- todo algoritmo tem a fonte no XML doc da classe ou método: livro e capítulo, ou URL oficial
- fonte principal: Jean Meeus, *Astronomical Algorithms*, 2ª edição
- outras fontes aceitas: USNO, JPL/NASA, IAU, *Explanatory Supplement to the Astronomical Almanac*
- não usar fórmula de blog ou fórum sem conferir com uma das fontes acima

```csharp
/// <summary>Calculates the Julian Date for a given UTC instant.</summary>
/// <remarks>Meeus, Astronomical Algorithms, 2nd ed., chapter 7.</remarks>
```

## Regra 2: Ângulos com tipo, não `double` solto

- ângulos são representados por um tipo próprio (ex.: `Angle`) que guarda o valor e deixa explícito se a conversão é de graus ou radianos
- **PROIBIDO** passar ângulo como `double` entre métodos públicos sem que o nome diga a unidade
- dentro de um cálculo, variáveis `double` de ângulo têm sufixo de unidade: `longitudeDeg`, `anomalyRad`
- `Math.Sin`, `Math.Cos` etc. recebem radianos: converter na hora, de forma visível
- ângulos normalizados para o intervalo esperado (0 a 360° ou -180 a 180°) logo após o cálculo

## Regra 3: Tempo sempre em UTC

- todo cálculo recebe `DateTimeOffset` e converte para UTC na entrada
- conversão para o fuso do usuário acontece **só na UI**
- **PROIBIDO** `DateTime.Now`, `DateTime.Today` ou `DateTimeKind.Local` no Core
- exceção: quando a regra depende do **dia do calendário** do usuário (ex.: nome da fase da Lua), o Core recebe um `TimeZoneInfo` explícito só para definir os limites do dia; os instantes devolvidos continuam em UTC
- a diferença entre TT e UT (ΔT) é documentada onde importar; se for ignorada, dizer isso e o erro aceito

## Regra 4: Convenções de coordenadas

- latitude: positiva ao norte, negativa ao sul
- longitude: positiva a **leste**, negativa a oeste (São Paulo ≈ -46,6°). Meeus usa a convenção oposta em alguns capítulos: converter na borda e comentar
- azimute: medido do **norte** (0°) em direção ao leste (90°). Meeus mede a partir do sul: converter e comentar
- altitude: positiva acima do horizonte

## Regra 5: Testes contra valores de referência

- todo cálculo tem testes com valores conhecidos, citando a origem no próprio teste:
  - exemplos resolvidos do Meeus (ex.: "Example 7.a")
  - JPL Horizons
  - eventos reais com data conhecida (lua cheia, solstício, eclipse)
- comparação sempre com tolerância explícita e justificada (`Assert.Equal(expected, actual, tolerance)`), nunca igualdade exata de `double`
- incluir casos de borda: virada de ano, ano bissexto, datas antes de 1582 se o algoritmo suportar, latitudes extremas (círculo polar, onde o Sol pode não nascer)
- **PROIBIDO** gerar o valor esperado rodando o próprio código e colando no teste

## Regra 6: Precisão declarada

- cada calculadora documenta a precisão esperada (ex.: "fase da Lua com erro menor que 1 hora entre 1900 e 2100")
- a UI não mostra mais precisão do que o cálculo tem (horário em minutos, não em segundos, se o erro é de minutos)
- quando um caso não tem resposta (Sol que não se põe no verão polar), o retorno modela isso (ex.: tipo nulo ou enum), em vez de devolver um horário falso
