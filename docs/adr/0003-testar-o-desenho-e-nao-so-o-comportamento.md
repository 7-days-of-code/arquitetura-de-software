# 0003 — Testar o desenho, e não só o comportamento

- **Data:** 2026-03-08
- **Status:** aceita

## Contexto

Ao fim do Dia 6 a Cantina tinha 51 testes verdes e um desenho em camadas: domínio no centro, aplicação orquestrando, infraestrutura na borda. Nada disso estava verificado.

O teste foi este: acrescentei um `File.WriteAllText` dentro de `Pedido`. O código compilou e **os 51 testes continuaram passando**. A regra que custou quatro dias para estabelecer podia ser desfeita em uma linha, sem nenhum sinal.

Isso não é hipótese. É o que acontece numa sexta-feira apertada, quando o atalho é mais rápido e funciona.

## Decisão

Quatro funções de aptidão (*fitness functions*) em `ArquiteturaTests`, com NetArchTest, verificando que:

1. o domínio não depende de `Cantina.Infra`;
2. o domínio não depende da aplicação nem da apresentação;
3. a aplicação não escolhe adaptador;
4. o domínio não usa `System.IO` nem `System.Console`.

## Alternativas consideradas

**Documentar a regra no README e confiar na revisão de código.** É o que quase todo projeto faz. Rejeitada porque depende de alguém lembrar, na pressa, de uma regra escrita em outro arquivo. Revisão humana pega o óbvio; o `using` a mais no topo de um arquivo de 40 linhas passa.

**Separar as camadas em projetos `.csproj` diferentes,** deixando o compilador impedir a referência. É mais forte que teste — a violação nem compila. Foi a alternativa mais séria, e perdeu por pouco: três projetos e a plumbagem de referências entre eles é custo alto para uma Cantina, e a quarta regra (proibir `System.IO`) o compilador não resolve, porque a biblioteca padrão está disponível em qualquer projeto. Fica registrada como o próximo passo natural se o sistema crescer.

**Usar análise estática genérica (analyzers, SonarQube).** Rejeitada por não ser esse o problema: essas ferramentas verificam regras universais de qualidade, e o que precisa ser protegido aqui é uma decisão específica deste projeto.

## Consequências

**Melhorou.** A decisão falha no CI em vez de apodrecer calada, e a mensagem diz o nome do tipo que quebrou a regra:

```
Tipos que quebraram a regra: Cantina.Dominio.Pedido
```

A quarta regra é a que mais paga: um `File.ReadAllLines` escondido no `Pedido` respeitaria as três de namespace e destruiria exatamente a mesma coisa.

**Piorou.** Mais uma dependência no projeto de testes (`NetArchTest.Rules`), e testes que falham por motivo de desenho — algo que irrita quem está com pressa e não entende por que o build quebrou. A mensagem de erro de cada teste existe justamente para encurtar essa conversa.

**O risco de verdade.** Teste de arquitetura dá falsa sensação de segurança: ele verifica as quatro regras que foram escritas, não "a arquitetura". Um domínio anêmico, com toda a lógica vazada para o serviço, passaria pelos quatro sem reclamar.
