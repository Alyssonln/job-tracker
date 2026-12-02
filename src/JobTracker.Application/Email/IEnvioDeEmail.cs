namespace JobTracker.Application.Email;

/// <summary>Porta para o envio de e-mails transacionais de conta.</summary>
public interface IEnvioDeEmail
{
    Task EnviarAsync(MensagemDeEmail mensagem, CancellationToken cancellationToken);
}

/// <param name="Para">Endereço de destino.</param>
/// <param name="Assunto">Assunto do e-mail.</param>
/// <param name="Html">Corpo em HTML.</param>
/// <param name="Texto">Corpo em texto puro, para clientes que não exibem HTML.</param>
public sealed record MensagemDeEmail(string Para, string Assunto, string Html, string Texto);
