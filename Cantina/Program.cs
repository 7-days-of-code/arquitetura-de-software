using System.Globalization;
using System.Text;
using Cantina.Dominio;

namespace Cantina;

// Sistema de pedidos da Cantina do Ze
// feito em 2019, mexido por varias pessoas desde entao
// TODO: arrumar isso aqui um dia
public class Program
{
    static string arq = "pedidos.csv";
    static int x2 = 0;

    public static void Main(string[] args)
    {
        if (args.Length > 0) arq = args[0];

        Console.WriteLine("=====================================");
        Console.WriteLine("     CANTINA DO ZE - COMANDAS");
        Console.WriteLine("=====================================");
        Console.WriteLine();

        var linhas = new List<string>();
        try
        {
            if (!File.Exists(arq))
            {
                Console.WriteLine("ERRO: arquivo " + arq + " nao encontrado");
                return;
            }
            var todas = File.ReadAllLines(arq, Encoding.UTF8);
            for (int i = 1; i < todas.Length; i++)
            {
                if (todas[i].Trim() != "") linhas.Add(todas[i]);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("ERRO ao ler: " + e.Message);
            return;
        }

        decimal totalGeral = 0;
        decimal descontoGeral = 0;
        var porCliente = new Dictionary<string, int>();
        var saida = new List<string>();
        saida.Add("id;cliente;data;subtotal;desconto;total");

        foreach (var l in linhas)
        {
            var p = l.Split(';');
            if (p.Length < 4) { Console.WriteLine("linha ruim: " + l); continue; }

            var id = p[0];
            var cliente = p[1];
            var data = p[2];
            var itens = p[3].Split('|');

            // conta quantas vezes o cliente apareceu
            if (porCliente.ContainsKey(cliente)) porCliente[cliente] = porCliente[cliente] + 1;
            else porCliente[cliente] = 1;

            Console.WriteLine("Pedido #" + id + "  -  " + cliente + "  -  " + data);
            Console.WriteLine("-------------------------------------");

            var itensDoPedido = new List<Item>();
            foreach (var it in itens)
            {
                var c = it.Split(':');
                if (c.Length < 3) continue;

                itensDoPedido.Add(new Item(
                    c[0],
                    decimal.Parse(c[1], new CultureInfo("pt-BR")),
                    int.Parse(c[2])));
            }

            var pedido = new Pedido(id, cliente, DateOnly.Parse(data), itensDoPedido);

            foreach (var item in pedido.Itens)
            {
                var nomeFmt = item.Nome;
                while (nomeFmt.Length < 24) nomeFmt = nomeFmt + " ";
                Console.WriteLine("  " + nomeFmt + item.Quantidade + " x " + item.Preco.ToString("N2", new CultureInfo("pt-BR")) + "   = " + item.Valor.ToString("N2", new CultureInfo("pt-BR")));
                x2++;
            }

            if (pedido.EhComboCompleto) Console.WriteLine("  >> COMBO COMPLETO! desconto de 10%");

            decimal sub = pedido.Subtotal;
            decimal desc = pedido.Desconto;
            decimal tot = pedido.Total;

            Console.WriteLine("-------------------------------------");
            Console.WriteLine("  Subtotal: " + sub.ToString("N2", new CultureInfo("pt-BR")));
            if (desc > 0) Console.WriteLine("  Desconto: " + desc.ToString("N2", new CultureInfo("pt-BR")));
            Console.WriteLine("  TOTAL:    " + tot.ToString("N2", new CultureInfo("pt-BR")));
            Console.WriteLine();

            totalGeral = totalGeral + tot;
            descontoGeral = descontoGeral + desc;

            saida.Add(id + ";" + cliente + ";" + data + ";" +
                sub.ToString("N2", new CultureInfo("pt-BR")) + ";" +
                desc.ToString("N2", new CultureInfo("pt-BR")) + ";" +
                tot.ToString("N2", new CultureInfo("pt-BR")));
        }

        Console.WriteLine("=====================================");
        Console.WriteLine("  RESUMO DO DIA");
        Console.WriteLine("=====================================");
        Console.WriteLine("  Pedidos processados: " + linhas.Count);
        Console.WriteLine("  Itens vendidos:      " + x2);
        Console.WriteLine("  Descontos dados:     " + descontoGeral.ToString("N2", new CultureInfo("pt-BR")));
        Console.WriteLine("  Faturamento:         " + totalGeral.ToString("N2", new CultureInfo("pt-BR")));
        Console.WriteLine();

        Console.WriteLine("  Clientes mais frequentes:");
        var ordenado = porCliente.OrderByDescending(a => a.Value).ToList();
        foreach (var kv in ordenado)
        {
            if (kv.Value > 1) Console.WriteLine("    " + kv.Key + ": " + kv.Value + " pedidos");
        }
        Console.WriteLine();

        try
        {
            File.WriteAllLines("comandas.csv", saida, Encoding.UTF8);
            Console.WriteLine("  Arquivo comandas.csv gravado.");
        }
        catch (Exception e)
        {
            Console.WriteLine("ERRO ao gravar: " + e.Message);
        }

        Console.WriteLine("=====================================");
    }
}
