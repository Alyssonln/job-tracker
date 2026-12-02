using JobTracker.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace JobTracker.Application.Conta;

/// <summary>
/// Pede o link de redefinição de senha. A resposta é sempre a mesma, exista ou não uma conta
/// confirmada com o e-mail, para não revelar quais e-mails estão cadastrados.
/// </summary>
public sealed record SolicitarRecuperacaoDeSenha(string Email);

internal sealed class SolicitarRecuperacaoDeSenhaValidator : IValidator<SolicitarRecuperacaoDeSenha>
{
    public IEnumerable<ValidationError> Validate(SolicitarRecuperacaoDeSenha command)
    {
        if (!RegrasDaConta.EmailValido(command.Email))
        {
            yield return new("email", "Informe um e-mail válido.");
        }
    }
}

internal sealed partial class SolicitarRecuperacaoDeSenhaHandler(
    IContaService contas,
    EnvioDaRecuperacaoDeSenha recuperacao,
    ILogger<SolicitarRecuperacaoDeSenhaHandler> logger)
    : ICommandHandler<SolicitarRecuperacaoDeSenha, Unit>
{
    public async Task<Unit> HandleAsync(SolicitarRecuperacaoDeSenha command, CancellationToken cancellationToken)
    {
        // Só e-mails confirmados recebem o link: o endereço precisa ter sido provado pela pessoa.
        var pendente = await contas.GerarRecuperacaoDeSenhaAsync(command.Email.Trim(), cancellationToken);
        if (pendente is not null)
        {
            // A resposta não espera o envio: esperar deixaria a resposta mais lenta só para contas
            // confirmadas, revelando quais e-mails têm conta. Falhas viram log, nunca resposta.
            _ = EnviarSemEsperarAsync(pendente);
        }

        return Unit.Value;
    }

    private async Task EnviarSemEsperarAsync(LinkPorEmailPendente pendente)
    {
        try
        {
            // Independe do cancelamento da requisição, que já terá terminado.
            await recuperacao.EnviarAsync(pendente, CancellationToken.None);
        }
        catch (Exception erro)
        {
            LogFalhaAoEnviarRecuperacao(logger, erro, pendente.UsuarioId);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Falha ao enviar o e-mail de recuperação de senha da conta {UsuarioId}")]
    private static partial void LogFalhaAoEnviarRecuperacao(ILogger logger, Exception erro, Guid usuarioId);
}
