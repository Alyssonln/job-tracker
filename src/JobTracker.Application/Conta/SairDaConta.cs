using JobTracker.Application.Abstractions;

namespace JobTracker.Application.Conta;

public sealed record SairDaConta;

internal sealed class SairDaContaHandler(IContaService contas) : ICommandHandler<SairDaConta, Unit>
{
    public async Task<Unit> HandleAsync(SairDaConta command, CancellationToken cancellationToken)
    {
        await contas.SairAsync(cancellationToken);
        return Unit.Value;
    }
}
