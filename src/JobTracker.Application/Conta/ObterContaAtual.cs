using JobTracker.Application.Abstractions;

namespace JobTracker.Application.Conta;

public sealed record ObterContaAtual;

internal sealed class ObterContaAtualHandler(IContaService contas) : IQueryHandler<ObterContaAtual, ContaAtual?>
{
    public Task<ContaAtual?> HandleAsync(ObterContaAtual query, CancellationToken cancellationToken) =>
        contas.ObterContaAtualAsync(cancellationToken);
}
