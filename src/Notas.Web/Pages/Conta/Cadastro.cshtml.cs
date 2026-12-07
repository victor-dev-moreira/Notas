using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Usuario = Notas.Infraestrutura.Conta;

namespace Notas.Web.Pages.Conta;

public sealed class CadastroModel(UserManager<Usuario> contas, SignInManager<Usuario> sessao) : PageModel
{
    [BindProperty]
    public CadastroInput Input { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var email = Input.Email.Trim();
        var usuario = new Usuario { Nome = Input.Nome.Trim(), Email = email, UserName = email };

        IdentityResult resultado;
        try
        {
            resultado = await contas.CreateAsync(usuario, Input.Senha);
        }
        catch (DbUpdateException erro) when (erro.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            return EmailJaCadastrado();
        }

        if (resultado.Errors.Any(erro => erro.Code is "DuplicateUserName" or "DuplicateEmail"))
        {
            return EmailJaCadastrado();
        }

        if (!resultado.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Confira o e-mail e a senha e tente novamente.");
            return Page();
        }

        await sessao.SignInAsync(usuario, isPersistent: false);
        return RedirectToPage("/Notas/Index");
    }

    private IActionResult EmailJaCadastrado()
    {
        ModelState.AddModelError("Input.Email", "Este e-mail já tem uma conta.");
        return Page();
    }

    public sealed class CadastroInput
    {
        [Required(ErrorMessage = "Informe seu nome.")]
        [StringLength(Usuario.LimiteNome, ErrorMessage = "O nome deve ter até {1} caracteres.")]
        public string Nome { get; set; } = "";

        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Informe seu e-mail.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(254, ErrorMessage = "O e-mail deve ter até {1} caracteres.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Informe sua senha.")]
        [DataType(DataType.Password)]
        [StringLength(128, MinimumLength = Usuario.MinimoSenha, ErrorMessage = "A senha deve ter entre {2} e {1} caracteres.")]
        public string Senha { get; set; } = "";
    }
}
