using System.Collections.Concurrent;
using JobTracker.Application.Email;
using Microsoft.Extensions.Logging;

namespace JobTracker.Infrastructure.Email;

/// <summary>
/// Adaptador falso para desenvolvimento e testes: guarda as mensagens em memória em vez de
/// enviá-las e, para quem desenvolve, escreve o texto (com o link) no log do console.
/// Nunca é usado em produção.
/// </summary>
public sealed partial class EmailEmMemoria(ILogger<EmailEmMemoria> logger) : IEnvioDeEmail
{
    private readonly ConcurrentQueue<MensagemDeEmail> _mensagens = new();

    public IReadOnlyList<MensagemDeEmail> MensagensPara(string endereco) =>
        [.. _mensagens.Where(m => string.Equals(m.Para, endereco, StringComparison.OrdinalIgnoreCase))];

    public Task EnviarAsync(MensagemDeEmail mensagem, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mensagem);
        _mensagens.Enqueue(mensagem);
        LogEnviado(logger, mensagem.Para, mensagem.Assunto, mensagem.Texto);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "E-mail de desenvolvimento (não enviado) para {Para}: {Assunto}\n{Texto}")]
    private static partial void LogEnviado(ILogger logger, string para, string assunto, string texto);
}
