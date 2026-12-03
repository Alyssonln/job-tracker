using System.Globalization;
using JobTracker.Application.Abstractions;
using JobTracker.Application.Conta;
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
        $"Login bloqueado por {RegrasDaConta.DuracaoDoBloqueio.TotalMinutes} minutos após {RegrasDaConta.TentativasAntesDoBloqueio} tentativas sem sucesso.");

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

    /// <summary>Aberto sem sessão: o link do e-mail pode ser aberto em qualquer navegador.</summary>
    [HttpPost("confirmar-email")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmarEmail(
        ConfirmarEmailRequest request,
        [FromServices] ICommandHandler<ConfirmarEmail, ResultadoDaConfirmacao> handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.HandleAsync(new ConfirmarEmail(request.Usuario, request.Token), cancellationToken);
        return resultado switch
        {
            ResultadoDaConfirmacao.Confirmado => NoContent(),
            ResultadoDaConfirmacao.LinkInvalido => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Este link de confirmação expirou ou não é mais válido.",
                detail: "Peça um novo link em \"Reenviar confirmação\"."),
            _ => throw new InvalidOperationException($"Resultado de confirmação desconhecido: {resultado}"),
        };
    }

    [HttpPost("reenviar-confirmacao")]
    public async Task<IActionResult> ReenviarConfirmacao(
        [FromServices] ICommandHandler<ReenviarConfirmacaoDeEmail, ResultadoDoReenvio> handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.HandleAsync(new ReenviarConfirmacaoDeEmail(), cancellationToken);
        return resultado switch
        {
            ResultadoDoReenvio.Enviado => NoContent(),
            ResultadoDoReenvio.JaConfirmado => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Seu e-mail já está confirmado."),
            _ => throw new InvalidOperationException($"Resultado de reenvio desconhecido: {resultado}"),
        };
    }

    /// <summary>Sempre 204, exista ou não uma conta confirmada com o e-mail.</summary>
    [HttpPost("recuperar-senha")]
    [AllowAnonymous]
    [EnableRateLimiting(LimiteDeRequisicoes.Conta)]
    public async Task<IActionResult> RecuperarSenha(
        RecuperarSenhaRequest request,
        [FromServices] ICommandHandler<SolicitarRecuperacaoDeSenha, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new SolicitarRecuperacaoDeSenha(request.Email), cancellationToken);
        return NoContent();
    }

    /// <summary>Aberto sem sessão: o link do e-mail pode ser aberto em qualquer navegador; ao redefinir, entra.</summary>
    [HttpPost("redefinir-senha")]
    [AllowAnonymous]
    [EnableRateLimiting(LimiteDeRequisicoes.Conta)]
    public async Task<IActionResult> RedefinirSenha(
        RedefinirSenhaRequest request,
        [FromServices] ICommandHandler<RedefinirSenha, ResultadoDaRedefinicao> handler,
        CancellationToken cancellationToken)
    {
        var resultado = await handler.HandleAsync(new RedefinirSenha(request.Usuario, request.Token, request.NovaSenha), cancellationToken);
        return resultado switch
        {
            ResultadoDaRedefinicao.Redefinida => NoContent(),
            ResultadoDaRedefinicao.LinkInvalido => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Este link de redefinição expirou ou já foi usado.",
                detail: "Peça um novo link em \"Esqueci minha senha\"."),
            _ => throw new InvalidOperationException($"Resultado de redefinição desconhecido: {resultado}"),
        };
    }

    [HttpGet]
    public async Task<ActionResult<ContaAtualResponse>> ObterContaAtual(
        [FromServices] IQueryHandler<ObterContaAtual, ContaAtual?> handler,
        CancellationToken cancellationToken)
    {
        var conta = await handler.HandleAsync(new ObterContaAtual(), cancellationToken);
        return conta is null ? Unauthorized() : new ContaAtualResponse(conta.Nome, conta.Email, conta.EmailConfirmado);
    }

    public sealed record CadastrarContaRequest(string Nome, string Email, string Senha);

    public sealed record EntrarRequest(string Email, string Senha);

    public sealed record ConfirmarEmailRequest(string Usuario, string Token);

    public sealed record RecuperarSenhaRequest(string Email);

    public sealed record RedefinirSenhaRequest(string Usuario, string Token, string NovaSenha);

    public sealed record ContaAtualResponse(string Nome, string Email, bool EmailConfirmado);
}
