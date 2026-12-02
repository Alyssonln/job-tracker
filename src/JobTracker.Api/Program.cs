using JobTracker.Api;
using JobTracker.Application;
using JobTracker.Infrastructure;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddPoliticaDeLogs();

builder.Services.AddControllers(options =>
{
    // Seguro por padrão: todo endpoint exige sessão, exceto os marcados com [AllowAnonymous].
    options.Filters.Add(new AuthorizeFilter());

    // Sessão por cookie exige proteção CSRF: POST/PUT/PATCH/DELETE precisam do token antiforgery.
    options.Filters.Add<AntiforgeryFilter>();
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddConfiguracaoDoApp(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
builder.Services.AddSessaoPorCookie();
builder.Services.AddLimiteDeRequisicoes(builder.Configuration);
builder.Services.AddTelemetria(builder.Configuration);

// No Azure App Service a Api só é alcançada pelo proxy da plataforma, que informa o IP e o
// esquema de origem; sem isso, o limite por IP valeria para todos de uma vez.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = 1;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

// Rotas desconhecidas da API respondem 404 (Problem Details), nunca o SPA.
app.MapFallback("/api/{**caminho}", () => Results.Problem(statusCode: StatusCodes.Status404NotFound));

// Demais rotas são do cliente (React Router) e caem no index.html do SPA.
app.MapFallbackToFile("index.html");

app.Run();
