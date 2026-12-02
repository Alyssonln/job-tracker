using JobTracker.Application.Abstractions;

namespace JobTracker.Application.Conta;

/// <summary>Confirma o e-mail com o usuário e o token do link enviado por e-mail.</summary>
public sealed record ConfirmarEmail(string Usuario, string Token);

public enum ResultadoDaConfirmacao
{
    Confirmado,

    /// <summary>Link expirado, adulterado ou de uma conta que não existe mais.</summary>
    LinkInvalido,
}

internal sealed class ConfirmarEmailHandler(IContaService contas) : ICommandHandler<ConfirmarEmail, ResultadoDaConfirmacao>
{
    public async Task<ResultadoDaConfirmacao> HandleAsync(ConfirmarEmail command, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(command.Usuario, out var usuarioId) || string.IsNullOrWhiteSpace(command.Token))
        {
            return ResultadoDaConfirmacao.LinkInvalido;
        }

        return await contas.ConfirmarEmailAsync(usuarioId, command.Token, cancellationToken)
            ? ResultadoDaConfirmacao.Confirmado
            : ResultadoDaConfirmacao.LinkInvalido;
    }
}
