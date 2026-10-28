using Cantina.Dominio;

namespace Cantina.Aplicacao;

/*
 * Orquestra o dia: busca os pedidos, manda guardar as comandas e devolve o
 * resumo. Não sabe de onde os pedidos vêm nem para onde vão — recebe a
 * porta pronta pelo construtor e conversa só com ela.
 */
public class ServicoDeComandas
{
    private readonly IRepositorioDePedidos _repositorio;

    public ServicoDeComandas(IRepositorioDePedidos repositorio) =>
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));

    public ResumoDoDia ProcessarODia()
    {
        var pedidos = _repositorio.BuscarTodos();

        // Quem ganhou cupom depende do dia inteiro, não de um pedido só.
        var comCupom = Fidelidade.ClientesComCupom(pedidos);
        var comandas = pedidos
            .Select(p => new Comanda(p, comCupom.Contains(p.Cliente)))
            .ToList();

        _repositorio.SalvarComandas(comandas);
        return new ResumoDoDia(comandas);
    }
}
