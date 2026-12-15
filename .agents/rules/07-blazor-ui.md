# 07: Blazor e Interface

> Conexão: ponto de entrada em [AGENTS.md](../../AGENTS.md).

## Componentes

- componentes ficam em `Components/`, agrupados por assunto (`Components/Moon/`, `Components/Sky/`)
- páginas (`Components/Pages/`) só montam a tela: buscam dados nos serviços e passam para componentes menores
- **nenhum** cálculo astronômico em `.razor`; a lógica fica no Core
- estilo por componente com CSS isolation (`Componente.razor.css`)
- sem estilo inline; cores e espaçamentos via variáveis CSS (`--meridian-*`) definidas em um único arquivo
- páginas de exemplo do template (Counter, Weather) são removidas quando a primeira tela real existir

## Visual

- tema escuro por padrão: é um app para usar à noite, olhando o céu
- contraste adequado para leitura (WCAG AA)
- considerar um "modo visão noturna" em vermelho no futuro (preserva a adaptação do olho ao escuro); registrar no roadmap antes de fazer

## Dados na tela

- todo horário é exibido no fuso do usuário, com o fuso indicado
- toda direção no céu dita de forma que um leigo entenda: ponto cardeal e altura ("sudeste, a meia altura no céu"), além dos graus
- quando um dado não estiver disponível (API fora, objeto abaixo do horizonte), dizer isso claramente em vez de esconder ou mostrar vazio
- precisão exibida coerente com a precisão do cálculo (ver [04-calculos-astronomicos.md](04-calculos-astronomicos.md))

## Acessibilidade e validação

- elementos interativos acessíveis por teclado e com texto alternativo em imagens
- toda mudança de UI é aberta no navegador antes de ser declarada pronta, inclusive em largura de celular
