using System.Globalization;
using System.Text;
using Cantina.Aplicacao;
using Cantina.Dominio;
using Cantina.Infra;

namespace Cantina;

/*
 * O ponto de entrada: monta as peças concretas, entrega para o serviço e
 * apresenta o resultado. É o único lugar do programa que conhece todo mundo.
 *
 * Trocar qual adaptador é usado é mudar uma linha: a que escolhe entre
 * RepositorioDePedidosCsv e RepositorioDePedidosEmMemoria. O domínio não
 * fica sabendo da diferença.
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

        foreach (var comanda in resumo.Comandas) ImprimirComanda(comanda);
        ImprimirResumo(resumo);
    }

    private static void ImprimirComanda(Comanda pedido)
    {
        Console.WriteLine("Pedido #" + pedido.Id + "  -  " + pedido.Cliente + "  -  " + pedido.Data.ToString("yyyy-MM-dd"));
        Console.WriteLine("-------------------------------------");

        foreach (var item in pedido.Itens)
        {
            var nome = item.Nome.PadRight(24);
            Console.WriteLine("  " + nome + item.Quantidade + " x " + Dinheiro(item.Preco) + "   = " + Dinheiro(item.Valor));
        }

        if (pedido.EhComboCompleto) Console.WriteLine("  >> COMBO COMPLETO! desconto de 10%");
        if (pedido.TemCupomDeFidelidade) Console.WriteLine("  >> CUPOM DE FIDELIDADE! desconto de 5%");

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
        Console.WriteLine("  Cupons concedidos:   " + resumo.CuponsConcedidos);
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
}
