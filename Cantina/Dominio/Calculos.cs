namespace Cantina.Dominio;

/*
 * As contas da cantina, separadas de tudo o que conversa com o mundo.
 *
 * Nenhum método aqui lê arquivo, imprime no terminal ou olha o relógio:
 * recebem o que precisam por parâmetro e devolvem o resultado. É isso que
 * os torna testáveis em milissegundos, sem preparar cenário nenhum.
 */
public static class Calculos
{
    public const decimal PercentualDoComboCompleto = 0.10m;

    public static decimal ValorDoItem(decimal preco, int quantidade) => preco * quantidade;

    public static decimal Subtotal(IEnumerable<(decimal Preco, int Quantidade)> itens)
    {
        decimal soma = 0;
        foreach (var item in itens) soma += ValorDoItem(item.Preco, item.Quantidade);
        return soma;
    }

    // A categoria sai do nome do produto. É frágil — um produto novo cai em
    // "outro" sem avisar — mas é o comportamento de hoje, e refatorar não
    // muda comportamento. Fica anotado para virar decisão no Dia 7.
    public static string Categoria(string nome)
    {
        var n = nome.ToLower();
        if (n.Contains("sanduiche") || n.Contains("coxinha") || n.Contains("prato")) return "salgado";
        if (n.Contains("suco") || n.Contains("refrigerante") || n.Contains("agua") || n.Contains("cafe")) return "bebida";
        if (n.Contains("brownie") || n.Contains("pudim") || n.Contains("bolo")) return "doce";
        return "outro";
    }

    // O combo da casa é salgado + bebida + doce no mesmo pedido.
    public static bool EhComboCompleto(IEnumerable<string> nomesDosItens)
    {
        bool salgado = false, bebida = false, doce = false;
        foreach (var nome in nomesDosItens)
        {
            switch (Categoria(nome))
            {
                case "salgado": salgado = true; break;
                case "bebida": bebida = true; break;
                case "doce": doce = true; break;
            }
        }
        return salgado && bebida && doce;
    }

    public static decimal Desconto(decimal subtotal, bool comboCompleto) =>
        comboCompleto ? subtotal * PercentualDoComboCompleto : 0m;

    public static decimal Total(decimal subtotal, decimal desconto) => subtotal - desconto;
}
