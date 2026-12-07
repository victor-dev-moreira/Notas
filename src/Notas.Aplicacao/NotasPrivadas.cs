using Notas.Dominio;

namespace Notas.Aplicacao;

public sealed class NotasPrivadas(IRepositorioNotas repositorio)
{
    public async Task<Nota> CriarAsync(
        string autorId, string titulo, string? descricao, CancellationToken cancelamento)
    {
        var nota = Nota.Criar(autorId, titulo, descricao);
        await repositorio.AdicionarAsync(nota, cancelamento);
        return nota;
    }

    public Task<IReadOnlyList<Nota>> ListarAsync(string autorId, CancellationToken cancelamento)
    {
        return repositorio.ListarDoAutorAsync(autorId, cancelamento);
    }

    public Task<Nota?> BuscarAsync(Guid id, string autorId, CancellationToken cancelamento)
    {
        return repositorio.BuscarDoAutorAsync(id, autorId, cancelamento);
    }
}
