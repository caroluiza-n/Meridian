# 01: Fase da Lua

Status: implementada

## O que faz

Para um instante qualquer (por padrão, agora), o app mostra:

- o nome da fase atual da Lua (ex.: "Waxing Crescent")
- a porcentagem da Lua iluminada (ex.: "43%")
- se a Lua está crescendo ou minguando
- a idade da Lua: dias desde a última lua nova
- data e hora da próxima lua nova e da próxima lua cheia, no fuso do usuário

Nesta funcionalidade a localização não é usada: a fase da Lua é a mesma para todo o planeta no mesmo instante. Só o horário exibido muda com o fuso.

## Conceito de astronomia

**Por que a Lua tem fases.** A Lua não tem luz própria: metade dela está sempre iluminada pelo Sol. Conforme ela gira em torno da Terra, vemos uma parte maior ou menor dessa metade iluminada.

- **Lua nova (*new moon*)**: a Lua está entre a Terra e o Sol. A face iluminada está virada para o outro lado e não a vemos.
- **Quarto crescente (*first quarter*)**: a Lua andou um quarto da volta; vemos metade do disco iluminado, à tarde e no começo da noite.
- **Lua cheia (*full moon*)**: a Terra está entre o Sol e a Lua; vemos a face iluminada inteira, a noite toda.
- **Quarto minguante (*last quarter*)**: metade iluminada de novo, mas o outro lado, visível na madrugada.

Entre essas quatro fases principais há as intermediárias: crescente (*crescent*, menos da metade iluminada) e gibosa (*gibbous*, mais da metade). "Crescente" e "minguante" no sentido de crescendo (*waxing*) ou diminuindo (*waning*).

**Mês sinódico (*synodic month*).** É o tempo de uma lua nova até a seguinte: em média 29,53 dias. É mais longo que a volta da Lua em torno da Terra (27,3 dias) porque, enquanto isso, a Terra também andou em volta do Sol, e a Lua precisa andar um pouco mais para voltar à mesma posição em relação ao Sol.

**Por que não basta dividir por 29,53.** A órbita da Lua é uma elipse e sofre a influência do Sol, então a duração real de cada mês varia entre cerca de 29,2 e 29,8 dias. Contar a partir de uma lua nova conhecida usando só a média erra o horário das fases em até cerca de 14 horas. Por isso usamos o método do Meeus, que aplica correções a essa média.

**Data juliana (*Julian Date*).** Astrônomos contam o tempo como um número contínuo de dias desde 1º de janeiro de 4713 a.C., ao meio-dia. Isso elimina meses, anos bissextos e fusos dos cálculos: a diferença entre duas datas vira uma subtração simples. Exemplo: 1º de janeiro de 2000 ao meio-dia UTC é o dia juliano 2451545,0.

## Algoritmo e fonte

| Parte | Método | Fonte |
| --- | --- | --- |
| Data juliana | conversão de data gregoriana para JD | Meeus, *Astronomical Algorithms*, 2ª ed., cap. 7 |
| Instantes das fases principais (nova, quartos, cheia) | fase média + correções periódicas | Meeus, cap. 49 |
| Fração iluminada | método de menor precisão, com os ângulos D, M e M′ | Meeus, cap. 48 (eq. 48.4 e 48.1) |
| Crescendo ou minguando | posição no ciclo entre a lua nova anterior e a próxima | derivado do cap. 49 |
| ΔT (conversão de TT para UTC) | polinômios por período | Espenak e Meeus, *Five Millennium Canon of Solar Eclipses*, publicado pela NASA em "Polynomial Expressions for Delta T" |

**Precisão esperada:**

- instantes das fases: erro menor que **1 minuto** entre 1900 e 2150
- fração iluminada: erro menor que **1 ponto percentual**
- período suportado: **1900 a 2150**, limitado pelo ΔT; fora dele o cálculo lança `ArgumentOutOfRangeException`
- a UI mostra horários em minutos e a fração em porcentagem inteira, coerente com essa precisão

**ΔT (diferença entre Tempo Terrestre e UTC).** O cap. 49 devolve instantes em Tempo Terrestre (TT), um tempo uniforme usado em cálculos astronômicos. Ele está cerca de 69 segundos à frente do UTC hoje, porque a rotação da Terra é irregular e ficou mais lenta. Subtraímos o ΔT do resultado para obter UTC (e somamos ao calcular a fração iluminada). Os valores depois de 2005 são previsões feitas em 2004: para 2024 dão cerca de 74 s, contra cerca de 69 s medidos, uma diferença bem abaixo do minuto exibido.

