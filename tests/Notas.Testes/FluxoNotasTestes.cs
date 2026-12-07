using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]

namespace Notas.Testes;

[TestClass]
public sealed class FluxoNotasTestes
{
    private const string EmailAna = "ana@example.test";
    private const string EmailBruno = "bruno@example.test";
    private const string SenhaFicticia = "Senha de teste da Ana";
    private const string TituloDaNota = "Roteiro de estudo";
    private const string DescricaoDaNota = "Ler sobre Razor Pages";

    [TestMethod]
    public async Task NotaPrivada_ApareceSoParaAutora_EmListaEPorLinkDireto()
    {
        using var site = new SiteTeste();
        using var ana = site.CriarNavegador();
        using var bruno = site.CriarNavegador();
        using var visitante = site.CriarNavegador();

        await RegistrarAsync(ana, "Ana", EmailAna);
        await RegistrarAsync(bruno, "Bruno", EmailBruno);

        using var criacao = await EnviarAsync(ana, "/Notas/Criar", new()
        {
            ["Input.Titulo"] = TituloDaNota,
            ["Input.Descricao"] = DescricaoDaNota
        });
        Assert.AreEqual(HttpStatusCode.Found, criacao.StatusCode);
        var enderecoDaNota = criacao.Headers.Location;
        Assert.IsNotNull(enderecoDaNota);

        StringAssert.Contains(await ana.GetStringAsync("/Notas"), TituloDaNota);
        using var acessoAna = await ana.GetAsync(enderecoDaNota);
        Assert.AreEqual(HttpStatusCode.OK, acessoAna.StatusCode);
        Assert.IsTrue(acessoAna.Headers.CacheControl?.NoStore == true);
        StringAssert.Contains(await LerPaginaAsync(acessoAna), DescricaoDaNota);
        Assert.DoesNotContain(TituloDaNota, await bruno.GetStringAsync("/Notas"));

        using var acessoBruno = await bruno.GetAsync(enderecoDaNota);
        Assert.AreEqual(HttpStatusCode.NotFound, acessoBruno.StatusCode);
        Assert.DoesNotContain(DescricaoDaNota, await LerPaginaAsync(acessoBruno));

        using var acessoVisitante = await visitante.GetAsync(enderecoDaNota);
        Assert.AreEqual(HttpStatusCode.Found, acessoVisitante.StatusCode);
        StringAssert.Contains(acessoVisitante.Headers.Location?.OriginalString, "/entrar");
    }

    [TestMethod]
    public async Task Conta_EmailUnico_EntraComSenhaCorreta_ESai()
    {
        using var site = new SiteTeste();
        using var ana = site.CriarNavegador();
        using var visitante = site.CriarNavegador();
        await RegistrarAsync(ana, "Ana", EmailAna);

        using var duplicado = await EnviarAsync(visitante, "/cadastro", new()
        {
            ["Input.Nome"] = "Outra conta",
            ["Input.Email"] = EmailAna.ToUpperInvariant(),
            ["Input.Senha"] = SenhaFicticia
        });
        Assert.AreEqual(HttpStatusCode.OK, duplicado.StatusCode);
        StringAssert.Contains(await LerPaginaAsync(duplicado), "Este e-mail já tem uma conta.");

        using var recusa = await EnviarAsync(visitante, "/entrar", new()
        {
            ["Input.Email"] = EmailAna,
            ["Input.Senha"] = "senha errada"
        });
        Assert.AreEqual(HttpStatusCode.OK, recusa.StatusCode);
        StringAssert.Contains(await LerPaginaAsync(recusa), "E-mail ou senha incorretos.");

        using var entrada = await EnviarAsync(visitante, "/entrar", new()
        {
            ["Input.Email"] = EmailAna,
            ["Input.Senha"] = SenhaFicticia
        });
        Assert.AreEqual(HttpStatusCode.Found, entrada.StatusCode);
        StringAssert.Contains(await visitante.GetStringAsync("/Notas"), "Minhas notas");

        using var saida = await EnviarAsync(visitante, "/sair", [], "/Notas");
        Assert.AreEqual(HttpStatusCode.Found, saida.StatusCode);

        using var painel = await visitante.GetAsync("/Notas");
        Assert.AreEqual(HttpStatusCode.Found, painel.StatusCode);
        StringAssert.Contains(painel.Headers.Location?.OriginalString, "/entrar");
    }

    private static async Task RegistrarAsync(HttpClient navegador, string nome, string email)
    {
        using var resposta = await EnviarAsync(navegador, "/cadastro", new()
        {
            ["Input.Nome"] = nome,
            ["Input.Email"] = email,
            ["Input.Senha"] = SenhaFicticia
        });
        Assert.AreEqual(HttpStatusCode.Found, resposta.StatusCode, await LerPaginaAsync(resposta));
    }

    private static async Task<HttpResponseMessage> EnviarAsync(
        HttpClient navegador, string destino, Dictionary<string, string> campos, string? paginaDoFormulario = null)
    {
        var pagina = await navegador.GetStringAsync(paginaDoFormulario ?? destino);
        var token = Regex.Match(pagina, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.IsTrue(token.Success, "O formulário precisa fornecer um token contra envio de outra página.");

        campos["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value);
        using var formulario = new FormUrlEncodedContent(campos);
        return await navegador.PostAsync(destino, formulario);
    }

    private static async Task<string> LerPaginaAsync(HttpResponseMessage resposta)
    {
        return WebUtility.HtmlDecode(await resposta.Content.ReadAsStringAsync());
    }

    private sealed class SiteTeste : WebApplicationFactory<Program>
    {
        private readonly DirectoryInfo pastaBanco = Directory.CreateTempSubdirectory("notas-testes-");
        private string CaminhoBanco => Path.Combine(pastaBanco.FullName, "teste.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuracao) =>
                configuracao.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Notas"] = $"Data Source={CaminhoBanco};Pooling=False",
                    ["Logging:LogLevel:Default"] = "Warning"
                }));
        }

        public HttpClient CriarNavegador()
        {
            var navegador = CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            Assert.IsTrue(File.Exists(CaminhoBanco), "O teste precisa criar o próprio banco SQLite.");
            return navegador;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing && Directory.Exists(pastaBanco.FullName))
            {
                pastaBanco.Delete(recursive: true);
            }
        }
    }
}
