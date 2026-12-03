using Azure.Monitor.OpenTelemetry.AspNetCore;
using OpenTelemetry.Instrumentation.AspNetCore;

namespace JobTracker.Api;

/// <summary>
/// Logs e telemetria sem dados pessoais: nunca corpo de requisição ou resposta, nomes, e-mails,
/// senhas, tokens ou conteúdo da pessoa. Permitido: rota, código HTTP, duração, exceções e o ID
/// interno (GUID) do usuário.
/// </summary>
internal static class Observabilidade
{
    /// <summary>Connection string do Application Insights, definida pelo App Service.</summary>
    public const string ChaveDaConnectionString = "APPLICATIONINSIGHTS_CONNECTION_STRING";

    /// <summary>Fração das requisições enviadas ao Application Insights (cota gratuita de ingestão).</summary>
    private const float Amostragem = 0.5f;

    /// <summary>
    /// Categorias que, em níveis detalhados, escrevem valores da requisição (por exemplo, os
    /// argumentos da action, que trazem o corpo inteiro). Ficam limitadas a Information mesmo que a
    /// configuração peça mais detalhe.
    /// </summary>
    private static readonly string[] CategoriasQueRegistramValores =
    [
        "Microsoft.AspNetCore.Mvc.Infrastructure.ControllerActionInvoker",
        "Microsoft.AspNetCore.Mvc.ModelBinding",
    ];

    public static ILoggingBuilder AddPoliticaDeLogs(this ILoggingBuilder logging)
    {
        foreach (var categoria in CategoriasQueRegistramValores)
        {
            logging.AddFilter(categoria, LogLevel.Information);
        }

        return logging;
    }

    /// <summary>
    /// Envia requisições, dependências, exceções e logs ao Application Insights (Azure Monitor com
    /// OpenTelemetry) quando há connection string; sem ela (desenvolvimento e testes), nada é enviado.
    /// </summary>
    public static IServiceCollection AddTelemetria(this IServiceCollection services, IConfiguration configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration[ChaveDaConnectionString]))
        {
            return services;
        }

        services.AddOpenTelemetry().UseAzureMonitor(options => options.SamplingRatio = Amostragem);

        // A query string pode trazer tokens (links de confirmação e de redefinição de senha abertos
        // no navegador): a URL registrada fica só com o caminho.
        services.Configure<AspNetCoreTraceInstrumentationOptions>(options =>
            options.EnrichWithHttpRequest = (atividade, _) => atividade.SetTag("url.query", null));

        return services;
    }
}
