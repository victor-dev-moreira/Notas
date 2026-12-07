using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Notas.Dominio;

namespace Notas.Infraestrutura;

public sealed class NotasDbContext(DbContextOptions<NotasDbContext> options)
    : IdentityUserContext<Conta>(options)
{
    public DbSet<Nota> Notas => Set<Nota>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        var conta = builder.Entity<Conta>();
        conta.Property(item => item.Nome).HasMaxLength(Conta.LimiteNome).IsRequired();
        conta.HasIndex(item => item.NormalizedEmail).IsUnique();

        var nota = builder.Entity<Nota>();
        nota.Property(item => item.Titulo).HasMaxLength(Nota.LimiteTitulo).IsRequired();
        nota.Property(item => item.Descricao).HasMaxLength(Nota.LimiteDescricao);
        nota.HasOne<Conta>().WithMany().HasForeignKey(item => item.AutorId);
    }
}
