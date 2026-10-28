# 7 Days of Code: Arquitetura de Software 🧭

**Cantina do Zé** — o sistema de pedidos que você vai herdar e transformar em 7 dias.

## 📜 O que é isto

Esta trilha é diferente das outras: você **não começa de uma folha em branco**. No Dia 1 você recebe um projeto C# que funciona, atende a cantina todo dia, e tem um `Program.cs` de quase 400 linhas que ninguém quer abrir.

Em 7 dias ele vira um projeto com domínio isolado, dependências invertidas, armazenamento trocável e testes que protegem a estrutura — e no sexto dia você mede quanto ficou mais barato mudar.

## 🚀 Como começar

A branch `solucao-dia-0` tem o código de partida. É dela que você sai:

```bash
git clone https://github.com/7-days-of-code/arquitetura-de-software.git
cd arquitetura-de-software
git checkout solucao-dia-0
cd Cantina
dotnet run
```

Precisa só do [.NET SDK](https://dotnet.microsoft.com/download) (8 ou mais novo). Nada pago, nada na nuvem.

## 📆 As branches

| Branch | Dia | O que acontece |
|---|---|---|
| `solucao-dia-0` | — | **O ponto de partida.** O legado como você o recebe |
| `solucao-dia-1` | 1 | Teste de caracterização: a rede de segurança antes de mexer |
| `solucao-dia-2` | 2 | O cálculo sai do caos e vira método puro |
| `solucao-dia-3` | 3 | Nasce o domínio: Item, Pedido, Combo |
| `solucao-dia-4` | 4 | As setas invertem: aparece a interface do repositório |
| `solucao-dia-5` | 5 | Adaptadores: CSV e memória, trocáveis |
| `solucao-dia-6` | 6 | O cupom entra em minutos + teste de arquitetura |
| `solucao-dia-7` | 7 | ADRs, o antes e o depois |

## ⚠️ Não existe gabarito

Em refatoração não há uma resposta certa. Esta solução é **uma** resposta possível. Se o seu desenho ficou diferente, os testes passam e a mudança do Dia 6 entrou com facilidade, ele está certo.

O que vale medir não é a semelhança com este repositório, é se a **próxima mudança ficou barata**.
