using System.Globalization;
using JobTracker.Application.Email;

namespace JobTracker.Application.Conta;

/// <summary>Gera um link de confirmação para a conta e o envia ao e-mail dela.</summary>
internal sealed class EnvioDaConfirmacaoDeEmail(IContaService contas, IEnvioDeEmail email, ConfiguracaoDoApp app)
{
    public const string Rota = "confirmar-email";

    public async Task EnviarAsync(Guid usuarioId, CancellationToken cancellationToken)
    {
        var pendente = await contas.GerarConfirmacaoDeEmailAsync(usuarioId, cancellationToken);
        var link = app.Link(
            Rota,
            ("usuario", pendente.UsuarioId.ToString()),
            ("token", pendente.Token));

        await email.EnviarAsync(ModeloDeEmail(pendente, link), cancellationToken);
    }

    private MensagemDeEmail ModeloDeEmail(ConfirmacaoDeEmailPendente pendente, Uri link)
    {
        var horas = RegrasDaConta.ValidadeDosLinksPorEmail.TotalHours.ToString(CultureInfo.InvariantCulture);
        var validade = horas == "1" ? "1 hora" : $"{horas} horas";

        var paragrafos = new[]
        {
            $"Olá, {pendente.Nome}!",
            $"Confirme que este e-mail é seu para usar todos os recursos do {app.NomeDoProduto}, como a recuperação de senha.",
            $"O link vale por {validade}. Se você não criou uma conta no {app.NomeDoProduto}, ignore este e-mail.",
        };

        return ModelosDeEmail.Montar(
            para: pendente.Email,
            assunto: $"Confirme seu e-mail no {app.NomeDoProduto}",
            paragrafos: paragrafos,
            textoDoBotao: "Confirmar e-mail",
            link: link);
    }
}