## Entradas e saídas

**Entrada:** um `DateTimeOffset` (convertido para UTC na entrada).

**Saída** (nomes provisórios):

```text
JulianDate                 Time/JulianDate.cs          a partir de DateTimeOffset e de volta
MoonPhaseCalculator        Moon/MoonPhaseCalculator.cs
  Calculate(instant, timeZone)  ->  MoonPhaseInfo   (timeZone só define o dia do calendário)
  NextPhase(instant, MoonPhaseKind) -> DateTimeOffset   (nova, quarto crescente, cheia, quarto minguante)

MoonPhaseInfo (record)
  Instant              DateTimeOffset  instante consultado (UTC)
  Phase                MoonPhaseName   uma das 8 fases
  IlluminatedFraction  double          0 a 1
  IsWaxing             bool
  AgeDays              double          dias desde a última lua nova
  PreviousNewMoon      DateTimeOffset  UTC
  NextNewMoon          DateTimeOffset  UTC
  NextFullMoon         DateTimeOffset  UTC
```

Não há caso "sem resposta": sempre existe uma fase e sempre existe uma próxima lua nova e cheia.

## Decisão: nome da fase principal no dia em que ela acontece

As quatro fases principais são **instantes**, não períodos (a lua cheia acontece, por exemplo, às 17:54 UTC). Decidido em 16/12/2026 (opção A, convenção do USNO):

- se o instante de uma fase principal cai no **mesmo dia do calendário do usuário** que a consulta, o nome é o da fase principal ("New Moon", "First Quarter", "Full Moon", "Last Quarter")
- nos outros dias, o nome é o da fase intermediária, definida pelas fases principais anteriores e seguintes:

| Entre | Nome |
| --- | --- |
| lua nova e quarto crescente | Waxing Crescent |
| quarto crescente e lua cheia | Waxing Gibbous |
| lua cheia e quarto minguante | Waning Gibbous |
| quarto minguante e lua nova | Waning Crescent |

Exemplos do USNO: no dia 25/01/2024 (lua cheia às 17:54 UTC) o nome é "Full Moon"; no dia 18/01/2024 (quarto crescente às 03:52 UTC) o USNO devolve "Waxing Gibbous" porque usa a fase do fim do dia. **Nós mostramos "First Quarter" nesse dia**, que é a regra acima, mais simples de explicar.

Para saber qual é "o dia", o Core recebe o fuso do usuário (`TimeZoneInfo`). Ele só é usado para definir os limites do dia; nenhum horário é devolvido convertido. Essa exceção está registrada na Regra 3 de [04-calculos-astronomicos.md](../../.agents/rules/04-calculos-astronomicos.md).

Opção descartada: dividir o ciclo em 8 fatias iguais (cerca de 3,7 dias cada), que faria o app dizer "Full Moon" por 3 a 4 dias.

## Critérios de aceite

- [x] `JulianDate` converte `DateTimeOffset` para data juliana e de volta, batendo com todos os valores da tabela de referência
- [x] os instantes de lua nova, quarto crescente, lua cheia e quarto minguante batem com o USNO dentro de 1 minuto, para todos os casos da tabela
- [x] o ΔT bate com os valores medidos publicados pela NASA (1970 a 2005) dentro de 1 segundo e não salta nas trocas de polinômio
- [x] a fração iluminada é menor que 1% na lua nova, maior que 99% na lua cheia e fica entre 45% e 55% nos quartos
- [x] `IsWaxing` é verdadeiro entre a lua nova e a cheia e falso entre a cheia e a lua nova seguinte
- [x] a consulta feita no instante exato de uma lua nova devolve a lua nova **seguinte** como `NextNewMoon`
- [x] a virada de ano e o 29 de fevereiro funcionam
- [x] o nome da fase segue a regra da seção "Decisão" e bate com todos os casos da tabela "Nome da fase", inclusive os que mudam com o fuso
- [x] a página inicial mostra fase, porcentagem, idade e as próximas lua nova e cheia no fuso do navegador, conferida no navegador
- [x] `dotnet build` com 0 avisos e `dotnet test` verde

## Valores de referência para testes

Consultados na API do USNO (Astronomical Applications Department, U.S. Naval Observatory) em 16/12/2026. Os horários do USNO estão em UT e arredondados para o minuto.

### Data juliana

