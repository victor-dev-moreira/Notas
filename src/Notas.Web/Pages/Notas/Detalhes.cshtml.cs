using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Notas.Aplicacao;
using Notas.Dominio;
using Usuario = Notas.Infraestrutura.Conta;

namespace Notas.Web.Pages.Notas;

public sealed class DetalhesModel(NotasPrivadas notas, UserManager<Usuario> contas) : PageModel
{
    public Nota Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(Guid id, CancellationToken cancelamento)
    {
        var autorId = contas.GetUserId(User);
        if (autorId is null)
        {
            return Challenge();
        }

        var nota = await notas.BuscarAsync(id, autorId, cancelamento);
        if (nota is null)
        {
            return NotFound();
        }

        Item = nota;
        return Page();
    }
}
