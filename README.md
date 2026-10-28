# 7 Days of Code: Arquitetura de Software 🧭

## 📐 Dia 07: O antes e o depois

A **Cantina do Zé** é um programa que funciona e atende clientes de verdade. No Dia 1 ela era um `Program.cs` de 420 linhas que ninguém queria abrir — e 152 dessas linhas não rodavam. Sete dias depois, a mudança que dava medo entra em um arquivo novo.

Este README conta como, e o que custou.

---

## O problema original

Um `Main` com sete responsabilidades. Não é questão de estilo: a regra do desconto de combo estava **dentro do laço que também imprimia a comanda, somava o faturamento e gravava o arquivo**. Mexer no percentual exigia entender o laço inteiro.

| # | Responsabilidade | Linhas no `Program.cs` do Dia 1 |
|---|---|---|
| 1 | Ler o arquivo CSV do disco | 50–68 |
| 2 | Quebrar cada linha em campos | 87–93 |
| 3 | Converter texto em número | 113–114 |
| 4 | Descobrir o tipo do item pelo nome | 120–146 |
| 5 | Calcular subtotal, desconto e total | 117–179 |
| 6 | Formatar e imprimir a comanda | 99–185 |
| 7 | Montar e gravar o `comandas.csv` | 76, 189–194, 242–251 |

As faixas **se sobrepõem**, e é esse o problema: a linha 117 (`sub = sub + v`) está no meio do laço que também imprime o item e descobre a categoria dele. Não dá para apontar onde uma responsabilidade termina e a outra começa.

E um campo estático `x2` acumulando contagem entre iterações — o programa dava números diferentes se rodasse duas vezes no mesmo processo.

### E 36% do arquivo não rodava

Uma região chamada `LEGADO ANTIGO`, 152 linhas, com o recado de não apagar porque alguém tentou refatorar em 2022 e saiu da empresa no meio. Lá dentro: `CalcSub` e `CalcSub2` quase idênticos, um `TemCombo` repetindo a regra do combo que o `Main` também tinha inline, `Moeda` e `MoedaAntiga` formatando dinheiro de dois jeitos, e uma ordenação em bubble sort ao lado do `OrderByDescending` que o `Main` de fato usava.

Mais um relatório por categoria e uma exportação para TXT, as duas desligadas por flag, cada uma com sua própria cópia da descoberta de categoria. A regra de qual item é salgado existia **três vezes** no arquivo.

Isso tudo foi apagado entre os Dias 2 e 5 — não por capricho de limpeza, mas porque o trabalho que o Rogerio deixou pela metade é exatamente o que o Dia 2 fez, agora com teste. Código morto só é inofensivo enquanto ninguém acredita nele.

## As setas

**Antes.** As regras de preço dependiam do formato do arquivo. Para calcular um desconto, era preciso ter um CSV.

```
  Program.cs  (420 linhas)
  ┌─────────────────────────────────────┐
  │  lê CSV → converte → calcula →      │
  │  imprime → grava                    │   ──→  System.IO
  │        (tudo no mesmo Main)         │
  ├─────────────────────────────────────┤
  │  LEGADO ANTIGO: 152 linhas que      │
  │  ninguém chama, com uma segunda     │
  │  cópia da regra do combo            │
  └─────────────────────────────────────┘
```

**Depois.** O domínio está no centro e não aponta para ninguém. Quem conhece o CSV é a borda.

```
         Program.cs  (monta as peças e apresenta)
              │
              ▼
      ServicoDeComandas            Infra/
       (Aplicacao)            RepositorioDePedidosCsv
              │               RepositorioDePedidosEmMemoria
              │                        │
              ▼                        │ implementa
      ┌───────────────────────┐        │
      │       Dominio/        │ ◀──────┘
      │  Pedido   Item        │
      │  Comanda  Fidelidade  │   a seta chega, não sai:
      │  Calculos ResumoDoDia │   a interface IRepositorioDePedidos
      │  IRepositorioDePedidos│   é declarada AQUI
      └───────────────────────┘
```

A inversão não está em existir uma interface — está em **onde ela mora**. Se `IRepositorioDePedidos` estivesse em `Infra/`, o domínio faria `using Cantina.Infra` para enxergá-la, e a dependência continuaria apontando para fora, só com mais cerimônia. É o assunto do [ADR 0001](docs/adr/0001-inverter-as-dependencias-com-uma-porta-no-dominio.md).

## O cronômetro

A pergunta medida nos dois extremos foi sempre a mesma: *onde eu mexo para mudar o preço do combo?*

| | Tempo | Como foi |
|---|---|---|
| **Dia 1** | 4 minutos | Achar `DESC` foi rápido; o resto do tempo foi para ter certeza de que `DESCONTO_COMBO`, logo abaixo, não valia em nenhum caminho vivo |
| **Dia 7** | 10 segundos | `Dominio/Calculos.cs`. O nome do arquivo responde, o teste ao lado diz qual é o percentual hoje, e não existe segunda cópia para conferir |

E a pergunta que o Dia 1 nem conseguia fazer — *onde eu mexo para criar um desconto novo?* — virou um arquivo novo: `Dominio/Fidelidade.cs`.

## Os sete dias

| Dia | O que entrou | Testes |
|---|---|---|
| 1 | Teste de caracterização e o mapa das responsabilidades | 4 |
| 2 | As contas viram métodos puros, e a região morta começa a cair | 24 |
| 3 | `Item` e `Pedido`: a regra passa a morar junto do dado | 32 |
| 4 | `IRepositorioDePedidos` nasce no domínio e as setas invertem | 37 |
| 5 | Dois adaptadores para a mesma porta, com teste de contrato | 45 |
| 6 | O cupom de fidelidade — a mudança que doía, e 4 testes de arquitetura | **55** |
| 7 | ADRs, este README e `Calculos` para dentro de `Dominio/` | 55 |

