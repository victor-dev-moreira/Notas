using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Usuario = Notas.Infraestrutura.Conta;

namespace Notas.Web.Pages.Conta;

[Authorize]
public sealed class SairModel(SignInManager<Usuario> sessao) : PageModel
{
    public IActionResult OnGet()
    {
        return RedirectToPage("/Notas/Index");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await sessao.SignOutAsync();
        return RedirectToPage("/Index");
    }
}
