# 7 Days of Code: Arquitetura de Software 🧭

## 🧭 Dia 03: Nasce o domínio

### 🚀 O desafio

Dar ao código o vocabulário da cantina, com as regras morando junto dos dados que elas governam.

### 🛠️ O que foi feito

- `Item` é um `record` — valor puro, que sabe o próprio valor e a própria categoria.
- `Pedido` é uma classe com regra: sabe calcular o próprio total e **recusa nascer sem item**.
- O `Program` passou a montar entidades a partir do CSV, em vez de carregar `string[]` solto.

### 💡 O achado do dia

O `Pedido` guarda a própria cópia da lista de itens. Sem isso, quem passou a lista continuaria podendo alterá-la por fora depois — e o total mudaria sozinho. Tem teste para esse caso, porque é o tipo de coisa que ninguém lembra até doer.

```bash
cd Cantina.Tests && dotnet test
```

---

## ⚠️ Não existe gabarito

Em refatoração não há uma resposta certa. Esta solução é **uma** resposta possível. Se o seu desenho ficou diferente, os testes passam e a mudança do Dia 6 entrou com facilidade, ele está certo.

O que vale medir não é a semelhança com este repositório, é se a **próxima mudança ficou barata**.
