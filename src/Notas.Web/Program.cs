using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notas.Aplicacao;
using Notas.Infraestrutura;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<NotasDbContext>((servicos, options) =>
{
    var configuracao = servicos.GetRequiredService<IConfiguration>();
    var conexao = configuracao.GetConnectionString("Notas")
        ?? throw new InvalidOperationException("Configure a conexão Notas.");
    options.UseSqlite(conexao);
});
builder.Services.AddScoped<IRepositorioNotas, RepositorioNotas>();
builder.Services.AddScoped<NotasPrivadas>();

builder.Services.AddIdentityCore<Conta>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = Conta.MinimoSenha;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
})
    .AddEntityFrameworkStores<NotasDbContext>()
    .AddSignInManager();

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
builder.Services.ConfigureApplicationCookie(options => options.LoginPath = "/entrar");
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Notas");
    options.Conventions.ConfigureFilter(new ResponseCacheAttribute
    {
        NoStore = true,
        Location = ResponseCacheLocation.None
    });
});

var app = builder.Build();

using (var escopo = app.Services.CreateScope())
{
    var banco = escopo.ServiceProvider.GetRequiredService<NotasDbContext>();
    await banco.Database.MigrateAsync();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.Run();

public partial class Program;
