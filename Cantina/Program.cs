using System.Globalization;
using System.Text;
using Cantina.Aplicacao;
using Cantina.Dominio;

namespace Cantina;

/*
 * O ponto de entrada: monta as peças concretas, entrega para o serviço e
 * apresenta o resultado. É o único lugar do programa que conhece todo mundo.
 *
 * O adaptador de CSV ainda mora aqui dentro, como classe aninhada. No Dia 5
 * ele sai para a sua própria pasta, e aí dá para trocá-lo por outro sem
 * tocar em nada do domínio.
 */
public class Program
{
    private static readonly CultureInfo PtBr = new("pt-BR");

    public static void Main(string[] args)
    {
        var arquivo = args.Length > 0 ? args[0] : "pedidos.csv";

        Console.WriteLine("=====================================");
        Console.WriteLine("     CANTINA DO ZE - COMANDAS");
        Console.WriteLine("=====================================");
        Console.WriteLine();

        if (!File.Exists(arquivo))
        {
            Console.WriteLine("ERRO: arquivo " + arquivo + " nao encontrado");
            return;
        }

        // A montagem: aqui, e só aqui, se escolhe qual adaptador vai ser usado.
        IRepositorioDePedidos repositorio = new RepositorioDePedidosCsv(arquivo, "comandas.csv");
        var servico = new ServicoDeComandas(repositorio);

        ResumoDoDia resumo;
        try
        {
            resumo = servico.ProcessarODia();
        }
        catch (Exception e)
        {
            Console.WriteLine("ERRO ao processar: " + e.Message);
            return;
        }

        foreach (var pedido in resumo.Pedidos) ImprimirComanda(pedido);
        ImprimirResumo(resumo);
    }

    private static void ImprimirComanda(Pedido pedido)
    {
        Console.WriteLine("Pedido #" + pedido.Id + "  -  " + pedido.Cliente + "  -  " + pedido.Data.ToString("yyyy-MM-dd"));
        Console.WriteLine("-------------------------------------");

        foreach (var item in pedido.Itens)
        {
            var nome = item.Nome.PadRight(24);
            Console.WriteLine("  " + nome + item.Quantidade + " x " + Dinheiro(item.Preco) + "   = " + Dinheiro(item.Valor));
        }

        if (pedido.EhComboCompleto) Console.WriteLine("  >> COMBO COMPLETO! desconto de 10%");

        Console.WriteLine("-------------------------------------");
        Console.WriteLine("  Subtotal: " + Dinheiro(pedido.Subtotal));
        if (pedido.Desconto > 0) Console.WriteLine("  Desconto: " + Dinheiro(pedido.Desconto));
        Console.WriteLine("  TOTAL:    " + Dinheiro(pedido.Total));
        Console.WriteLine();
    }

    private static void ImprimirResumo(ResumoDoDia resumo)
    {
        Console.WriteLine("=====================================");
        Console.WriteLine("  RESUMO DO DIA");
        Console.WriteLine("=====================================");
        Console.WriteLine("  Pedidos processados: " + resumo.QuantidadeDePedidos);
        Console.WriteLine("  Itens vendidos:      " + resumo.ItensVendidos);
        Console.WriteLine("  Descontos dados:     " + Dinheiro(resumo.DescontosConcedidos));
        Console.WriteLine("  Faturamento:         " + Dinheiro(resumo.Faturamento));
        Console.WriteLine();

        Console.WriteLine("  Clientes mais frequentes:");
        foreach (var (cliente, pedidos) in resumo.ClientesFrequentes)
        {
            Console.WriteLine("    " + cliente + ": " + pedidos + " pedidos");
        }
        Console.WriteLine();

        Console.WriteLine("  Arquivo comandas.csv gravado.");
        Console.WriteLine("=====================================");
    }

    private static string Dinheiro(decimal valor) => valor.ToString("N2", PtBr);

    // ------------------------------------------------------------------
    // O adaptador de CSV — sai daqui no Dia 5.
    // ------------------------------------------------------------------
    private class RepositorioDePedidosCsv : IRepositorioDePedidos
    {
        private readonly string _entrada;
        private readonly string _saida;

        public RepositorioDePedidosCsv(string entrada, string saida)
        {
            _entrada = entrada;
            _saida = saida;
        }

        public IReadOnlyList<Pedido> BuscarTodos()
        {
            var pedidos = new List<Pedido>();
            var linhas = File.ReadAllLines(_entrada, Encoding.UTF8);

            for (int i = 1; i < linhas.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(linhas[i])) continue;

                var campos = linhas[i].Split(';');
                if (campos.Length < 4)
                {
                    Console.WriteLine("linha ruim: " + linhas[i]);
                    continue;
                }

                var itens = new List<Item>();
                foreach (var bruto in campos[3].Split('|'))
                {
                    var partes = bruto.Split(':');
                    if (partes.Length < 3) continue;
                    itens.Add(new Item(partes[0], decimal.Parse(partes[1], PtBr), int.Parse(partes[2])));
                }

                pedidos.Add(new Pedido(campos[0], campos[1], DateOnly.Parse(campos[2]), itens));
            }

            return pedidos;
        }

        public void SalvarComandas(IReadOnlyList<Pedido> pedidos)
        {
            var linhas = new List<string> { "id;cliente;data;subtotal;desconto;total" };
            foreach (var p in pedidos)
            {
                linhas.Add(string.Join(";",
                    p.Id, p.Cliente, p.Data.ToString("yyyy-MM-dd"),
                    p.Subtotal.ToString("N2", PtBr),
                    p.Desconto.ToString("N2", PtBr),
                    p.Total.ToString("N2", PtBr)));
            }
            File.WriteAllLines(_saida, linhas, Encoding.UTF8);
        }
    }
}
