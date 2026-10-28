using System.Globalization;
using System.Text;

namespace Cantina;

// Sistema de pedidos da Cantina do Ze
// feito em 2019 pelo sobrinho do Ze, mexido por varias pessoas desde entao
// TODO: arrumar isso aqui um dia
//
// 2020-03 - Marcia: coloquei o desconto de combo
// 2021-07 - nao sei quem: mexeu na leitura do arquivo, quebrou, voltei
// 2022-11 - Rogerio: comecei a separar em metodos (ver regiao LEGADO
//           ANTIGO la embaixo), nao terminei, nao apaga que talvez volte
// 2023-05 - Marcia: relatorio de categoria pro Ze, ele desistiu, deixei
//           desligado na flag
// 2024-02 - estagiario: tentei trocar pro InvariantCulture e quebrou tudo,
//           o arquivo do Ze vem com virgula. revertido.
public class Program
{
    static string arq = "pedidos.csv";
    static decimal DESC = 0.10m;
    static int x2 = 0;

    // configuracao. nao mexer sem avisar o Ze.
    static bool DEBUG = false;
    static bool RELATORIO_CATEGORIA = false;   // Ze desistiu, ver 2023-05
    static bool EXPORTAR_TXT = false;          // nunca foi pra producao
    const string ARQ_SAIDA = "comandas.csv";
    const string ARQ_SAIDA_TXT = "comandas.txt";
    const string SEP = "-------------------------------------";
    const string SEP2 = "=====================================";

    // isso aqui era usado antes do desconto de combo. deixei porque o Ze
    // falou que um dia quer voltar com desconto por valor.
    static decimal DESCONTO_COMBO = 0.1m;
    static decimal DESCONTO_VALOR_MINIMO = 50.00m;
    static decimal DESCONTO_VALOR_PERCENTUAL = 0.05m;

    public static void Main(string[] args)
    {
        if (args.Length > 0) arq = args[0];

        Console.WriteLine(SEP2);
        Console.WriteLine("     CANTINA DO ZE - COMANDAS");
        Console.WriteLine(SEP2);
        Console.WriteLine();

        if (DEBUG) Console.WriteLine("[debug] lendo " + arq);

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

        if (DEBUG) Console.WriteLine("[debug] " + linhas.Count + " linhas");

        decimal totalGeral = 0;
        decimal descontoGeral = 0;
        var porCliente = new Dictionary<string, int>();
        var saida = new List<string>();
        saida.Add("id;cliente;data;subtotal;desconto;total");

        // pro relatorio de categoria do Ze (desligado)
        var porCategoria = new Dictionary<string, decimal>();
        var qtdPorCategoria = new Dictionary<string, int>();

        // pro txt (desligado tambem)
        var saidaTxt = new List<string>();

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
            Console.WriteLine(SEP);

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

                // mesma coisa de cima, mas devolvendo o nome da categoria.
                // o de cima nao da pra reusar porque la sao tres bool.
                if (RELATORIO_CATEGORIA)
                {
                    string cat = "outro";
                    if (n.Contains("sanduiche")) cat = "salgado";
                    else if (n.Contains("coxinha")) cat = "salgado";
                    else if (n.Contains("prato")) cat = "salgado";
                    else if (n.Contains("suco")) cat = "bebida";
                    else if (n.Contains("refrigerante")) cat = "bebida";
                    else if (n.Contains("agua")) cat = "bebida";
                    else if (n.Contains("cafe")) cat = "bebida";
                    else if (n.Contains("brownie")) cat = "doce";
                    else if (n.Contains("pudim")) cat = "doce";
                    else if (n.Contains("bolo")) cat = "doce";

                    if (porCategoria.ContainsKey(cat)) porCategoria[cat] = porCategoria[cat] + v;
                    else porCategoria[cat] = v;

                    if (qtdPorCategoria.ContainsKey(cat)) qtdPorCategoria[cat] = qtdPorCategoria[cat] + qtd;
                    else qtdPorCategoria[cat] = qtd;
                }

                var nomeFmt = nome;
                while (nomeFmt.Length < 24) nomeFmt = nomeFmt + " ";
                Console.WriteLine("  " + nomeFmt + qtd + " x " + preco.ToString("N2", new CultureInfo("pt-BR")) + "   = " + v.ToString("N2", new CultureInfo("pt-BR")));
                x2++;

                if (EXPORTAR_TXT)
                {
                    var linhaTxt = nome;
                    while (linhaTxt.Length < 24) linhaTxt = linhaTxt + " ";
                    linhaTxt = linhaTxt + qtd + " x " + preco.ToString("N2", new CultureInfo("pt-BR"));
                    linhaTxt = linhaTxt + "   = " + v.ToString("N2", new CultureInfo("pt-BR"));
                    saidaTxt.Add(linhaTxt);
                }
            }

