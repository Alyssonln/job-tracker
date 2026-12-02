namespace JobTracker.Application.Abstractions;

/// <summary>
/// Executa um caso de uso de leitura, sem alterar estado. Um handler por consulta (ADR 0002).
/// </summary>
public interface IQueryHandler<in TQuery, TResult>
{
    Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken);
}
