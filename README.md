# 7 Days of Code: Arquitetura de Software 🧭

## 🧭 Dia 01: O arquivo que ninguém abre

### 🚀 O desafio

Conhecer o legado e construir a rede de segurança **antes** de mexer em qualquer linha.

### 🛠️ O que foi feito

- Rodamos a Cantina e guardamos a saída exata do terminal em `Cantina.Tests/saida-esperada.txt`.
- Mapeamos as responsabilidades do `Program.cs` em [`MAPA.md`](MAPA.md): são sete, todas no mesmo método.
- Escrevemos o **teste de caracterização**, que grava o comportamento atual — inclusive o que está esquisito.

### 💡 O achado do dia

Escrever o teste já revelou um cheiro: o `Program` guarda o contador de itens num **campo estático**, então rodar o fluxo duas vezes no mesmo processo dá números diferentes. O teste contorna isso rodando uma vez só, e deixa o problema anotado — refatorar é mudar estrutura sem mudar comportamento, então consertar isso é tarefa de outro dia.

```bash
cd Cantina.Tests && dotnet test
```

---

## ⚠️ Não existe gabarito

Em refatoração não há uma resposta certa. Esta solução é **uma** resposta possível. Se o seu desenho ficou diferente, os testes passam e a mudança do Dia 6 entrou com facilidade, ele está certo.

O que vale medir não é a semelhança com este repositório, é se a **próxima mudança ficou barata**.
