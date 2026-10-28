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
        _repositorio.SalvarComandas(pedidos);
        return new ResumoDoDia(pedidos);
    }
}
