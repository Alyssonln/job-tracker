using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace JobTracker.Api;

internal static class SessaoServiceCollectionExtensions
{
    public const string CabecalhoAntiforgery = "X-XSRF-TOKEN";

    /// <summary>
    /// Sessão por cookie HttpOnly e Secure na mesma origem, com expiração deslizante de 14 dias,
    /// e proteção antiforgery (cookie + cabeçalho enviado pelo SPA).
    /// </summary>
    public static IServiceCollection AddSessaoPorCookie(this IServiceCollection services)
    {
        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = "__Host-JobTracker.Sessao";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.ExpireTimeSpan = TimeSpan.FromDays(14);
            options.SlidingExpiration = true;

            // A API nunca redireciona para uma página de login: responde 401/403 e o SPA decide.
            // Só troca os redirecionamentos: os demais eventos do Identity continuam, entre eles a
            // validação do carimbo de segurança (OnValidatePrincipal), que encerra sessões antigas.
            options.Events.OnRedirectToLogin = context => EscreverProblemaAsync(context.HttpContext, StatusCodes.Status401Unauthorized);
            options.Events.OnRedirectToAccessDenied = context => EscreverProblemaAsync(context.HttpContext, StatusCodes.Status403Forbidden);
        });

        // Sessões de outros navegadores deixam de valer em até 1 minuto depois de uma troca de senha
        // (o carimbo de segurança da conta muda e é conferido a cada intervalo).
        services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.FromMinutes(1));

        services.AddAntiforgery(options =>
        {
            options.HeaderName = CabecalhoAntiforgery;
            options.Cookie.Name = "__Host-JobTracker.Antiforgery";
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        });

        return services;
    }

    private static async Task EscreverProblemaAsync(HttpContext context, int statusCode)
    {
        context.Response.StatusCode = statusCode;
        var problemDetails = context.RequestServices.GetRequiredService<IProblemDetailsService>();
        await problemDetails.WriteAsync(new ProblemDetailsContext { HttpContext = context });
    }
}