O commit de cada dia está na branch `solucao-dia-N`. Vale ler os diffs em sequência: o do Dia 4 é o que muda o desenho, e o do Dia 6 é o que cobra a conta.

## A prova de que foi refatoração

O teste de caracterização do Dia 1 gravou a saída do programa inteiro, byte a byte. Ele atravessou os Dias **2, 3, 4 e 5 sem que uma vírgula mudasse** — e é só isso que separa refatoração de reescrita.

No Dia 6 ele quebrou, porque o cupom é comportamento novo. O diff mostrou exatamente o escopo: os quatro pedidos da Ana Clara mudaram, e Bruno, Carla e Diego saíram idênticos. Atualizar a linha de base foi legítimo porque havia uma mudança de regra documentada para apontar.

## Decisões registradas

- [ADR 0001 — Inverter as dependências com uma porta declarada no domínio](docs/adr/0001-inverter-as-dependencias-com-uma-porta-no-dominio.md)
- [ADR 0002 — Manter o adaptador em memória no código de produção](docs/adr/0002-um-adaptador-em-memoria-no-codigo-de-producao.md)
- [ADR 0003 — Testar o desenho, e não só o comportamento](docs/adr/0003-testar-o-desenho-e-nao-so-o-comportamento.md)

Cada um tem a seção de **consequências** dividida em "melhorou" e "piorou". Toda decisão piora alguma coisa; dizer isso em voz alta fortalece a decisão.

---

## 🩹 O que ainda está ruim

Todo sistema tem dívida. Esta é a da Cantina, em ordem de quanto incomoda:

**1. A categoria do item é descoberta por `Contains` no nome.** `Calculos.Categoria("Coxinha")` devolve `"salgado"` porque a palavra está na lista. Um produto novo entra na categoria errada **em silêncio** — nada quebra, o número só sai errado. Saiu do laço e virou código testável, o que é avanço; a fragilidade continua inteira. O certo seria a categoria vir do cadastro do produto, e isso implica um conceito que a Cantina não tem.

**2. Não existe nada verificando o dinheiro de ponta a ponta.** O arredondamento do cupom está em `Fidelidade` e tem teste, mas ninguém garante que *a soma dos totais é igual ao faturamento do resumo* para qualquer entrada. É o tipo de invariante que um teste baseado em propriedades pegaria, e um teste de exemplo não pega.

**3. `ResumoDoDia` recalcula tudo a cada acesso de propriedade.** `Faturamento` percorre as comandas, `ItensVendidos` percorre de novo. Com sete pedidos é irrelevante.

**4. O erro de CSV malformado some.** O adaptador ignora linha que não dá para converter. A Cantina fecha o dia com faturamento menor e ninguém é avisado. Falha silenciosa é pior que falha ruidosa.

**5. Os testes de arquitetura cobrem quatro regras, não "a arquitetura".** Um domínio anêmico, com a lógica toda vazada para o serviço, passaria pelos quatro sem reclamar.

## 📈 O que quebra com 10× mais pedidos

Hoje são 7 pedidos num CSV. Com 70 mil, nesta ordem:

| O que quebra | Por quê | Onde o desenho atual ajuda |
|---|---|---|
| **Memória** | `BuscarTodos()` devolve a lista inteira de uma vez | A assinatura está em **um** lugar. Virar `IAsyncEnumerable` ou receber um filtro de período é mexer na porta e nos dois adaptadores — não em `Pedido`, `Fidelidade` ou `Calculos` |
| **`ResumoDoDia`** | Várias passagens sobre a coleção toda | Calcular em uma passagem é mudança interna de uma classe, sem alterar assinatura pública |
| **`Fidelidade.ClientesComCupom`** | Agrupa todos os pedidos em memória para contar por cliente | Aqui a conta vira consulta: um `GROUP BY cliente` no banco. É exatamente o caso em que o adaptador precisa oferecer um método novo na porta — e o teste de contrato obriga as duas implementações a concordarem |
| **O CSV** | Arquivo texto de 70 mil linhas relido inteiro | É o cenário para o qual o ADR 0001 foi escrito: arquivo novo em `Infra/`, uma linha trocada no `Program`, domínio intocado |

O que **não** quebra: as regras de preço. Combo e cupom são funções de valores, não dependem de volume, e os testes delas rodam sem disco.

---

## Como rodar

```bash
cd Cantina && dotnet run -- pedidos.csv
```

```bash
cd Cantina.Tests && dotnet test
```

## Estrutura

```
Cantina/
  Program.cs              monta as peças e apresenta — o único que conhece todo mundo
  Dominio/                as regras do negócio; não lê, não grava, não imprime
    Item.cs  Pedido.cs  Comanda.cs  Fidelidade.cs
    Calculos.cs  ResumoDoDia.cs
    IRepositorioDePedidos.cs      a porta, declarada aqui de propósito
  Aplicacao/
    ServicoDeComandas.cs  orquestra o dia; recebe a porta pelo construtor
  Infra/
    RepositorioDePedidosCsv.cs        o adaptador de produção
    RepositorioDePedidosEmMemoria.cs  o que prova que a troca é real
Cantina.Tests/            55 testes, nenhum deles precisa de disco
docs/adr/                 as três decisões discutíveis, com o que piorou
MAPA.md                   o mapa do Dia 1 e o cronômetro
```

---

## ⚠️ Não existe gabarito

Em refatoração não há uma resposta certa. Esta solução é **uma** resposta possível. Se o seu desenho ficou diferente, os testes passam e o cupom do Dia 6 entrou sem abrir o leitor de CSV, ele está certo.

O que vale medir não é a semelhança com este repositório, é se a **próxima mudança ficou barata**.
