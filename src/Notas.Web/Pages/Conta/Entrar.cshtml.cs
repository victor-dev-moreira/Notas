using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Usuario = Notas.Infraestrutura.Conta;

namespace Notas.Web.Pages.Conta;

public sealed class EntrarModel(SignInManager<Usuario> sessao) : PageModel
{
    [BindProperty]
    public EntrarInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var resultado = await sessao.PasswordSignInAsync(
            Input.Email.Trim(), Input.Senha, isPersistent: false, lockoutOnFailure: true);

        if (!resultado.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "E-mail ou senha incorretos.");
            return Page();
        }

        return Url.IsLocalUrl(ReturnUrl) ? LocalRedirect(ReturnUrl) : RedirectToPage("/Notas/Index");
    }

    public sealed class EntrarInput
    {
        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Informe seu e-mail.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(254)]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Informe sua senha.")]
        [DataType(DataType.Password)]
        [StringLength(128)]
        public string Senha { get; set; } = "";
    }
}
