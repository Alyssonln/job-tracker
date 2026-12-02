using System.Net.Mail;
using JobTracker.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace JobTracker.Application.Conta;

public sealed record CadastrarConta(string Nome, string Email, string Senha);

internal sealed class CadastrarContaValidator : IValidator<CadastrarConta>
{
    public IEnumerable<ValidationError> Validate(CadastrarConta command)
    {
        if (string.IsNullOrWhiteSpace(command.Nome))
        {
            yield return new("nome", "Informe seu nome.");
        }
        else if (command.Nome.Trim().Length > RegrasDaConta.TamanhoMaximoDoNome)
        {
            yield return new("nome", $"O nome pode ter no máximo {RegrasDaConta.TamanhoMaximoDoNome} caracteres.");
        }

        if (!EmailValido(command.Email))
        {
            yield return new("email", "Informe um e-mail válido.");
        }

        if ((command.Senha ?? string.Empty).Length < RegrasDaConta.TamanhoMinimoDaSenha)
        {
            yield return new("senha", $"A senha deve ter pelo menos {RegrasDaConta.TamanhoMinimoDaSenha} caracteres.");
        }
    }

    private static bool EmailValido(string? email)
    {
        var limpo = email?.Trim();
        return !string.IsNullOrEmpty(limpo)
            && MailAddress.TryCreate(limpo, out var endereco)
            && endereco.Address == limpo
            && endereco.Host.Contains('.', StringComparison.Ordinal);
    }
}

internal sealed partial class CadastrarContaHandler(
    IContaService contas,
    EnvioDaConfirmacaoDeEmail confirmacao,
    ILogger<CadastrarContaHandler> logger)
    : ICommandHandler<CadastrarConta, ResultadoDoCadastro>
{
    public async Task<ResultadoDoCadastro> HandleAsync(CadastrarConta command, CancellationToken cancellationToken)
    {
        var usuarioId = await contas.CadastrarEEntrarAsync(command.Nome.Trim(), command.Email.Trim(), command.Senha, cancellationToken);
        if (usuarioId is null)
        {
            return ResultadoDoCadastro.EmailJaCadastrado;
        }

        try
        {
            await confirmacao.EnviarAsync(usuarioId.Value, cancellationToken);
        }
        catch (Exception erro) when (erro is not OperationCanceledException)
        {
            // A conta já existe e a sessão já foi aberta: a confirmação é opcional e pode ser
            // reenviada pelo aviso no app, então uma falha no e-mail não desfaz o cadastro.
            LogFalhaAoEnviarConfirmacao(logger, erro, usuarioId.Value);
        }

        return ResultadoDoCadastro.Cadastrada;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Falha ao enviar o e-mail de confirmação da conta {UsuarioId}")]
    private static partial void LogFalhaAoEnviarConfirmacao(ILogger logger, Exception erro, Guid usuarioId);
}
