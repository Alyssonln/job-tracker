using System.Globalization;
using JobTracker.Application.Abstractions;
using JobTracker.Application.Conta;
using JobTracker.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace JobTracker.Api.Controllers;

[ApiController]
[Route("api/conta")]
public sealed class ContaController : ControllerBase
{
    private static readonly string MensagemDeBloqueio = string.Create(
        CultureInfo.InvariantCulture,
        $"Login bloqueado por {DependencyInjection.DuracaoDoBloqueio.TotalMinutes} minutos após {DependencyInjection.TentativasAntesDoBloqueio} tentativas sem sucesso.");

    [HttpPost("cadastrar")]
    [AllowAnonymous]
    [EnableRateLimiting(LimiteDeRequisicoes.Conta)]
    public async Task<IActionResult> Cadastrar(
        CadastrarContaRequest request,
        [FromServices] ICommandHandler<CadastrarConta, ResultadoDoCadastro> handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.HandleAsync(new CadastrarConta(request.Nome, request.Email, request.Senha), cancellationToken);
        return resultado switch
        {
            ResultadoDoCadastro.Cadastrada => Created("/api/conta", null),
            ResultadoDoCadastro.EmailJaCadastrado => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Já existe uma conta com este e-mail.",
                detail: "Entre com este e-mail ou use \"Esqueci minha senha\"."),
            _ => throw new InvalidOperationException($"Resultado de cadastro desconhecido: {resultado}"),
        };
    }

    [HttpPost("entrar")]
    [AllowAnonymous]
    [EnableRateLimiting(LimiteDeRequisicoes.Conta)]
    public async Task<IActionResult> Entrar(
        EntrarRequest request,
        [FromServices] ICommandHandler<EntrarNaConta, ResultadoDoLogin> handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.HandleAsync(new EntrarNaConta(request.Email, request.Senha), cancellationToken);
        return resultado switch
        {
            ResultadoDoLogin.Entrou => NoContent(),
            // Mesma resposta exista ou não a conta, para não revelar quais e-mails estão cadastrados.
            ResultadoDoLogin.CredenciaisInvalidas => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "E-mail ou senha incorretos."),
            ResultadoDoLogin.Bloqueada => Problem(
                statusCode: StatusCodes.Status423Locked,
                title: MensagemDeBloqueio,
                detail: "Aguarde e tente novamente, ou use \"Esqueci minha senha\"."),
            _ => throw new InvalidOperationException($"Resultado de login desconhecido: {resultado}"),
        };
    }

    [HttpPost("sair")]
    public async Task<IActionResult> Sair(
        [FromServices] ICommandHandler<SairDaConta, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new SairDaConta(), cancellationToken);
        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<ContaAtual>> ObterContaAtual(
        [FromServices] IQueryHandler<ObterContaAtual, ContaAtual?> handler,
        CancellationToken cancellationToken)
    {
        var conta = await handler.HandleAsync(new ObterContaAtual(), cancellationToken);
        return conta is null ? Unauthorized() : conta;
    }

    public sealed record CadastrarContaRequest(string Nome, string Email, string Senha);

    public sealed record EntrarRequest(string Email, string Senha);
}
