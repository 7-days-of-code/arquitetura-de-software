namespace Cantina.Dominio;

/*
 * O pedido com os descontos do dia já aplicados.
 *
 * O Pedido sozinho não tem como saber do cupom: a fidelidade depende de
 * quantas vezes o cliente apareceu, o que é informação do dia inteiro, não
 * de um pedido. A Comanda é onde as duas coisas se encontram.
 */
public record Comanda(Pedido Pedido, bool TemCupomDeFidelidade)
{
    public string Id => Pedido.Id;
    public string Cliente => Pedido.Cliente;
    public DateOnly Data => Pedido.Data;
    public IReadOnlyList<Item> Itens => Pedido.Itens;

    public decimal Subtotal => Pedido.Subtotal;

    public bool EhComboCompleto => Pedido.EhComboCompleto;

    public decimal DescontoDeCombo => Pedido.Desconto;

    public decimal DescontoDeFidelidade => Fidelidade.Desconto(Subtotal, TemCupomDeFidelidade);

    public decimal Desconto => DescontoDeCombo + DescontoDeFidelidade;

    public decimal Total => Subtotal - Desconto;
}
