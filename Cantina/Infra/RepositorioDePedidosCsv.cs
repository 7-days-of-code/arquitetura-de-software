using System.Globalization;
using System.Text;
using Cantina.Dominio;

namespace Cantina.Infra;

/*
 * O adaptador que cumpre a porta lendo e gravando CSV.
 *
 * É aqui — e só aqui — que o programa sabe que existe ponto e vírgula,
 * barra vertical e vírgula decimal. A conversão para os tipos do domínio
 * acontece nesta fronteira: o domínio recebe decimal e DateOnly, nunca
 * string, porque no arquivo tudo é texto e isso é problema do adaptador.
 */
public class RepositorioDePedidosCsv : IRepositorioDePedidos
{
    private static readonly CultureInfo PtBr = new("pt-BR");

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

            pedidos.Add(new Pedido(
                campos[0],
                campos[1],
                DateOnly.Parse(campos[2]),
                LerItens(campos[3])));
        }

        return pedidos;
    }

    public void SalvarComandas(IReadOnlyList<Comanda> comandas)
    {
        // O cupom do Dia 6 NÃO virou coluna nova aqui, e isso foi escolha.
        // Este arquivo é contrato com quem está do lado de fora: a planilha
        // que a contabilidade do Zé abre todo mês. Mudar o cabeçalho quebra
        // quem lê, e o cupom já está dentro do desconto. Regra nova por si
        // só não justifica mexer no formato que outra pessoa consome.
        var linhas = new List<string> { "id;cliente;data;subtotal;desconto;total" };
        foreach (var c in comandas)
        {
            linhas.Add(string.Join(";",
                c.Id, c.Cliente, c.Data.ToString("yyyy-MM-dd"),
                c.Subtotal.ToString("N2", PtBr),
                c.Desconto.ToString("N2", PtBr),
                c.Total.ToString("N2", PtBr)));
        }
        File.WriteAllLines(_saida, linhas, Encoding.UTF8);
    }

    private static List<Item> LerItens(string bruto)
    {
        var itens = new List<Item>();
        foreach (var pedaco in bruto.Split('|'))
        {
            var partes = pedaco.Split(':');
            if (partes.Length < 3) continue;
            itens.Add(new Item(partes[0], decimal.Parse(partes[1], PtBr), int.Parse(partes[2])));
        }
        return itens;
    }
}
