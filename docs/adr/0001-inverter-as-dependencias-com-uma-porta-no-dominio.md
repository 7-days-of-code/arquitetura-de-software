# 0001 — Inverter as dependências com uma porta declarada no domínio

- **Data:** 2026-03-06
- **Status:** aceita

## Contexto

O `Program.cs` herdado lia o CSV, calculava os preços, imprimia a comanda e gravava o arquivo de saída — tudo no mesmo `Main`. A consequência prática não era estética: **testar a regra do combo exigia um arquivo no disco**. Cada teste precisava montar um CSV, e um teste podia sujar o estado do outro.

O Zé já havia falado em trocar o CSV por um banco "quando sobrar dinheiro". Nenhuma data, nenhuma garantia. As forças em jogo:

- as regras de preço mudam várias vezes por ano, e são o que dói errar;
- o armazenamento mudará no máximo uma vez, talvez nunca;
- a cantina está em produção e não pode parar.

## Decisão

O domínio declara uma interface `IRepositorioDePedidos` dizendo **de que precisa**, e os adaptadores se viram para cumpri-la. A interface mora em `Dominio/`, não em `Infra/`.

## Alternativas consideradas

**Deixar como estava e só escrever testes.** Era o caminho mais curto, e por um tempo foi o que fizemos — o teste de caracterização do Dia 1 veio antes de qualquer mudança. Mas um teste que precisa de arquivo continua lento e frágil; ele protege contra regressão sem tornar a mudança mais barata. Rejeitada por resolver metade do problema.

**Pôr a interface em `Infra/`, junto do adaptador.** É o que a maioria dos projetos faz, e parece igual. Não é: o domínio passaria a fazer `using Cantina.Infra` para enxergar o contrato, e a dependência continuaria apontando para fora — só com mais cerimônia. Rejeitada porque não inverte nada.

**Ir direto para um banco de dados e um ORM.** Resolveria o "quando sobrar dinheiro" de uma vez. Rejeitada por trocar um acoplamento por outro, maior: as regras passariam a depender do mapeamento do ORM, e o Zé não pediu banco — ele pediu que a conta fechasse.

## Consequências

**Melhorou.** Testar a regra de preço não encosta em disco. O `ServicoDeComandasTests` monta o cenário com um falso de dez linhas, e a suíte inteira roda em menos de um segundo. Quando o banco chegar, é um arquivo novo em `Infra/` e uma linha trocada no `Program`.

**Piorou.** Há uma indireção que não existia: para seguir o caminho do dado, quem lê precisa entender que `IRepositorioDePedidos` tem duas implementações e que quem escolhe é o `Program`. São mais arquivos e um conceito a mais para alguém novo no projeto. Esse custo é real, e foi aceito em troca de mudanças de regra baratas.

**Vigilância.** A regra não se mantém sozinha. `ArquiteturaTests.O_dominio_nao_conhece_a_infraestrutura` faz a violação falhar no CI.
