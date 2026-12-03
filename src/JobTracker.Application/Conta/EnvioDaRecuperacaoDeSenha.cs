using JobTracker.Application.Email;

namespace JobTracker.Application.Conta;

/// <summary>Envia ao e-mail da conta o link para redefinir a senha.</summary>
internal sealed class EnvioDaRecuperacaoDeSenha(IEnvioDeEmail email, ConfiguracaoDoApp app)
{
    public const string Rota = "redefinir-senha";

    public Task EnviarAsync(LinkPorEmailPendente pendente, CancellationToken cancellationToken)
    {
        var link = app.Link(
            Rota,
            ("usuario", pendente.UsuarioId.ToString()),
            ("token", pendente.Token));

        var paragrafos = new[]
        {
            $"Olá, {pendente.Nome}!",
            $"Recebemos um pedido para redefinir a senha da sua conta no {app.NomeDoProduto}.",
            $"O link vale por {RegrasDaConta.ValidadeDosLinksPorExtenso} e só pode ser usado uma vez. Ao redefinir, as sessões abertas em outros aparelhos são encerradas.",
            "Se você não pediu a redefinição, ignore este e-mail: sua senha continua a mesma.",
        };

        return email.EnviarAsync(
            ModelosDeEmail.Montar(
                para: pendente.Email,
                assunto: $"Redefina sua senha no {app.NomeDoProduto}",
                paragrafos: paragrafos,
                textoDoBotao: "Redefinir senha",
                link: link),
            cancellationToken);
    }
}