| Instante (UTC) | JD esperado | Tolerância | Fonte |
| --- | --- | --- | --- |
| 2000-01-01 12:00 | 2451545.0 | 1e-6 | USNO; época J2000 (IAU) |
| 1957-10-04 19:26:24 | 2436116.31 | 1e-6 | USNO; Meeus, Exemplo 7.a (lançamento do Sputnik 1) |
| 1987-06-19 12:00 | 2446966.0 | 1e-6 | USNO; Meeus, tabela do cap. 7 |
| 1900-01-01 00:00 | 2415020.5 | 1e-6 | USNO |
| 1600-12-31 00:00 | 2305812.5 | 1e-6 | USNO; Meeus, tabela do cap. 7 (ano bissexto secular) |

### Instantes das fases (tolerância: 1 minuto)

| Fase | Instante esperado (UTC) | Observação |
| --- | --- | --- |
| Lua nova | 1977-02-18 03:37 | Meeus, Exemplo 49.a (3h37m42s TT); USNO |
| Lua nova | 2000-01-06 18:14 | USNO |
| Lua nova | 2024-01-11 11:57 | USNO |
| Quarto crescente | 2024-01-18 03:52 | USNO |
| Lua cheia | 2024-01-25 17:54 | USNO |
| Quarto minguante | 2024-02-02 23:18 | USNO |
| Lua nova | 2024-12-30 22:27 | USNO; virada de ano |
| Lua cheia | 2025-01-13 22:27 | USNO; primeira do ano seguinte |
| Lua nova | 2026-12-09 00:52 | USNO |
| Quarto crescente | 2026-12-17 05:42 | USNO |
| Lua cheia | 2026-12-24 01:28 | USNO |

### Cenários de consulta

| Consulta (UTC) | Esperado | Por quê |
| --- | --- | --- |
| 2024-02-29 12:00 | próxima nova 2024-03-10 09:00; próxima cheia 2024-03-25 07:00; minguando (a cheia foi em 24/02) | ano bissexto |
| 2024-12-31 12:00 | anterior nova 2024-12-30 22:27; próxima cheia 2025-01-13 22:27; crescendo | virada de ano |
| 2024-01-11 11:57 (instante da lua nova) | próxima nova é a de 2024-02-09 22:59 | não devolver o próprio instante |
| 2024-01-25 17:54 | fração maior que 0,99; deixa de crescer | lua cheia |

### Nome da fase

| Consulta | Fuso | Nome esperado | Por quê |
| --- | --- | --- | --- |
| 2024-01-25 08:00 UTC | UTC | Full Moon | cheia às 17:54 do mesmo dia |
| 2024-01-18 20:00 UTC | UTC | First Quarter | quarto crescente às 03:52 do mesmo dia |
| 2024-01-20 12:00 UTC | UTC | Waxing Gibbous | entre o quarto crescente e a cheia |
| 2024-01-14 12:00 UTC | UTC | Waxing Crescent | entre a nova (11/01) e o quarto crescente (18/01) |
| 2024-01-29 12:00 UTC | UTC | Waning Gibbous | entre a cheia (25/01) e o quarto minguante (02/02) |
| 2024-02-06 12:00 UTC | UTC | Waning Crescent | entre o quarto minguante (02/02) e a nova (09/02) |
| 2026-12-23 23:00 UTC | America/Sao_Paulo | Full Moon | a cheia de 24/12 01:28 UTC é 23/12 22:28 em São Paulo |
| 2026-12-23 23:00 UTC | UTC | Waxing Gibbous | o mesmo instante, mas em UTC ainda é dia 23 e a cheia é no dia 24 |
| 2026-12-24 12:00 UTC | America/Sao_Paulo | Waning Gibbous | em São Paulo a cheia foi no dia anterior |
| 2026-12-24 12:00 UTC | UTC | Full Moon | em UTC a cheia é no dia 24 |

## Fora do escopo

- nascer e pôr da Lua, e onde ela está no céu (funcionalidade 4)
- localização do observador (funcionalidade 2)
- imagem realista da Lua; nesta funcionalidade basta um desenho simples ou um ícone por fase
- eclipses, superlua e lua azul
- explicação por IA (fase 3 do roadmap)
- datas antes de 1900 ou depois de 2150 (fora do período do ΔT implementado)

## Notas da implementação

### Core (16/12/2026)

