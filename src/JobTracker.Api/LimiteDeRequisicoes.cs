using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace JobTracker.Api;

/// <summary>Limita, por IP, as chamadas aos endpoints sensíveis ou que gastam recursos.</summary>
internal static class LimiteDeRequisicoes
{
    /// <summary>Política dos endpoints de acesso à conta (cadastro e login somados).</summary>
    public const string Conta = "conta";

    /// <summary>Política do endpoint que acorda o banco (cada chamada consome a cota do banco).</summary>
    public const string AcordarBanco = "acordar-banco";

    /// <summary>Limite de uma política, lido de LimiteDeRequisicoes:{Politica}.</summary>
    public sealed class Limite
    {
        /// <summary>Chamadas permitidas por IP em cada janela.</summary>
        public int Tentativas { get; set; } = 10;

        public int JanelaEmSegundos { get; set; } = 60;
    }

    public static IServiceCollection AddLimiteDeRequisicoes(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPorIp(Conta, LerLimite(configuration, "Conta"));
            options.AddPorIp(AcordarBanco, LerLimite(configuration, "AcordarBanco"));

            options.OnRejected = async (context, cancellationToken) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                }

                var problemDetails = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
                await problemDetails.WriteAsync(new ProblemDetailsContext
                {
                    HttpContext = context.HttpContext,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = "Muitas tentativas em pouco tempo.",
                        Detail = "Aguarde um minuto e tente novamente.",
                    },
                });
            };
        });

        return services;
    }

    private static Limite LerLimite(IConfiguration configuration, string politica) =>
        configuration.GetSection($"LimiteDeRequisicoes:{politica}").Get<Limite>() ?? new Limite();

    private static void AddPorIp(this RateLimiterOptions options, string politica, Limite limite) =>
        options.AddPolicy(politica, context => RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limite.Tentativas,
                Window = TimeSpan.FromSeconds(limite.JanelaEmSegundos),
                QueueLimit = 0,
            }));
}
