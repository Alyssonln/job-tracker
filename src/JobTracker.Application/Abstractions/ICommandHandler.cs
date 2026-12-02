namespace JobTracker.Application.Abstractions;

/// <summary>
/// Executa um caso de uso que altera estado. Um handler por comando (ADR 0002).
/// </summary>
public interface ICommandHandler<in TCommand, TResult>
{
    Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
