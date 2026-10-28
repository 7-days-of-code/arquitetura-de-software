using Cantina.Dominio;

namespace Cantina.Infra;

/*
 * O segundo adaptador, e a razão dele existir vai além de ser prático nos
 * testes: a existência de um segundo fornecedor é o que PROVA que o
 * primeiro não vazou. Se dá para trocar CSV por memória sem tocar no
 * domínio, o acoplamento acabou de verdade. Se não dá, o lugar onde você
 * travou é exatamente onde ainda há vazamento.
 */
public class RepositorioDePedidosEmMemoria : IRepositorioDePedidos
{
    private readonly List<Pedido> _pedidos;

    public RepositorioDePedidosEmMemoria(params Pedido[] pedidos) => _pedidos = pedidos.ToList();

    public IReadOnlyList<Comanda>? ComandasSalvas { get; private set; }

    public IReadOnlyList<Pedido> BuscarTodos() => _pedidos;

    public void SalvarComandas(IReadOnlyList<Comanda> comandas) => ComandasSalvas = comandas;
}
