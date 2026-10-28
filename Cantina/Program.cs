using System.Globalization;
using System.Text;

namespace Cantina;

// Sistema de pedidos da Cantina do Ze
// feito em 2019, mexido por varias pessoas desde entao
// TODO: arrumar isso aqui um dia
public class Program
{
    static string arq = "pedidos.csv";
    static decimal DESC = 0.10m;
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

            decimal sub = 0;
            bool temSalgado = false;
            bool temBebida = false;
            bool temDoce = false;

            foreach (var it in itens)
            {
                var c = it.Split(':');
                if (c.Length < 3) continue;

                var nome = c[0];
                decimal preco = decimal.Parse(c[1], new CultureInfo("pt-BR"));
                int qtd = int.Parse(c[2]);

                decimal v = preco * qtd;
                sub = sub + v;

                // descobre o tipo pelo nome (gambiarra, mas funciona)
                var n = nome.ToLower();
                if (n.Contains("sanduiche") || n.Contains("coxinha") || n.Contains("prato")) temSalgado = true;
                if (n.Contains("suco") || n.Contains("refrigerante") || n.Contains("agua") || n.Contains("cafe")) temBebida = true;
                if (n.Contains("brownie") || n.Contains("pudim") || n.Contains("bolo")) temDoce = true;

                var nomeFmt = nome;
                while (nomeFmt.Length < 24) nomeFmt = nomeFmt + " ";
                Console.WriteLine("  " + nomeFmt + qtd + " x " + preco.ToString("N2", new CultureInfo("pt-BR")) + "   = " + v.ToString("N2", new CultureInfo("pt-BR")));
                x2++;
            }

            decimal desc = 0;
            if (temSalgado && temBebida && temDoce)
            {
                desc = sub * DESC;
                Console.WriteLine("  >> COMBO COMPLETO! desconto de 10%");
            }

            decimal tot = sub - desc;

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
