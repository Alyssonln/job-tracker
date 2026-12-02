using System.Text.Json;
using JobTracker.Application;

namespace JobTracker.Api;

public static class ConfiguracaoDoAppServiceCollectionExtensions
{
    /// <summary>Arquivo de configuração central, copiado para junto da Api no build.</summary>
    private const string ArquivoDoProduto = "produto.json";

    /// <summary>
    /// Registra o nome do produto (de produto.json) e o endereço público do app (App:Url),
    /// usado nos links enviados por e-mail. Falha na inicialização se algum faltar.
    /// </summary>
    public static IServiceCollection AddConfiguracaoDoApp(this IServiceCollection services, IConfiguration configuration)
    {
        var caminho = Path.Combine(AppContext.BaseDirectory, ArquivoDoProduto);
        using var arquivo = File.OpenRead(caminho);
        var produto = JsonSerializer.Deserialize<Produto>(arquivo, JsonSerializerOptions.Web);
        var nome = produto?.Nome;
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new InvalidOperationException($"O arquivo {caminho} não informa o nome do produto.");
        }

        var url = configuration["App:Url"];
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException("Configure App:Url com o endereço HTTPS público do app (base dos links enviados por e-mail).");
        }

        return services.AddSingleton(new ConfiguracaoDoApp(nome, uri));
    }

    private sealed record Produto(string? Nome);
}
