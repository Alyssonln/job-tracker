using JobTracker.Application.Abstractions;

namespace JobTracker.Application.Conta;

public sealed record EntrarNaConta(string Email, string Senha);

internal sealed class EntrarNaContaHandler(IContaService contas) : ICommandHandler<EntrarNaConta, ResultadoDoLogin>
{
    public Task<ResultadoDoLogin> HandleAsync(EntrarNaConta command, CancellationToken cancellationToken) =>
        contas.EntrarAsync((command.Email ?? string.Empty).Trim(), command.Senha ?? string.Empty, cancellationToken);
}
