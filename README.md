# 7 Days of Code: Arquitetura de Software 🧭

## 🧾 Dia 06: A conta da arquitetura

### 🚀 O desafio

O Zé chegou com regra nova: quem pede mais de três vezes ganha 5% de desconto. A pergunta do dia não é "deu para fazer?" — é **quanto do programa precisou ser aberto para fazer**.

### 🛠️ O que foi feito

- A regra entrou em `Dominio/Fidelidade.cs`, um arquivo novo de 25 linhas.
- Nasceu a `Comanda`: o pedido com os descontos do dia já aplicados. O `Pedido` sozinho não tem como saber do cupom, porque fidelidade depende de quantas vezes o cliente apareceu — informação do dia inteiro, não de um pedido.
- O `ServicoDeComandas` ganhou duas linhas para perguntar quem tem cupom antes de montar as comandas.
- Entrou `ArquiteturaTests`: quatro testes que verificam o **desenho**, não a conta.

### 💡 O achado do dia

**O teste de caracterização quebrou — e quebrou certo.**

Ele atravessou os Dias 2, 3, 4 e 5 sem que uma vírgula da saída mudasse: era essa a prova de que aquilo tudo era refatoração. Hoje ele falhou em quatro assertivas, e o diff mostra exatamente por quê:

```
   >> CUPOM DE FIDELIDADE! desconto de 5%
-  Desconto: 3,50
+  Desconto: 5,25
```

Só os quatro pedidos da Ana Clara mudaram. Bruno, Carla e Diego saem **byte a byte idênticos**. Atualizar a linha de base aqui é legítimo porque existe uma mudança de regra documentada para apontar. Atualizar porque "o teste estava chato" é outra coisa — e é como se perde a rede de segurança.

### 🧮 A conta honesta

A regra mora em um arquivo. Mas o commit toca onze. Vale encarar isso de frente:

| O que mudou | Por quê |
|---|---|
| `Fidelidade.cs`, `Comanda.cs` | a regra nova — era o trabalho do dia |
| `IRepositorioDePedidos`, os dois adaptadores | o **formato do dado que cruza a porta** mudou de `Pedido` para `Comanda` |
| `Program.cs`, `ResumoDoDia` | apresentar o cupom e contá-lo no fechamento |

O que se espalhou não foi a regra: foi o tipo que atravessa a fronteira. Não houve nenhum momento de abrir o leitor de CSV para entender como o arquivo é lido, nem de descobrir onde é que o desconto era calculado — porque desde o Dia 3 só existe um lugar onde ele pode estar.

Compare com o Dia 1. Naquele `Program.cs` de 420 linhas, essa mesma regra exigiria achar o cálculo do total no meio do laço que também imprime, também soma o faturamento e também grava o arquivo — e depois decidir o que fazer com a segunda cópia da regra do combo, a que vivia na região morta.

### 🛡️ Por que testar o desenho

Os 51 testes de comportamento continuariam verdes se alguém importasse o leitor de CSV dentro do `Pedido`. O desenho dos Dias 3 a 5 não se mantém sozinho: na primeira sexta-feira apertada, alguém faz o atalho porque era mais rápido, e funciona.

As quatro funções de aptidão em `ArquiteturaTests` fazem a decisão falhar no CI em vez de apodrecer calada — e dizem o nome do tipo que quebrou a regra:

```
Tipos que quebraram a regra: Cantina.Dominio.Pedido
```

A quarta é a mais sutil: proíbe `System.IO` no domínio. Um `File.ReadAllLines` escondido no `Pedido` respeitaria as três regras de namespace e destruiria exatamente a mesma coisa.

### 🪙 Dois detalhes de dinheiro

5% de 33,90 dá 1,695, e meio centavo não existe no caixa. O arredondamento ficou em `Fidelidade`, não no `Console.WriteLine`: se vivesse na formatação, o valor impresso e o valor gravado no CSV seriam diferentes, e a conta do Zé não fecharia no fim do mês.

E o `comandas.csv` **não** ganhou coluna nova, de propósito. Aquele arquivo é contrato com quem está do lado de fora — a planilha que a contabilidade abre todo mês. Regra nova por si só não justifica mexer no formato que outra pessoa consome.

```bash
cd Cantina.Tests && dotnet test
```

---

## ⚠️ Não existe gabarito

Em refatoração não há uma resposta certa. Esta solução é **uma** resposta possível. Se o seu desenho ficou diferente, os testes passam e o cupom entrou sem abrir o leitor de CSV, ele está certo.

O que vale medir não é a semelhança com este repositório, é se a **próxima mudança ficou barata**.
