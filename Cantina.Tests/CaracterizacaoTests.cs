using System.Text;
using Cantina;

namespace Cantina.Tests;

/*
 * Teste de caracterização.
 *
 * Ele NÃO diz o que a Cantina deveria fazer. Ele grava o que ela FAZ hoje,
 * inclusive o que está esquisito, para que a refatoração dos próximos dias
 * possa mudar a estrutura sem mudar o comportamento.
 *
 * A saída esperada em saida-esperada.txt foi gerada rodando o programa e
 * guardando o que apareceu no terminal. É assim mesmo que se começa quando
 * o código não tem teste nenhum.
 */
public class CaracterizacaoTests
{
    // O Program usa estado estático (o contador de itens), então rodar o
    // fluxo duas vezes no mesmo processo daria números diferentes. Por isso
    // ele roda uma vez só, e o resultado fica guardado aqui.
    private static readonly Lazy<string> SaidaDoFluxo = new(ExecutarFluxoCompleto);

    private static string ExecutarFluxoCompleto()
    {
        var original = Console.Out;
        var capturado = new StringWriter();
        try
        {
            Console.SetOut(capturado);
            Program.Main(new[] { CaminhoDe("pedidos.csv") });
        }
        finally
        {
            Console.SetOut(original);
        }
        return Normalizar(capturado.ToString());
    }

    private static string CaminhoDe(string arquivo) =>
        Path.Combine(AppContext.BaseDirectory, arquivo);

    private static string Normalizar(string texto) =>
        texto.Replace("\r\n", "\n").TrimEnd();

    [Fact]
    public void O_fluxo_completo_imprime_exatamente_o_que_imprimia_antes()
    {
        var esperado = Normalizar(File.ReadAllText(CaminhoDe("saida-esperada.txt"), Encoding.UTF8));

        Assert.Equal(esperado, SaidaDoFluxo.Value);
    }

    [Fact]
    public void O_combo_completo_rende_dez_por_cento_de_desconto()
    {
        // Pedido 1: sanduíche + suco + brownie = 35,00 com 3,50 de desconto.
        // É a regra que mais vai doer se a refatoração quebrar.
        Assert.Contains("COMBO COMPLETO", SaidaDoFluxo.Value);
        Assert.Contains("Subtotal: 35,00", SaidaDoFluxo.Value);
        Assert.Contains("Desconto: 3,50", SaidaDoFluxo.Value);
        Assert.Contains("TOTAL:    31,50", SaidaDoFluxo.Value);
    }

    [Fact]
    public void O_faturamento_do_dia_continua_o_mesmo()
    {
        Assert.Contains("Faturamento:         265,67", SaidaDoFluxo.Value);
        Assert.Contains("Descontos dados:     20,03", SaidaDoFluxo.Value);
    }

    [Fact]
    public void O_arquivo_de_comandas_e_gravado_com_uma_linha_por_pedido()
    {
        _ = SaidaDoFluxo.Value; // garante que o fluxo já rodou

        var comandas = File.ReadAllLines("comandas.csv", Encoding.UTF8);

        Assert.Equal("id;cliente;data;subtotal;desconto;total", comandas[0]);
        Assert.Equal(8, comandas.Length); // cabeçalho + 7 pedidos
        Assert.Equal("1;Ana Clara;2026-03-02;35,00;3,50;31,50", comandas[1]);
    }
}