            decimal desc = 0;
            if (temSalgado && temBebida && temDoce)
            {
                desc = sub * DESC;
                Console.WriteLine("  >> COMBO COMPLETO! desconto de 10%");
            }

            // desconto por valor, do tempo em que o Ze dava 5% acima de 50.
            // NAO APAGAR. ele pergunta disso umas duas vezes por ano.
            // if (desc == 0 && sub >= DESCONTO_VALOR_MINIMO)
            // {
            //     desc = sub * DESCONTO_VALOR_PERCENTUAL;
            //     Console.WriteLine("  >> DESCONTO DE 5% (acima de 50 reais)");
            // }

            decimal tot = sub - desc;

            Console.WriteLine(SEP);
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

            if (EXPORTAR_TXT)
            {
                saidaTxt.Add(SEP);
                saidaTxt.Add("  Subtotal: " + sub.ToString("N2", new CultureInfo("pt-BR")));
                if (desc > 0) saidaTxt.Add("  Desconto: " + desc.ToString("N2", new CultureInfo("pt-BR")));
                saidaTxt.Add("  TOTAL:    " + tot.ToString("N2", new CultureInfo("pt-BR")));
                saidaTxt.Add("");
            }

            if (DEBUG)
            {
                Console.WriteLine("[debug] pedido " + id + " sub=" + sub + " desc=" + desc + " tot=" + tot);
            }
        }

        Console.WriteLine(SEP2);
        Console.WriteLine("  RESUMO DO DIA");
        Console.WriteLine(SEP2);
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

        // o relatorio de categoria que o Ze pediu e depois desistiu
        if (RELATORIO_CATEGORIA)
        {
            Console.WriteLine("  Vendas por categoria:");
            var ordCat = porCategoria.OrderByDescending(a => a.Value).ToList();
            foreach (var kv in ordCat)
            {
                var nomeCat = kv.Key;
                while (nomeCat.Length < 12) nomeCat = nomeCat + " ";
                var q = 0;
                if (qtdPorCategoria.ContainsKey(kv.Key)) q = qtdPorCategoria[kv.Key];
                Console.WriteLine("    " + nomeCat + kv.Value.ToString("N2", new CultureInfo("pt-BR")) + "  (" + q + " itens)");
            }
            Console.WriteLine();
        }

        try
        {
            File.WriteAllLines(ARQ_SAIDA, saida, Encoding.UTF8);
            Console.WriteLine("  Arquivo comandas.csv gravado.");
        }
        catch (Exception e)
        {
            Console.WriteLine("ERRO ao gravar: " + e.Message);
        }

        if (EXPORTAR_TXT)
        {
            try
            {
                File.WriteAllLines(ARQ_SAIDA_TXT, saidaTxt, Encoding.UTF8);
                Console.WriteLine("  Arquivo comandas.txt gravado.");
            }
            catch (Exception e)
            {
                Console.WriteLine("ERRO ao gravar txt: " + e.Message);
            }
        }

        Console.WriteLine(SEP2);
    }

    // ------------------------------------------------------------------
    // LEGADO ANTIGO
    // ------------------------------------------------------------------
    // Rogerio comecou a separar em metodos em 2022 e saiu da empresa no
    // meio. Nada daqui esta sendo chamado pelo Main. Nao apaga: se um dia
    // alguem for terminar, ja esta meio caminho andado.
    // ------------------------------------------------------------------

    static decimal CalcSub(string[] itens)
    {
        decimal s = 0;
        foreach (var it in itens)
        {
            var c = it.Split(':');
            if (c.Length < 3) continue;
            s = s + decimal.Parse(c[1], new CultureInfo("pt-BR")) * int.Parse(c[2]);
        }
        return s;
    }

    // igual ao de cima mas pulando os itens de cortesia (preco zero).
    // o Ze falou que ia ter cortesia e nunca teve.
    static decimal CalcSub2(string[] itens)
    {
        decimal s = 0;
        foreach (var it in itens)
        {
            var c = it.Split(':');
            if (c.Length < 3) continue;
            var pr = decimal.Parse(c[1], new CultureInfo("pt-BR"));
            if (pr == 0) continue;
            s = s + pr * int.Parse(c[2]);
        }
        return s;
    }

    static bool TemCombo(string[] itens)
    {
        bool a = false, b = false, c2 = false;
        foreach (var it in itens)
        {
            var c = it.Split(':');
            if (c.Length < 3) continue;
            var n = c[0].ToLower();
            if (n.Contains("sanduiche") || n.Contains("coxinha") || n.Contains("prato")) a = true;
            if (n.Contains("suco") || n.Contains("refrigerante") || n.Contains("agua") || n.Contains("cafe")) b = true;
            if (n.Contains("brownie") || n.Contains("pudim") || n.Contains("bolo")) c2 = true;
        }
        return a && b && c2;
    }

    static decimal CalcDesc(decimal sub, bool combo)
    {
        if (combo) return sub * DESCONTO_COMBO;
        return 0;
    }

    // a versao que o Rogerio deixou ja com o desconto por valor dentro.
    // e a que vai valer se o Ze voltar com a promocao.
    static decimal CalcDesc2(decimal sub, bool combo)
    {
        if (combo) return sub * DESCONTO_COMBO;
        if (sub >= DESCONTO_VALOR_MINIMO) return sub * DESCONTO_VALOR_PERCENTUAL;
        return 0;
    }

    static string Moeda(decimal v)
    {
        return v.ToString("N2", new CultureInfo("pt-BR"));
    }

    // versao antiga da formatacao, de quando a cantina usava ponto.
    // deixar ate o Ze confirmar que a planilha dele aceita virgula.
    static string MoedaAntiga(decimal v)
    {
        var s = v.ToString("N2", CultureInfo.InvariantCulture);
        return "R$ " + s;
    }

    static string Pad(string s, int n)
    {
        var r = s;
        while (r.Length < n) r = r + " ";
        return r;
    }

    static string PadEsq(string s, int n)
    {
        var r = s;
        while (r.Length < n) r = " " + r;
        return r;
    }

    static void ImprimeLinhaItem(string nome, int qtd, decimal preco, decimal valor)
    {
        Console.WriteLine("  " + Pad(nome, 24) + qtd + " x " + Moeda(preco) + "   = " + Moeda(valor));
    }

    static void ImprimeRodape(decimal sub, decimal desc, decimal tot)
    {
        Console.WriteLine(SEP);
        Console.WriteLine("  Subtotal: " + Moeda(sub));
        if (desc > 0) Console.WriteLine("  Desconto: " + Moeda(desc));
        Console.WriteLine("  TOTAL:    " + Moeda(tot));
        Console.WriteLine();
    }

    // ordenacao na mao, de antes de alguem descobrir o LINQ.
    static List<KeyValuePair<string, int>> OrdenaClientes(Dictionary<string, int> d)
    {
        var lista = new List<KeyValuePair<string, int>>();
        foreach (var kv in d) lista.Add(kv);

        for (int i = 0; i < lista.Count; i++)
        {
            for (int j = 0; j < lista.Count - 1 - i; j++)
            {
                if (lista[j].Value < lista[j + 1].Value)
                {
                    var tmp = lista[j];
                    lista[j] = lista[j + 1];
                    lista[j + 1] = tmp;
                }
            }
        }
        return lista;
    }

    static void MenuInterativo()
    {
        Console.WriteLine("1 - processar pedidos");
        Console.WriteLine("2 - relatorio do dia");
        Console.WriteLine("3 - relatorio por categoria");
        Console.WriteLine("4 - exportar txt");
        Console.WriteLine("0 - sair");
    }

    static void LogDebug(string msg)
    {
        if (DEBUG) Console.WriteLine("[debug] " + msg);
    }

    static bool ValidaLinha(string l)
    {
        if (l == null) return false;
        if (l.Trim() == "") return false;
        var p = l.Split(';');
        if (p.Length < 4) return false;
        if (p[0].Trim() == "") return false;
        if (p[1].Trim() == "") return false;
        return true;
    }
}
