using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace JobTracker.Api.Tests.Infraestrutura;

/// <summary>
/// Sobe a Api em memória, sem banco de dados, com um wwwroot próprio contendo
/// um index.html falso (os testes não dependem do SPA compilado).
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string MarcadorDoIndex = "<!-- index do SPA de teste -->";

    private readonly string _wwwroot = CriarWwwroot();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testes");
        builder.UseSetting("App:Url", "https://localhost");

        // Nenhum e-mail real nos testes: as mensagens ficam em memória para serem lidas.
        builder.UseSetting("Email:Provedor", "EmMemoria");
        builder.UseWebRoot(_wwwroot);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && Directory.Exists(_wwwroot))
        {
            Directory.Delete(_wwwroot, recursive: true);
        }
    }

    private static string CriarWwwroot()
    {
        var caminho = Path.Combine(Path.GetTempPath(), "jobtracker-testes", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(caminho);
        File.WriteAllText(Path.Combine(caminho, "index.html"), $"<!doctype html><html><body>{MarcadorDoIndex}</body></html>");
        return caminho;
    }
}
