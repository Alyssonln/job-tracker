using System.Net.Mail;
using JobTracker.Application.Abstractions;

namespace JobTracker.Application.Conta;

public sealed record CadastrarConta(string Nome, string Email, string Senha);

internal sealed class CadastrarContaValidator : IValidator<CadastrarConta>
{
    public const int TamanhoMinimoDaSenha = 8;
    public const int TamanhoMaximoDoNome = 100;

    public IEnumerable<ValidationError> Validate(CadastrarConta command)
    {
        if (string.IsNullOrWhiteSpace(command.Nome))
        {
            yield return new("nome", "Informe seu nome.");
        }
        else if (command.Nome.Trim().Length > TamanhoMaximoDoNome)
        {
            yield return new("nome", $"O nome pode ter no máximo {TamanhoMaximoDoNome} caracteres.");
        }

        if (!EmailValido(command.Email))
        {
            yield return new("email", "Informe um e-mail válido.");
        }

        if ((command.Senha ?? string.Empty).Length < TamanhoMinimoDaSenha)
        {
            yield return new("senha", $"A senha deve ter pelo menos {TamanhoMinimoDaSenha} caracteres.");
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

internal sealed class CadastrarContaHandler(IContaService contas) : ICommandHandler<CadastrarConta, ResultadoDoCadastro>
{
    public Task<ResultadoDoCadastro> HandleAsync(CadastrarConta command, CancellationToken cancellationToken) =>
        contas.CadastrarEEntrarAsync(command.Nome.Trim(), command.Email.Trim(), command.Senha, cancellationToken);
}
