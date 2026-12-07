using Microsoft.AspNetCore.Identity;

namespace Notas.Infraestrutura;

public sealed class Conta : IdentityUser
{
    public const int LimiteNome = 100;
    public const int MinimoSenha = 12;

    public string Nome { get; set; } = "";
}
