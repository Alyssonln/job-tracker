using JobTracker.Application.Abstractions;

namespace JobTracker.Application.Sistema;

/// <summary>
/// Consulta se o servidor está no ar. Não toca no banco: serve para a landing page
/// saber se o servidor acordou sem gastar a cota do banco.
/// </summary>
public sealed record ObterStatusDoSistema;

public sealed record StatusDoSistema(string Situacao)
{
    public static StatusDoSistema NoAr { get; } = new("no-ar");
}

internal sealed class ObterStatusDoSistemaHandler : IQueryHandler<ObterStatusDoSistema, StatusDoSistema>
{
    public Task<StatusDoSistema> HandleAsync(ObterStatusDoSistema query, CancellationToken cancellationToken) =>
        Task.FromResult(StatusDoSistema.NoAr);
}
