using JobTracker.Application.Abstractions;

namespace JobTracker.Application.Conta;

/// <summary>Redefine a senha com o usuário e o token do link enviado por e-mail.</summary>
public sealed record RedefinirSenha(string Usuario, string Token, string NovaSenha);

public enum ResultadoDaRedefinicao
{
    /// <summary>Senha trocada, outras sessões encerradas e sessão aberta neste navegador.</summary>
    Redefinida,

    /// <summary>Link expirado, já usado, adulterado ou de uma conta que não existe mais.</summary>
    LinkInvalido,
}

internal sealed class RedefinirSenhaValidator : IValidator<RedefinirSenha>
{
    public IEnumerable<ValidationError> Validate(RedefinirSenha command)
    {
        if (RegrasDaConta.SenhaCurta(command.NovaSenha))
        {
            yield return new("novaSenha", RegrasDaConta.MensagemDeSenhaCurta);
        }
    }
}

internal sealed class RedefinirSenhaHandler(IContaService contas) : ICommandHandler<RedefinirSenha, ResultadoDaRedefinicao>
{
    public async Task<ResultadoDaRedefinicao> HandleAsync(RedefinirSenha command, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(command.Usuario, out var usuarioId) || string.IsNullOrWhiteSpace(command.Token))
        {
            return ResultadoDaRedefinicao.LinkInvalido;
        }

        return await contas.RedefinirSenhaEEntrarAsync(usuarioId, command.Token, command.NovaSenha, cancellationToken)
            ? ResultadoDaRedefinicao.Redefinida
            : ResultadoDaRedefinicao.LinkInvalido;
    }
}
