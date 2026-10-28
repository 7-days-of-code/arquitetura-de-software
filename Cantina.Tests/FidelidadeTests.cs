using Cantina.Aplicacao;
using Cantina.Dominio;

namespace Cantina.Tests;

/*
 * O Dia 6 é o teste da arquitetura: chegou uma regra nova e a pergunta não
 * é "deu para fazer?", é "quanto do programa precisou ser aberto?".
 *
 * Repare na lista de arquivos tocados no commit deste dia. Nenhum teste
 * antigo precisou mudar de expectativa, nenhuma linha de leitura de CSV foi
 * revisitada. A regra entrou em Dominio/Fidelidade.cs e pronto.
 */
public class FidelidadeTests
{
    private static readonly DateOnly Dia = new(2026, 3, 2);

    private static Pedido Coxinha(string id, string cliente) =>
        new(id, cliente, Dia, new[] { new Item("Coxinha", 10.00m, 1) });

    private static IReadOnlyList<Pedido> VezesQuePediu(string cliente, int quantas) =>
        Enumerable.Range(1, quantas)
            .Select(i => Coxinha(cliente + "-" + i, cliente))
            .ToList();

    [Theory]
    [InlineData(1, false)]
    [InlineData(3, false)]  // três ainda não ganha: a regra é MAIS de três
    [InlineData(4, true)]
    public void O_cupom_sai_para_quem_pediu_mais_de_tres_vezes(int pedidos, bool esperaCupom)
    {
        var comCupom = Fidelidade.ClientesComCupom(VezesQuePediu("Ana", pedidos));

        Assert.Equal(esperaCupom, comCupom.Contains("Ana"));
    }

    [Fact]
    public void O_cupom_e_de_cinco_por_cento_do_subtotal()
    {
        Assert.Equal(5.00m, Fidelidade.Desconto(100.00m, temCupom: true));
        Assert.Equal(0m, Fidelidade.Desconto(100.00m, temCupom: false));
    }

    [Fact]
    public void O_cupom_entra_depois_do_combo_e_sobre_o_subtotal()
    {
        var combo = new Pedido("1", "Ana", Dia, new[]
        {
            new Item("Sanduiche Natural", 18.50m, 1),
            new Item("Suco de Laranja", 9.00m, 1),
            new Item("Brownie", 7.50m, 1),
        });

        var comanda = new Comanda(combo, TemCupomDeFidelidade: true);

        Assert.Equal(35.00m, comanda.Subtotal);
        Assert.Equal(3.50m, comanda.DescontoDeCombo);        // 10% do combo
        Assert.Equal(1.75m, comanda.DescontoDeFidelidade);   // 5% do subtotal
        Assert.Equal(29.75m, comanda.Total);
    }

    [Fact]
    public void Um_cliente_fiel_sai_com_desconto_no_fechamento_do_dia()
    {
        var pedidos = VezesQuePediu("Ana", 4).Concat(VezesQuePediu("Bruno", 2)).ToArray();
        var repositorio = new RepositorioDePedidosEmMemoriaDeTeste(pedidos);

        var resumo = new ServicoDeComandas(repositorio).ProcessarODia();

        Assert.Equal(4, resumo.CuponsConcedidos);              // os quatro da Ana
        Assert.Equal(2.00m, resumo.DescontosConcedidos);       // 5% de 10,00 x 4
        Assert.Equal(58.00m, resumo.Faturamento);              // 60,00 - 2,00
        Assert.All(resumo.Comandas.Where(c => c.Cliente == "Bruno"),
            c => Assert.False(c.TemCupomDeFidelidade));
    }

    private sealed class RepositorioDePedidosEmMemoriaDeTeste : IRepositorioDePedidos
    {
        private readonly IReadOnlyList<Pedido> _pedidos;
        public RepositorioDePedidosEmMemoriaDeTeste(params Pedido[] pedidos) => _pedidos = pedidos;
        public IReadOnlyList<Pedido> BuscarTodos() => _pedidos;
        public void SalvarComandas(IReadOnlyList<Comanda> comandas) { }
    }
}
