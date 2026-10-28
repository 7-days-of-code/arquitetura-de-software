using Cantina.Aplicacao;
using Cantina.Dominio;

namespace Cantina.Tests;

/*
 * Aqui está o ganho do Dia 4, visível: para testar o serviço não existe
 * arquivo, não existe CSV, não existe disco. O serviço conhece a porta, e
 * a porta pode ser cumprida por qualquer coisa — inclusive por este falso
 * de dez linhas.
 */
public class ServicoDeComandasTests
{
    private sealed class RepositorioFalso : IRepositorioDePedidos
    {
        private readonly List<Pedido> _pedidos;
        public IReadOnlyList<Comanda>? ComandasSalvas { get; private set; }

        public RepositorioFalso(params Pedido[] pedidos) => _pedidos = pedidos.ToList();

        public IReadOnlyList<Pedido> BuscarTodos() => _pedidos;

        public void SalvarComandas(IReadOnlyList<Comanda> comandas) => ComandasSalvas = comandas;
    }

    private static readonly DateOnly Dia = new(2026, 3, 2);

    private static Pedido Combo(string id, string cliente) => new(id, cliente, Dia, new[]
    {
        new Item("Sanduiche Natural", 18.50m, 1),
        new Item("Suco de Laranja", 9.00m, 1),
        new Item("Brownie", 7.50m, 1),
    });

    private static Pedido Simples(string id, string cliente) => new(id, cliente, Dia, new[]
    {
        new Item("Coxinha", 8.00m, 3),
    });

    [Fact]
    public void O_resumo_fecha_os_numeros_do_dia()
    {
        var repositorio = new RepositorioFalso(Combo("1", "Ana"), Simples("2", "Bruno"));

        var resumo = new ServicoDeComandas(repositorio).ProcessarODia();

        Assert.Equal(2, resumo.QuantidadeDePedidos);
        Assert.Equal(4, resumo.ItensVendidos);          // 3 do combo + 1 da coxinha
        Assert.Equal(3.50m, resumo.DescontosConcedidos);
        Assert.Equal(55.50m, resumo.Faturamento);       // 31,50 + 24,00
    }

    [Fact]
    public void As_comandas_sao_mandadas_para_o_repositorio()
    {
        var repositorio = new RepositorioFalso(Combo("1", "Ana"));

        new ServicoDeComandas(repositorio).ProcessarODia();

        Assert.NotNull(repositorio.ComandasSalvas);
        Assert.Single(repositorio.ComandasSalvas!);
    }

    [Fact]
    public void Clientes_frequentes_sao_os_que_pediram_mais_de_uma_vez()
    {
        var repositorio = new RepositorioFalso(
            Combo("1", "Ana"), Simples("2", "Ana"), Simples("3", "Bruno"));

        var resumo = new ServicoDeComandas(repositorio).ProcessarODia();

        var frequentes = resumo.ClientesFrequentes;
        Assert.Single(frequentes);
        Assert.Equal("Ana", frequentes[0].Cliente);
        Assert.Equal(2, frequentes[0].Pedidos);
    }

    [Fact]
    public void Um_dia_sem_pedido_nao_quebra_o_resumo()
    {
        var resumo = new ServicoDeComandas(new RepositorioFalso()).ProcessarODia();

        Assert.Equal(0, resumo.QuantidadeDePedidos);
        Assert.Equal(0m, resumo.Faturamento);
        Assert.Empty(resumo.ClientesFrequentes);
    }

    [Fact]
    public void O_servico_recusa_nascer_sem_repositorio()
    {
        Assert.Throws<ArgumentNullException>(() => new ServicoDeComandas(null!));
    }
}
