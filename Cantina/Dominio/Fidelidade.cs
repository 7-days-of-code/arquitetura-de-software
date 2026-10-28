namespace Cantina.Dominio;

/*
 * A regra nova do Zé: quem almoça muito na semana ganha desconto.
 *
 * Repare onde ela mora. Cupom é regra de negócio, então entra no domínio —
 * e por isso a mudança do Dia 6 não exigiu abrir o adaptador de CSV, nem o
 * código que imprime a comanda, nem entender como o arquivo é lido.
 */
public static class Fidelidade
{
    public const int PedidosParaGanharCupom = 3;
    public const decimal PercentualDoCupom = 0.05m;

    /// Clientes com MAIS de três pedidos no período recebem o cupom.
    public static IReadOnlySet<string> ClientesComCupom(IEnumerable<Pedido> pedidos) =>
        pedidos
            .GroupBy(p => p.Cliente)
            .Where(g => g.Count() > PedidosParaGanharCupom)
            .Select(g => g.Key)
            .ToHashSet();

    /*
     * 5% de 33,90 dá 1,695 — e meio centavo não existe no caixa. Arredondar
     * é uma decisão de negócio, não de formatação: se ela ficasse só no
     * Console.WriteLine, o valor impresso e o valor gravado no CSV seriam
     * diferentes, e a conta do Zé não fecharia no fim do mês.
     */
    public static decimal Desconto(decimal subtotal, bool temCupom) =>
        temCupom ? Math.Round(subtotal * PercentualDoCupom, 2, MidpointRounding.AwayFromZero) : 0m;
}
