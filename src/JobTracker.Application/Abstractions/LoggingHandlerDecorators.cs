using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace JobTracker.Application.Abstractions;

/// <summary>
/// Registra nome do caso de uso, duração e falhas. Nunca registra o conteúdo
/// do comando, da consulta ou do resultado (dados do usuário ficam fora dos logs).
/// </summary>
internal static partial class HandlerLog
{
    [LoggerMessage(Level = LogLevel.Debug, Message = "Caso de uso {UseCase} concluído em {ElapsedMs} ms")]
    public static partial void Completed(ILogger logger, string useCase, long elapsedMs);

    [LoggerMessage(Level = LogLevel.Error, Message = "Caso de uso {UseCase} falhou após {ElapsedMs} ms")]
    public static partial void Failed(ILogger logger, Exception exception, string useCase, long elapsedMs);

    public static async Task<TResult> MeasureAsync<TResult>(ILogger logger, string useCase, Func<Task<TResult>> execute)
    {
        var start = Stopwatch.GetTimestamp();
        try
        {
            var result = await execute();
            var elapsedMs = ElapsedMs(start);
            Completed(logger, useCase, elapsedMs);
            return result;
        }
        catch (Exception ex)
        {
            var elapsedMs = ElapsedMs(start);
            Failed(logger, ex, useCase, elapsedMs);
            throw;
        }
    }

    private static long ElapsedMs(long start) => (long)Stopwatch.GetElapsedTime(start).TotalMilliseconds;
}

internal sealed class LoggingCommandHandlerDecorator<TCommand, TResult>(
    ICommandHandler<TCommand, TResult> inner,
    ILogger<ICommandHandler<TCommand, TResult>> logger) : ICommandHandler<TCommand, TResult>
{
    public Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken) =>
        HandlerLog.MeasureAsync(logger, typeof(TCommand).Name, () => inner.HandleAsync(command, cancellationToken));
}

internal sealed class LoggingQueryHandlerDecorator<TQuery, TResult>(
    IQueryHandler<TQuery, TResult> inner,
    ILogger<IQueryHandler<TQuery, TResult>> logger) : IQueryHandler<TQuery, TResult>
{
    public Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken) =>
        HandlerLog.MeasureAsync(logger, typeof(TQuery).Name, () => inner.HandleAsync(query, cancellationToken));
}
