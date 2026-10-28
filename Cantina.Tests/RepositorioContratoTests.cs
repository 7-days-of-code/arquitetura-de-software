using System.Text;
using Cantina.Dominio;
using Cantina.Infra;

namespace Cantina.Tests;

/*
 * Teste de contrato: a mesma bateria roda contra TODAS as implementações da
 * porta. Se um adaptador se comporta diferente do outro, o domínio deixa de
 * poder ignorar qual deles está em uso — e a troca que o Dia 5 promete para
 * de valer.
 *
 * É também a prova de que a inversão do Dia 4 funcionou: o serviço abaixo é
 * exercitado com CSV e com memória, e nenhuma linha do domínio muda.
 */
public abstract class RepositorioContratoTests : IDisposable
{
    protected static readonly DateOnly Dia = new(2026, 3, 2);

    protected static Pedido Combo(string id = "1", string cliente = "Ana Clara") =>
        new(id, cliente, Dia, new[]
        {
            new Item("Sanduiche Natural", 18.50m, 1),
            new Item("Suco de Laranja", 9.00m, 1),
            new Item("Brownie", 7.50m, 1),
        });

    /// Cada implementação monta o seu repositório já com estes pedidos dentro.
    protected abstract IRepositorioDePedidos Criar(params Pedido[] pedidos);

    public virtual void Dispose() { }

    [Fact]
    public void Devolve_os_pedidos_que_tem()
    {
        var repositorio = Criar(Combo("1"), Combo("2", "Bruno Dias"));

        var pedidos = repositorio.BuscarTodos();

        Assert.Equal(2, pedidos.Count);
        Assert.Equal("1", pedidos[0].Id);
        Assert.Equal("Bruno Dias", pedidos[1].Cliente);
    }

    [Fact]
    public void Devolve_lista_vazia_quando_nao_ha_pedido()
    {
        Assert.Empty(Criar().BuscarTodos());
    }

    [Fact]
    public void Preserva_os_tipos_do_dominio_e_nao_texto_solto()
    {
        var pedido = Criar(Combo()).BuscarTodos().Single();

        Assert.Equal(new DateOnly(2026, 3, 2), pedido.Data);
        Assert.Equal(18.50m, pedido.Itens[0].Preco);
        Assert.Equal(35.00m, pedido.Subtotal);
        Assert.Equal(31.50m, pedido.Total);
    }

    [Fact]
    public void Aceita_salvar_as_comandas()
    {
        var repositorio = Criar(Combo());

        var comandas = repositorio.BuscarTodos().Select(p => new Comanda(p, false)).ToList();

        repositorio.SalvarComandas(comandas); // não pode explodir
    }
}

public class RepositorioEmMemoriaTests : RepositorioContratoTests
{
    protected override IRepositorioDePedidos Criar(params Pedido[] pedidos) =>
        new RepositorioDePedidosEmMemoria(pedidos);
}

public class RepositorioCsvTests : RepositorioContratoTests
{
    private readonly string _pasta = Path.Combine(Path.GetTempPath(), "cantina-" + Guid.NewGuid().ToString("N"));

    protected override IRepositorioDePedidos Criar(params Pedido[] pedidos)
    {
        Directory.CreateDirectory(_pasta);
        var entrada = Path.Combine(_pasta, "pedidos.csv");

        var linhas = new List<string> { "id;cliente;data;itens" };
        foreach (var p in pedidos)
        {
            var itens = string.Join("|", p.Itens.Select(i =>
                i.Nome + ":" + i.Preco.ToString("0.00").Replace('.', ',') + ":" + i.Quantidade));
            linhas.Add(string.Join(";", p.Id, p.Cliente, p.Data.ToString("yyyy-MM-dd"), itens));
        }
        File.WriteAllLines(entrada, linhas, Encoding.UTF8);

        return new RepositorioDePedidosCsv(entrada, Path.Combine(_pasta, "comandas.csv"));
    }

    public override void Dispose()
    {
        if (Directory.Exists(_pasta)) Directory.Delete(_pasta, recursive: true);
        GC.SuppressFinalize(this);
    }
}
