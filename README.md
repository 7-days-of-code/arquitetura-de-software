# 7 Days of Code: Arquitetura de Software 🧭

## 🧭 Dia 05: Troque a gaveta

### 🚀 O desafio

Escrever os adaptadores e provar que dá para trocar o armazenamento sem tocar no domínio.

### 🛠️ O que foi feito

- O código de CSV saiu do `Program` e virou `Infra/RepositorioDePedidosCsv`.
- Nasceu o `RepositorioDePedidosEmMemoria`, cumprindo o mesmo contrato com uma `List`.
- Um **teste de contrato** roda a mesma bateria contra os dois adaptadores — e nenhuma linha do domínio precisou mudar.

### 💡 O achado do dia

A conversão de tipo é função do adaptador, não do domínio. No arquivo tudo é texto; é na fronteira que `"18,50"` vira `decimal` e `"2026-03-02"` vira `DateOnly`. Se um `string` desses vazasse para dentro, o domínio passaria a saber que existe CSV — e o teste de contrato acusaria, porque o adaptador em memória não entrega texto.

```bash
cd Cantina.Tests && dotnet test
```

---

## ⚠️ Não existe gabarito

Em refatoração não há uma resposta certa. Esta solução é **uma** resposta possível. Se o seu desenho ficou diferente, os testes passam e a mudança do Dia 6 entrou com facilidade, ele está certo.

O que vale medir não é a semelhança com este repositório, é se a **próxima mudança ficou barata**.
