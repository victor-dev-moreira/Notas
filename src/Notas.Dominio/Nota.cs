namespace Notas.Dominio;

public sealed class Nota
{
    public const int LimiteTitulo = 120;
    public const int LimiteDescricao = 2000;

    private Nota(Guid id, string autorId, string titulo, string? descricao)
    {
        Id = id;
        AutorId = autorId;
        Titulo = titulo;
        Descricao = descricao;
    }

    public Guid Id { get; private set; }
    public string AutorId { get; private set; }
    public string Titulo { get; private set; }
    public string? Descricao { get; private set; }

    public static Nota Criar(string autorId, string titulo, string? descricao)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(autorId);
        ArgumentException.ThrowIfNullOrWhiteSpace(titulo);

        titulo = titulo.Trim();
        descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();

        if (titulo.Length > LimiteTitulo)
        {
            throw new ArgumentException("O título é longo demais.", nameof(titulo));
        }

        if (descricao?.Length > LimiteDescricao)
        {
            throw new ArgumentException("A descrição é longa demais.", nameof(descricao));
        }

        return new Nota(Guid.NewGuid(), autorId, titulo, descricao);
    }
}
