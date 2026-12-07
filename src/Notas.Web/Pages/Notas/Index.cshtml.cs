using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Notas.Aplicacao;
using Notas.Dominio;
using Usuario = Notas.Infraestrutura.Conta;

namespace Notas.Web.Pages.Notas;

public sealed class IndexModel(NotasPrivadas notas, UserManager<Usuario> contas) : PageModel
{
    public IReadOnlyList<Nota> Itens { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(CancellationToken cancelamento)
    {
        var autorId = contas.GetUserId(User);
        if (autorId is null)
        {
            return Challenge();
        }

        Itens = await notas.ListarAsync(autorId, cancelamento);
        return Page();
    }
}
