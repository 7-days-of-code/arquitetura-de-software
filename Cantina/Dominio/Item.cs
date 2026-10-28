namespace Cantina.Dominio;

/*
 * Um item dentro de um pedido: o que é, quanto custa e quantos.
 *
 * É um record porque é valor puro — dois itens com os mesmos dados são o
 * mesmo item, e nada aqui muda depois de criado.
 */
public record Item(string Nome, decimal Preco, int Quantidade)
{
    public decimal Valor => Calculos.ValorDoItem(Preco, Quantidade);

    public string Categoria => Calculos.Categoria(Nome);
}
