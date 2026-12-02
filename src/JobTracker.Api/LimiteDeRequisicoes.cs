using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace JobTracker.Api;

/// <summary>Limita, por IP, as tentativas nos endpoints sensíveis (cadastro e login).</summary>
internal static class LimiteDeRequisicoes
{
    /// <summary>Política aplicada com [EnableRateLimiting] nos endpoints de acesso à conta.</summary>
    public const string Conta = "conta";

    public sealed class ContaOptions
    {
        public const string Secao = "LimiteDeRequisicoes:Conta";

        /// <summary>Tentativas permitidas por IP em cada janela (cadastro e login somados).</summary>
        public int Tentativas { get; set; } = 10;

        public int JanelaEmSegundos { get; set; } = 60;
    }

    public static IServiceCollection AddLimiteDeRequisicoes(this IServiceCollection services, IConfiguration configuration)
    {
        var conta = configuration.GetSection(ContaOptions.Secao).Get<ContaOptions>() ?? new ContaOptions();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(Conta, context => RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = conta.Tentativas,
                    Window = TimeSpan.FromSeconds(conta.JanelaEmSegundos),
                    QueueLimit = 0,
                }));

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
}
