using Microsoft.AspNetCore.Authentication.Cookies;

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
            options.Events = new CookieAuthenticationEvents
            {
                OnRedirectToLogin = context => EscreverProblemaAsync(context.HttpContext, StatusCodes.Status401Unauthorized),
                OnRedirectToAccessDenied = context => EscreverProblemaAsync(context.HttpContext, StatusCodes.Status403Forbidden),
            };
        });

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
