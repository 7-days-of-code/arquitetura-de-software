# O que o `Program.cs` faz

São 420 linhas. Sete responsabilidades, todas no mesmo `Main` — e mais de um
terço do arquivo que não roda. É por isso que mexer nele dá medo: qualquer
alteração passa perto de todas as outras, e não é óbvio o que está vivo.

| # | Responsabilidade | Onde aparece |
|---|---|---|
| 1 | Ler o arquivo CSV do disco | linhas 50–68 |
| 2 | Quebrar cada linha em campos | linhas 87–93 |
| 3 | Converter texto em número | linhas 113–114 |
| 4 | Descobrir o tipo do item pelo nome | linhas 120–146 |
| 5 | Calcular subtotal, desconto e total | linhas 117–179 |
| 6 | Formatar e imprimir a comanda | linhas 99–185 |
| 7 | Montar e gravar o `comandas.csv` | linhas 76, 189–194, 242–251 |

Repare que as faixas **se sobrepõem**. A linha 117 (`sub = sub + v`) está no
meio do laço que também imprime o item e descobre a categoria dele. Não é
possível apontar onde uma responsabilidade termina e a outra começa, e é
exatamente isso que faz uma mudança pequena virar leitura do arquivo inteiro.

## O que não roda

| O que | Onde | Por quê |
|---|---|---|
| Relatório por categoria | 126–146, 227–241 | `RELATORIO_CATEGORIA = false` |
| Exportação para TXT | 152–159, 196–201, 253–263 | `EXPORTAR_TXT = false` |
| Rastros de depuração | espalhados | `DEBUG = false` |
| Região `LEGADO ANTIGO` | 268–419 | **152 linhas que o `Main` nunca chama** |
| Desconto por valor | 170–176 | comentado, com recado de não apagar |

São 152 das 420 linhas — **36% do arquivo** — em métodos que ninguém invoca.
E eles não são inofensivos: `CalcSub` e `CalcSub2` são quase idênticos,
`TemCombo` repete a regra do combo que o `Main` também tem inline, e
`Moeda`/`MoedaAntiga` formatam dinheiro de dois jeitos diferentes. Quem for
mexer na regra do combo tem **duas** cópias dela para achar, e só uma importa.

## As três coisas que eu teria medo de mexer

1. **A regra do combo.** Ela está no meio do laço que imprime, misturada com
   `Console.WriteLine` — e tem uma segunda cópia em `TemCombo`, na região
   morta. Mudar o percentual exige entender o laço inteiro e decidir se a
   outra cópia conta.
2. **A descoberta do tipo do item.** É feita procurando palavra no nome
   (`n.Contains("coxinha")`), e existe **três vezes** no arquivo: como três
   `bool` no laço, como cadeia de `else if` no relatório desligado, e de novo
   dentro de `TemCombo`. Um produto novo entra errado em silêncio, e em três
   lugares diferentes.
3. **O contador `x2`.** É campo estático e vai sendo somado dentro do laço.
   Rodar o fluxo duas vezes no mesmo processo dá números diferentes.

## O cronômetro

Quanto tempo levei para responder *"onde eu mexo para mudar o preço do combo?"*

- **Dia 1:** 4 minutos — achei `DESC` na linha 166 rápido, mas levei o resto do
  tempo para ter certeza de que `DESCONTO_COMBO`, logo abaixo, não era usado
  em nenhum caminho vivo.
- **Dia 6:** 10 segundos — `Calculos.Desconto`. O nome do arquivo responde a
  pergunta, o teste ao lado diz qual é o percentual hoje, e não existe segunda
  cópia da regra para conferir.

E a pergunta que o Dia 1 nem conseguia fazer — *"onde eu mexo para criar um
desconto novo?"* — tem resposta de arquivo novo: `Dominio/Fidelidade.cs`. No
Dia 1 ela significaria escolher entre mexer no laço que imprime ou terminar o
trabalho que o Rogerio deixou pela metade.

## O que foi apagado pelo caminho

As 152 linhas da região `LEGADO ANTIGO` não foram "limpas" por capricho. Elas
saíram porque o trabalho que o Rogerio tentou fazer em 2022 — separar as contas
em métodos — é exatamente o que o Dia 2 fez, agora com teste. Quando
`Calculos.Subtotal` passou a existir e a ser exercitado, `CalcSub` e `CalcSub2`
deixaram de ser "meio caminho andado" e passaram a ser duas cópias erradas.

O mesmo vale para `TemCombo`, `Moeda`, `Pad`, `ImprimeRodape` e a ordenação na
mão. Código morto só é inofensivo enquanto ninguém acredita nele.

## O que sobrou de dívida

Nem tudo foi pago, e vale anotar o que ficou:

- A descoberta do tipo do item ainda é por `Contains` no nome (item 2 acima).
  As três cópias viraram uma, em `Item.Categoria`, e agora tem teste — mas a
  regra continua frágil. Produto novo ainda entra errado em silêncio, só que
  agora dá para escrever o teste que prova isso.
- O `ResumoDoDia` recalcula tudo a cada acesso de propriedade. Com sete
  pedidos não custa nada. É um dos itens do "o que quebra com 10x".
- O relatório por categoria e a exportação para TXT foram apagados junto com
  o resto. Se o Zé voltar a pedir, agora são features novas sobre um domínio
  que já sabe a categoria de cada item — não código a ser descongelado.
