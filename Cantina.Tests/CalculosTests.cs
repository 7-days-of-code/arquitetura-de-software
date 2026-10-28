using Cantina.Dominio;

namespace Cantina.Tests;

/*
 * Repare no que estes testes NÃO precisam: arquivo no disco, captura do
 * terminal, ordem de execução. Método puro se testa chamando e comparando.
 * Por isso rodam em milissegundos, enquanto o de caracterização monta o
 * fluxo inteiro.
 */
public class CalculosTests
{
    [Theory]
    [InlineData(18.50, 1, 18.50)]
    [InlineData(8.00, 3, 24.00)]
    [InlineData(7.00, 0, 0.00)]
    public void O_valor_do_item_e_preco_vezes_quantidade(decimal preco, int qtd, decimal esperado)
    {
        Assert.Equal(esperado, Calculos.ValorDoItem(preco, qtd));
    }

    [Fact]
    public void O_subtotal_soma_todos_os_itens()
    {
        var itens = new[] { (18.50m, 1), (9.00m, 1), (7.50m, 1) };

        Assert.Equal(35.00m, Calculos.Subtotal(itens));
    }

    [Fact]
    public void O_subtotal_de_um_pedido_sem_item_e_zero()
    {
        Assert.Equal(0m, Calculos.Subtotal(Array.Empty<(decimal, int)>()));
    }

    [Theory]
    [InlineData("Sanduiche Natural", "salgado")]
    [InlineData("Coxinha", "salgado")]
    [InlineData("Prato Feito", "salgado")]
    [InlineData("Suco de Laranja", "bebida")]
    [InlineData("Agua", "bebida")]
    [InlineData("Brownie", "doce")]
    [InlineData("Pudim", "doce")]
    public void A_categoria_sai_do_nome_do_produto(string nome, string esperada)
    {
        Assert.Equal(esperada, Calculos.Categoria(nome));
    }

    [Fact]
    public void Produto_desconhecido_cai_em_outro()
    {
        // Comportamento atual, e é frágil: um produto novo entra como "outro"
        // em silêncio e deixa de contar para o combo. Está registrado como
        // dívida no Dia 7, não como coisa a consertar no meio da refatoração.
        Assert.Equal("outro", Calculos.Categoria("Salada de Frutas"));
    }

    [Fact]
    public void O_combo_completo_exige_salgado_bebida_e_doce()
    {
        var completo = new[] { "Sanduiche Natural", "Suco de Laranja", "Brownie" };

        Assert.True(Calculos.EhComboCompleto(completo));
    }

    [Theory]
    [InlineData("Coxinha", "Refrigerante")]      // falta o doce
    [InlineData("Coxinha", "Brownie")]           // falta a bebida
    [InlineData("Suco de Laranja", "Pudim")]     // falta o salgado
    public void Faltando_uma_categoria_nao_e_combo(string primeiro, string segundo)
    {
        Assert.False(Calculos.EhComboCompleto(new[] { primeiro, segundo }));
    }

    [Fact]
    public void O_desconto_do_combo_e_dez_por_cento_do_subtotal()
    {
        Assert.Equal(3.50m, Calculos.Desconto(35.00m, comboCompleto: true));
    }

    [Fact]
    public void Sem_combo_nao_ha_desconto()
    {
        Assert.Equal(0m, Calculos.Desconto(38.00m, comboCompleto: false));
    }

    [Fact]
    public void O_total_e_o_subtotal_menos_o_desconto()
    {
        Assert.Equal(31.50m, Calculos.Total(35.00m, 3.50m));
    }
}
