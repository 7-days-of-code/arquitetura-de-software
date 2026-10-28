namespace Cantina.Dominio;

/*
 * A porta.
 *
 * Repare em QUEM declara este contrato: o domínio. Ele não se adapta ao
 * formato do CSV — ele diz de que precisa, e quem guarda os dados que se
 * vire para cumprir. É essa inversão que faz a seta mudar de lado.
 *
 * E repare também no arquivo em que isto mora: dentro de Dominio/, não de
 * Infra/. Se a interface morasse junto do adaptador, a dependência
 * continuaria apontando para fora, só que com mais cerimônia.
 */
public interface IRepositorioDePedidos
{
    IReadOnlyList<Pedido> BuscarTodos();

    void SalvarComandas(IReadOnlyList<Comanda> comandas);
}
