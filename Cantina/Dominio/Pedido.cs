namespace Cantina.Dominio;

/*
 * O pedido da cantina — e as regras que governam o pedido.
 *
 * A mudança do Dia 3 é esta: o dado e a regra passam a morar no mesmo
 * lugar. Em vez de um método solto que recebe uma lista e devolve um
 * número, o Pedido sabe calcular o próprio total. Quando a regra do combo
 * mudar, só existe um arquivo onde ela pode estar.
 *
 * Repare no que o Pedido NÃO faz: não lê CSV, não imprime comanda, não se
 * grava. Ele calcula e decide. Guardar e mostrar é problema de outra gente.
 */
public class Pedido
{
    public string Id { get; }
    public string Cliente { get; }
    public DateOnly Data { get; }
    public IReadOnlyList<Item> Itens { get; }

    public Pedido(string id, string cliente, DateOnly data, IEnumerable<Item> itens)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Pedido precisa de identificador.", nameof(id));
        if (string.IsNullOrWhiteSpace(cliente))
            throw new ArgumentException("Pedido precisa de cliente.", nameof(cliente));

        var lista = (itens ?? Array.Empty<Item>()).ToList();
        // Um pedido vazio não deveria existir. Recusar aqui faz o erro
        // aparecer na hora, e não três métodos adiante com mensagem estranha.
        if (lista.Count == 0)
            throw new ArgumentException("Pedido precisa de pelo menos um item.", nameof(itens));

        Id = id;
        Cliente = cliente;
        Data = data;
        Itens = lista;
    }

    public decimal Subtotal => Calculos.Subtotal(Itens.Select(i => (i.Preco, i.Quantidade)));

    public bool EhComboCompleto => Calculos.EhComboCompleto(Itens.Select(i => i.Nome));

    public decimal Desconto => Calculos.Desconto(Subtotal, EhComboCompleto);

    public decimal Total => Calculos.Total(Subtotal, Desconto);

    public int QuantidadeDeItens => Itens.Count;
}
