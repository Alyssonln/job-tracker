using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace JobTracker.Application.Abstractions;

/// <summary>
/// Registra nome do caso de uso, duração e falhas. Nunca registra o conteúdo
/// do comando, da consulta ou do resultado (dados do usuário ficam fora dos logs).
/// </summary>
internal static partial class HandlerLog
{
    [LoggerMessage(Level = LogLevel.Debug, Message = "Caso de uso {CasoDeUso} concluído em {DuracaoMs} ms")]
    public static partial void Concluido(ILogger logger, string casoDeUso, long duracaoMs);

    [LoggerMessage(Level = LogLevel.Error, Message = "Caso de uso {CasoDeUso} falhou após {DuracaoMs} ms")]
    public static partial void Falhou(ILogger logger, Exception exception, string casoDeUso, long duracaoMs);

    public static async Task<TResult> MedirAsync<TResult>(ILogger logger, string casoDeUso, Func<Task<TResult>> executar)
    {
        var inicio = Stopwatch.GetTimestamp();
        try
        {
            var resultado = await executar();
            var duracaoMs = DuracaoMs(inicio);
            Concluido(logger, casoDeUso, duracaoMs);
            return resultado;
        }
        catch (Exception ex)
        {
            var duracaoMs = DuracaoMs(inicio);
            Falhou(logger, ex, casoDeUso, duracaoMs);
            throw;
        }
    }

    private static long DuracaoMs(long inicio) => (long)Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
}

internal sealed class LoggingCommandHandlerDecorator<TCommand, TResult>(
    ICommandHandler<TCommand, TResult> inner,
    ILogger<ICommandHandler<TCommand, TResult>> logger) : ICommandHandler<TCommand, TResult>
{
    public Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken) =>
        HandlerLog.MedirAsync(logger, typeof(TCommand).Name, () => inner.HandleAsync(command, cancellationToken));
}

internal sealed class LoggingQueryHandlerDecorator<TQuery, TResult>(
    IQueryHandler<TQuery, TResult> inner,
    ILogger<IQueryHandler<TQuery, TResult>> logger) : IQueryHandler<TQuery, TResult>
{
    public Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken) =>
        HandlerLog.MedirAsync(logger, typeof(TQuery).Name, () => inner.HandleAsync(query, cancellationToken));
}
