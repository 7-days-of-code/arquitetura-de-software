# 0002 — Manter o adaptador em memória no código de produção

- **Data:** 2026-03-07
- **Status:** aceita

## Contexto

Com a porta do ADR 0001 no lugar, a Cantina ganhou dois adaptadores: `RepositorioDePedidosCsv`, que o programa usa de verdade, e `RepositorioDePedidosEmMemoria`, que guarda os pedidos numa `List`.

O segundo não é usado em produção. Ele vive em `Cantina/Infra/`, é compilado e distribuído junto com o resto — e a pergunta legítima é por que código que ninguém executa está dentro do projeto que vai para o ar.

## Decisão

O adaptador em memória fica no projeto de produção, e um **teste de contrato** (`RepositorioContratoTests`) roda a mesma bateria de asserções contra as duas implementações.

## Alternativas consideradas

**Deixar o adaptador em memória dentro do projeto de testes.** Tecnicamente funciona e mantém o binário de produção menor. Rejeitada por um motivo concreto: um duplo que mora no projeto de testes tende a virar um duplo *conveniente*. Ele passa a devolver o que o teste daquele dia precisa, e deixa de ser uma implementação honesta da porta. É assim que se chega naquela situação em que a suíte está verde e a produção quebra.

**Não ter o segundo adaptador.** A troca de armazenamento seria uma promessa não verificada: "dá para trocar" sem nada que prove. A segunda implementação é o que transforma a afirmação em fato — e foi ela que revelou, no Dia 5, que a conversão de `"18,50"` para `decimal` precisava morar no adaptador, porque o adaptador em memória não entrega texto.

**Usar uma biblioteca de mock para o repositório.** Rejeitada por fugir do ponto: um mock responde o que foi mandado responder. Ele serve para verificar interação, não para provar que a porta é cumprível por mais de uma tecnologia.

## Consequências

**Melhorou.** A troca de armazenamento é verificada por teste, não prometida. O teste de contrato pega divergência de comportamento entre adaptadores — o tipo de bug que, sem ele, só aparece em produção depois da migração. E o adaptador em memória é útil de verdade: é o que permite rodar a Cantina para demonstração sem preparar arquivo.

**Piorou.** Código não usado em produção dentro do pacote de produção. Em um sistema maior isso tem custo de tamanho e de superfície de manutenção, e alguém pode usar o adaptador em memória por engano no `Program`.

**Quando revisitar.** Se um dia o `Program` ganhar configuração para escolher o adaptador, usar o de memória por acidente deixa de ser improvável. Nesse momento vale um teste de arquitetura proibindo que o `Program` referencie `RepositorioDePedidosEmMemoria` fora de teste.
