using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Notas.Aplicacao;
using Notas.Dominio;
using Usuario = Notas.Infraestrutura.Conta;

namespace Notas.Web.Pages.Notas;

public sealed class CriarModel(NotasPrivadas notas, UserManager<Usuario> contas) : PageModel
{
    [BindProperty]
    public NotaInput Input { get; set; } = new();

    public async Task<IActionResult> OnPostAsync(CancellationToken cancelamento)
    {
        var autorId = contas.GetUserId(User);
        if (autorId is null)
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var nota = await notas.CriarAsync(autorId, Input.Titulo, Input.Descricao, cancelamento);
        return RedirectToPage("Detalhes", new { id = nota.Id });
    }

    public sealed class NotaInput
    {
        [Display(Name = "Título")]
        [Required(ErrorMessage = "Informe um título.")]
        [StringLength(Nota.LimiteTitulo, ErrorMessage = "O título deve ter até {1} caracteres.")]
        public string Titulo { get; set; } = "";

        [Display(Name = "Descrição (opcional)")]
        [StringLength(Nota.LimiteDescricao, ErrorMessage = "A descrição deve ter até {1} caracteres.")]
        public string? Descricao { get; set; }
    }
}
