using System.Reflection;
using Cantina.Dominio;
using NetArchTest.Rules;

namespace Cantina.Tests;

/*
 * Função de aptidão (fitness function): um teste que não verifica o que o
 * programa calcula, e sim como ele está desenhado.
 *
 * O desenho dos Dias 3 a 5 não se mantém sozinho. Na primeira sexta-feira
 * apertada, alguém vai importar o leitor de CSV dentro do Pedido porque era
 * mais rápido — e vai funcionar, e os 51 testes vão continuar verdes. A
 * regra deixa de existir no dia em que a única coisa que a sustenta é a boa
 * vontade de quem está com pressa.
 *
 * Isto aqui é o que faz a decisão falhar no CI em vez de apodrecer calada.
 */
public class ArquiteturaTests
{
    private static readonly Assembly Cantina = typeof(Pedido).Assembly;

    [Fact]
    public void O_dominio_nao_conhece_a_infraestrutura()
    {
        var resultado = Types.InAssembly(Cantina)
            .That().ResideInNamespace("Cantina.Dominio")
            .ShouldNot().HaveDependencyOn("Cantina.Infra")
            .GetResult();

        Assert.True(resultado.IsSuccessful, Explicar(resultado,
            "O domínio passou a depender de Infra. Era essa a seta que o Dia 4 inverteu."));
    }

    [Fact]
    public void O_dominio_nao_conhece_a_aplicacao_nem_a_apresentacao()
    {
        var resultado = Types.InAssembly(Cantina)
            .That().ResideInNamespace("Cantina.Dominio")
            .ShouldNot().HaveDependencyOnAny("Cantina.Aplicacao", "Cantina.Program")
            .GetResult();

        Assert.True(resultado.IsSuccessful, Explicar(resultado,
            "O domínio está olhando para fora. Ele é o centro: todo mundo olha para ele."));
    }

    [Fact]
    public void A_aplicacao_nao_escolhe_adaptador()
    {
        // O serviço recebe a porta pronta. Quem decide qual implementação
        // entra é o Program — e só ele. Se a aplicação voltar a dar "new"
        // em um adaptador, o teste de dez linhas do Dia 4 vira impossível
        // de novo.
        var resultado = Types.InAssembly(Cantina)
            .That().ResideInNamespace("Cantina.Aplicacao")
            .ShouldNot().HaveDependencyOn("Cantina.Infra")
            .GetResult();

        Assert.True(resultado.IsSuccessful, Explicar(resultado,
            "A aplicação voltou a escolher adaptador em vez de receber a porta."));
    }

    [Fact]
    public void O_dominio_nao_le_nem_escreve_arquivo_nem_imprime_na_tela()
    {
        // Mais sutil que as de cima: aqui o alvo não é um namespace nosso,
        // é a biblioteca padrão. Um File.ReadAllLines escondido no Pedido
        // respeitaria as três regras anteriores e destruiria a mesma coisa.
        var resultado = Types.InAssembly(Cantina)
            .That().ResideInNamespace("Cantina.Dominio")
            .ShouldNot().HaveDependencyOnAny("System.IO", "System.Console")
            .GetResult();

        Assert.True(resultado.IsSuccessful, Explicar(resultado,
            "Entrou I/O no domínio. É assim que o teste rápido volta a precisar de disco."));
    }

    private static string Explicar(TestResult resultado, string recado)
    {
        var culpados = resultado.FailingTypeNames ?? Array.Empty<string>();
        return recado + Environment.NewLine +
               "Tipos que quebraram a regra: " + string.Join(", ", culpados);
    }
}
