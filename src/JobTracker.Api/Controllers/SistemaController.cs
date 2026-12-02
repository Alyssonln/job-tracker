using JobTracker.Application.Abstractions;
using JobTracker.Application.Sistema;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Api.Controllers;

[ApiController]
[Route("api/sistema")]
[AllowAnonymous]
public sealed class SistemaController : ControllerBase
{
    /// <summary>Responde se o servidor está no ar, sem acessar o banco.</summary>
    [HttpGet("status")]
    public Task<StatusDoSistema> Status(
        [FromServices] IQueryHandler<ObterStatusDoSistema, StatusDoSistema> handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(new ObterStatusDoSistema(), cancellationToken);
}
