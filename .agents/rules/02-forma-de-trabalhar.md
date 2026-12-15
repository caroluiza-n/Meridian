# 02: Forma de Trabalhar

> Conexão: ponto de entrada em [AGENTS.md](../../AGENTS.md).

Para tarefas triviais (corrigir um texto, renomear uma variável), usar bom senso e seguir direto.

## Regra 1: Uma funcionalidade por vez

- seguir a ordem do [ROADMAP](../../docs/ROADMAP.md); a funcionalidade atual está marcada lá
- não começar a próxima antes de a atual estar pronta (ver "Definição de pronto")
- ideias novas que surgirem no meio do caminho vão para a seção "Ideias" do roadmap, não para o código

## Regra 2: Spec antes do código

Toda funcionalidade começa com `docs/specs/NN-nome.md` usando o [template](../../docs/specs/README.md), contendo:

- o que a funcionalidade faz, do ponto de vista de quem usa o app
- o conceito de astronomia envolvido, explicado de forma simples (o projeto também serve para aprender)
- o algoritmo e a fonte usados
- critérios de aceite verificáveis e valores de referência para os testes
- o que fica **fora** do escopo

A spec é revisada com a usuária antes de implementar. Se, durante a implementação, a realidade divergir da spec, atualizar a spec.

## Regra 3: Pensar antes de codar

- explicitar suposições em vez de seguir em silêncio
- se o pedido tiver mais de uma interpretação, apresentar as opções e pedir decisão
- propor a alternativa mais simples quando existir
- **PROIBIDO** inventar nomes de arquivos, métodos, pacotes ou endpoints de API sem verificar que existem
- dados de astronomia (constantes, fórmulas, datas de eventos) vêm de fonte citável, nunca "de memória" sem conferência

## Regra 4: Simplicidade

- implementar só o que foi pedido; nada "para o futuro"
- sem abstração para código de uso único (três linhas parecidas são melhores que uma abstração precoce)
- sem tratamento de erro para cenários impossíveis; validar só nas bordas (entrada do usuário, APIs externas)
- pacote NuGet novo só com aprovação da usuária, explicando por que não dá para fazer sem ele

## Regra 5: Mudanças cirúrgicas

- tocar só as linhas necessárias para a tarefa
- preservar o estilo do arquivo
- não "melhorar" código vizinho não relacionado; se notar algo, avisar
- remover só o que a própria mudança deixou órfão

## Regra 6: Definição de pronto

Uma etapa só está pronta quando:

1. `dotnet build` termina com **0 erros e 0 avisos**
2. `dotnet test` está verde, incluindo os testes novos da funcionalidade
3. mudanças de UI foram abertas no navegador e o caminho feliz e as bordas foram conferidos
4. a spec está atualizada com o que foi realmente feito

Se algum item não pôde ser verificado, dizer isso claramente em vez de afirmar sucesso.

## Regra 7: Honestidade

- nunca declarar algo como pronto ou funcionando sem evidência
- relatório final separa: verificado, não verificado e pendente
- teste que falhou é reportado com a saída, nunca escondido ou "ajustado" para passar sem entender o motivo
- ao errar um valor de referência ou cálculo, explicar o erro (é parte do aprendizado)

## Regra 8: Ensinar enquanto implementa

O objetivo do projeto inclui a usuária aprender astronomia. Ao implementar algo:

- explicar o conceito astronômico em poucas linhas, em linguagem simples
- apontar onde o conceito aparece no código
- sugerir como conferir o resultado na vida real (ex.: "olhe a Lua hoje; deve estar crescente")
