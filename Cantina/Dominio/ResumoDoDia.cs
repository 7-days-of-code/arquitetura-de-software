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
    public IReadOnlyList<Comanda> Comandas { get; }

    public ResumoDoDia(IReadOnlyList<Comanda> comandas) => Comandas = comandas;

    public int QuantidadeDePedidos => Comandas.Count;

    public int CuponsConcedidos => Comandas.Count(c => c.TemCupomDeFidelidade);

    public int ItensVendidos => Comandas.Sum(c => c.Itens.Count);

    public decimal DescontosConcedidos => Comandas.Sum(c => c.Desconto);

    public decimal Faturamento => Comandas.Sum(c => c.Total);

    // Quem pediu mais de uma vez, do mais frequente para o menos.
    public IReadOnlyList<(string Cliente, int Pedidos)> ClientesFrequentes =>
        Comandas
            .GroupBy(c => c.Cliente)
            .Select(g => (Cliente: g.Key, Pedidos: g.Count()))
            .Where(c => c.Pedidos > 1)
            .OrderByDescending(c => c.Pedidos)
            .ToList();
}
