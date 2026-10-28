# 7 Days of Code: Arquitetura de Software 🧭

## 🧭 Dia 02: O cálculo sai do caos

### 🚀 O desafio

Separar o que calcula do que imprime e grava, sem mudar o comportamento.

### 🛠️ O que foi feito

- Nasceu `Calculos`, com **métodos puros**: nenhum deles lê arquivo, imprime ou olha o relógio.
- O `Program` passou a chamá-los em vez de calcular na mão, e o teste de caracterização continuou verde — prova de que a estrutura mudou e o comportamento não.
- Vinte testes novos para as regras, rodando sem CSV e sem capturar terminal.

### 💡 O achado do dia

A suíte inteira caiu de ~700 ms para menos de 100 ms. Não é vaidade: é a diferença entre rodar os testes o tempo todo e rodar só quando dá. A `Categoria` continua adivinhando pelo nome do produto — é frágil, está coberto por teste, e vira decisão registrada no Dia 7.

```bash
cd Cantina.Tests && dotnet test
```

---

## ⚠️ Não existe gabarito

Em refatoração não há uma resposta certa. Esta solução é **uma** resposta possível. Se o seu desenho ficou diferente, os testes passam e a mudança do Dia 6 entrou com facilidade, ele está certo.

O que vale medir não é a semelhança com este repositório, é se a **próxima mudança ficou barata**.