- **ΔT entrou nesta funcionalidade**, ao contrário do plano inicial. Sem ele, todas as fases saíam de 42 a 111 segundos atrasadas em relação ao USNO, muito perto do limite de 2 minutos. Com ele, a diferença ficou entre -18 e +35 segundos, dentro do arredondamento do USNO para o minuto, e a tolerância dos testes caiu para 1 minuto.

| Fase | USNO | Sem ΔT | Com ΔT |
| --- | --- | --- | --- |
| Lua nova 1977-02-18 | 03:37 | +42 s | -6 s |
| Lua nova 2000-01-06 | 18:14 | +46 s | -18 s |
| Lua nova 2024-01-11 | 11:57 | +92 s | +18 s |
| Quarto crescente 2024-01-18 | 03:52 | +106 s | +33 s |
| Lua cheia 2024-01-25 | 17:54 | +70 s | -4 s |
| Quarto minguante 2024-02-02 | 23:18 | +72 s | -2 s |
| Lua nova 2024-12-30 | 22:27 | +60 s | -14 s |
| Lua cheia 2025-01-13 | 22:27 | +65 s | -9 s |
| Lua nova 2026-12-09 | 00:52 | +61 s | -14 s |
| Quarto crescente 2026-12-17 | 05:42 | +111 s | +35 s |
| Lua cheia 2026-12-24 | 01:28 | +84 s | +8 s |

- `MoonPhaseInstants.At` recebe o número **inteiro** da lunação e soma a fração da fase internamente, em vez do "k" fracionário do livro, para evitar chamadas com fração errada.
- Conferência no dia: para 16/12/2026 12:00 UTC o Meridian calcula 42,7% iluminada; o USNO publica 43% para o dia.

### Interface (16/12/2026)

- página inicial "Tonight's Moon", com visual inspirado em um mockup de app (vidro fosco, títulos serifados, cards arredondados); a foto da Lua aparece inteira, com as informações num card logo abaixo e paleta "noite e luar": azul-noite profundo, vidro fosco e destaque dourado-prateado
- a Lua é uma **foto real**: mosaico da face visível feito pela sonda LRO (*Lunar Reconnaissance Orbiter*), "Moon LROC WAC Nearside Mosaic" do USGS, crédito NASA/Goddard Space Flight Center/Arizona State University, domínio público. O arquivo em `wwwroot/images/moon-lro-nearside.jpg` foi reduzido para 960 px (JPEG, ~140 KB)
- a fase é desenhada sobre a foto com uma máscara SVG (`Components/Moon/MoonDiskGeometry.cs`): o lado iluminado fica entre a borda do disco e o terminador, que é meia elipse de semieixo horizontal `r·|2k − 1|` (k = fração iluminada); o lado noturno aparece bem escuro, como a luz cinérea (*earthshine*). É só apresentação: a fração e o sentido vêm do Core
- blocos da tela (`Components/Moon/`): `MoonHero` (foto, nome da fase, % iluminada e uma frase explicando a fase), `MoonStats` (iluminada, idade, crescendo ou minguando, contagem até a cheia), `MoonCycleTrack` (barra do ciclo de lua nova a lua nova com os quartos e a cheia marcados) e `UpcomingPhases` (as próximas quatro fases principais com miniatura, data e contagem regressiva)
- as posições na barra do ciclo usam propriedades CSS customizadas no atributo `style` (`--position`, `--progress`), porque dependem dos dados; cores e espaçamentos continuam nos tokens
- o fuso vem do navegador (`Intl.DateTimeFormat`), por JS interop isolado em `Integrations/Browser/`, atrás da interface `IUserTimeZoneProvider` do Core; se não for possível ler, usa UTC e a tela mostra o fuso usado
- o "agora" vem de `TimeProvider`, injetado, para permitir testes no futuro
- a Lua é desenhada como se vê do hemisfério norte, e a tela diz isso; no hemisfério sul ela aparece espelhada (registrado como ideia no roadmap)
- tokens `--meridian-*` em `wwwroot/app.css`; barra lateral do template trocada por um cabeçalho simples; páginas de exemplo (Counter, Weather) e `NavMenu` removidos
- conferido no navegador em 16/12/2026, em desktop (800 px) e celular (375 px, sem rolagem horizontal): Waxing Crescent, 47%, 7,8 dias; quarto crescente 17/12 02:42, cheia 23/12 22:28, quarto minguante 30/12 15:59, nova 07/01 17:24, em São Paulo. Na primeira versão, conferida contra o USNO, a cheia e a nova deram os mesmos instantes (24/12 01:28 UTC e 07/01 20:24 UTC)
