using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Api.Controllers;

[ApiController]
[Route("api/antiforgery")]
[AllowAnonymous]
public sealed class AntiforgeryController(IAntiforgery antiforgery) : ControllerBase
{
    /// <summary>
    /// Emite o par de tokens antiforgery: o cookie (HttpOnly) vai na resposta e o token
    /// de requisição vai no corpo, para o SPA enviar no cabeçalho X-XSRF-TOKEN.
    /// O token é ligado à identidade: o SPA pede um novo após entrar ou sair.
    /// </summary>
    [HttpGet]
    public TokenAntiforgery Obter() => new(antiforgery.GetAndStoreTokens(HttpContext).RequestToken!);

    public sealed record TokenAntiforgery(string Token);
}
