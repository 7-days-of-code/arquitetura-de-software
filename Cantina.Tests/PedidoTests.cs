using Cantina.Dominio;

namespace Cantina.Tests;

public class PedidoTests
{
    private static readonly DateOnly Hoje = new(2026, 3, 2);

    private static Pedido ComboDaCasa() => new("1", "Ana Clara", Hoje, new[]
    {
        new Item("Sanduiche Natural", 18.50m, 1),
        new Item("Suco de Laranja", 9.00m, 1),
        new Item("Brownie", 7.50m, 1),
    });

    [Fact]
    public void O_pedido_sabe_calcular_o_proprio_total()
    {
        var pedido = ComboDaCasa();

        Assert.Equal(35.00m, pedido.Subtotal);
        Assert.True(pedido.EhComboCompleto);
        Assert.Equal(3.50m, pedido.Desconto);
        Assert.Equal(31.50m, pedido.Total);
    }

    [Fact]
    public void Pedido_sem_combo_nao_ganha_desconto()
    {
        var pedido = new Pedido("2", "Bruno Dias", Hoje, new[]
        {
            new Item("Coxinha", 8.00m, 3),
            new Item("Refrigerante", 7.00m, 2),
        });

        Assert.False(pedido.EhComboCompleto);
        Assert.Equal(0m, pedido.Desconto);
        Assert.Equal(38.00m, pedido.Total);
    }

    // O erro aparece na hora de criar, não três métodos adiante.
    [Fact]
    public void Pedido_sem_item_nao_nasce()
    {
        var erro = Assert.Throws<ArgumentException>(
            () => new Pedido("3", "Carla", Hoje, Array.Empty<Item>()));

        Assert.Contains("pelo menos um item", erro.Message);
    }

    [Theory]
    [InlineData("", "Ana Clara")]
    [InlineData("  ", "Ana Clara")]
    [InlineData("1", "")]
    public void Pedido_sem_identificacao_nao_nasce(string id, string cliente)
    {
        Assert.Throws<ArgumentException>(
            () => new Pedido(id, cliente, Hoje, new[] { new Item("Coxinha", 8m, 1) }));
    }

    [Fact]
    public void O_item_sabe_o_proprio_valor_e_a_propria_categoria()
    {
        var item = new Item("Coxinha", 8.00m, 3);

        Assert.Equal(24.00m, item.Valor);
        Assert.Equal("salgado", item.Categoria);
    }

    [Fact]
    public void A_lista_de_itens_do_pedido_nao_pode_ser_alterada_por_fora()
    {
        var itens = new List<Item> { new("Coxinha", 8m, 1) };
        var pedido = new Pedido("4", "Diego", Hoje, itens);

        itens.Add(new Item("Brownie", 7.50m, 1)); // mexe na lista original

        Assert.Single(pedido.Itens); // o pedido guardou a própria cópia
    }
}
