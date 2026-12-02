using Azure;
using Azure.Communication.Email;
using JobTracker.Application.Email;

namespace JobTracker.Infrastructure.Email;

/// <summary>
/// Envia pelo Azure Communication Services Email, autenticado pela Managed Identity do App Service
/// (sem chave guardada), a partir do domínio gerenciado pelo Azure.
/// </summary>
internal sealed class EmailPeloAzure(EmailClient cliente, string remetente) : IEnvioDeEmail
{
    public async Task EnviarAsync(MensagemDeEmail mensagem, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mensagem);
        var email = new EmailMessage(
            remetente,
            mensagem.Para,
            new EmailContent(mensagem.Assunto) { Html = mensagem.Html, PlainText = mensagem.Texto });

        // Só aguarda o serviço aceitar a mensagem; a entrega segue em segundo plano.
        await cliente.SendAsync(WaitUntil.Started, email, cancellationToken);
    }
}
