using Notas.Dominio;

namespace Notas.Aplicacao;

public interface IRepositorioNotas
{
    Task AdicionarAsync(Nota nota, CancellationToken cancelamento);
    Task<IReadOnlyList<Nota>> ListarDoAutorAsync(string autorId, CancellationToken cancelamento);
    Task<Nota?> BuscarDoAutorAsync(Guid id, string autorId, CancellationToken cancelamento);
}
