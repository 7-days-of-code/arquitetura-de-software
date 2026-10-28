# 7 Days of Code: Arquitetura de Software 🧭

## 🧭 Dia 04: Invertendo as setas

### 🚀 O desafio

Fazer o domínio parar de depender de detalhe de infraestrutura — e passar a ditar o contrato.

### 🛠️ O que foi feito

- Nasceu `IRepositorioDePedidos`, **declarada dentro de `Dominio/`**. Esse detalhe é o que inverte a seta: se a interface morasse junto do adaptador, a dependência continuaria apontando para fora.
- `ServicoDeComandas` recebe a porta pelo construtor, em vez de criar o leitor de CSV lá dentro.
- O `Program` virou montagem e apresentação — é o único lugar que conhece todo mundo.

### 💡 O achado do dia

O campo estático `x2` sumiu sozinho. Ele existia para contar itens entre iterações do laço; com `ResumoDoDia` calculando a partir dos pedidos, não há mais estado para guardar — e some junto o problema do Dia 1, de rodar duas vezes dar números diferentes. Reestruturar bem costuma fazer isso: o defeito deixa de ter onde morar.

```bash
cd Cantina.Tests && dotnet test
```

---

## ⚠️ Não existe gabarito

Em refatoração não há uma resposta certa. Esta solução é **uma** resposta possível. Se o seu desenho ficou diferente, os testes passam e a mudança do Dia 6 entrou com facilidade, ele está certo.

O que vale medir não é a semelhança com este repositório, é se a **próxima mudança ficou barata**.
