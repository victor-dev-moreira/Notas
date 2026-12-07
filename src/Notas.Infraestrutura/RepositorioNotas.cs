using Microsoft.EntityFrameworkCore;
using Notas.Aplicacao;
using Notas.Dominio;

namespace Notas.Infraestrutura;

public sealed class RepositorioNotas(NotasDbContext banco) : IRepositorioNotas
{
    public async Task AdicionarAsync(Nota nota, CancellationToken cancelamento)
    {
        banco.Notas.Add(nota);
        await banco.SaveChangesAsync(cancelamento);
    }

    public async Task<IReadOnlyList<Nota>> ListarDoAutorAsync(
        string autorId, CancellationToken cancelamento)
    {
        return await DoAutor(autorId)
            .OrderBy(nota => nota.Titulo)
            .ThenBy(nota => nota.Id)
            .ToListAsync(cancelamento);
    }

    public Task<Nota?> BuscarDoAutorAsync(Guid id, string autorId, CancellationToken cancelamento)
    {
        return DoAutor(autorId).SingleOrDefaultAsync(nota => nota.Id == id, cancelamento);
    }

    private IQueryable<Nota> DoAutor(string autorId)
    {
        return banco.Notas.AsNoTracking().Where(nota => nota.AutorId == autorId);
    }
}
