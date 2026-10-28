namespace Cantina.Dominio;

/*
 * Os números fechados do dia.
 *
 * Antes isto vivia em variáveis soltas dentro do laço, e a contagem de
 * itens era um campo estático — o que fazia o programa dar números
 * diferentes se rodasse duas vezes no mesmo processo. Aqui o resumo é
 * calculado a partir dos pedidos, sem estado guardado em lugar nenhum.
 */
public class ResumoDoDia
{
    public IReadOnlyList<Pedido> Pedidos { get; }

    public ResumoDoDia(IReadOnlyList<Pedido> pedidos) => Pedidos = pedidos;

    public int QuantidadeDePedidos => Pedidos.Count;

    public int ItensVendidos => Pedidos.Sum(p => p.QuantidadeDeItens);

    public decimal DescontosConcedidos => Pedidos.Sum(p => p.Desconto);

    public decimal Faturamento => Pedidos.Sum(p => p.Total);

    // Quem pediu mais de uma vez, do mais frequente para o menos.
    public IReadOnlyList<(string Cliente, int Pedidos)> ClientesFrequentes =>
        Pedidos
            .GroupBy(p => p.Cliente)
            .Select(g => (Cliente: g.Key, Pedidos: g.Count()))
            .Where(c => c.Pedidos > 1)
            .OrderByDescending(c => c.Pedidos)
            .ToList();
}
