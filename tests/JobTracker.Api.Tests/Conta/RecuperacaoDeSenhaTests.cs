using System.Net;
using JobTracker.Api.Tests.Infraestrutura;
using static JobTracker.Api.Tests.Infraestrutura.RespostasDaApi;

namespace JobTracker.Api.Tests.Conta;

public class RecuperacaoDeSenhaTests(ApiComBancoFactory api) : IClassFixture<ApiComBancoFactory>
{
    private const string SenhaAntiga = "senha longa e facil";
    private const string NovaSenha = "outra senha bem longa";

    [Fact]
    public async Task Pedido_de_recuperacao_responde_igual_para_email_inexistente_nao_confirmado_e_confirmado()
    {
        var naoConfirmado = await CadastrarAsync(confirmarEmail: false);
        var confirmado = await CadastrarAsync(confirmarEmail: true);
        using var cliente = api.CriarCliente();

        var respostas = new List<(HttpStatusCode Status, string Corpo)>();
        foreach (var email in new[] { EmailUnico(), naoConfirmado, confirmado })
        {
            var resposta = await cliente.SolicitarRecuperacaoDeSenhaAsync(email);
            respostas.Add((resposta.StatusCode, await resposta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)));
        }

        respostas[0].Status.ShouldBe(HttpStatusCode.NoContent);
        respostas.Distinct().ShouldHaveSingleItem();
    }

    [Fact]
    public async Task So_o_email_confirmado_recebe_o_link_de_redefinicao_em_portugues()
    {
        var naoConfirmado = await CadastrarAsync(confirmarEmail: false);
        var confirmado = await CadastrarAsync(confirmarEmail: true);
        using var cliente = api.CriarCliente();

        await cliente.SolicitarRecuperacaoDeSenhaAsync(naoConfirmado);
        await cliente.SolicitarRecuperacaoDeSenhaAsync(confirmado);

        api.Emails.MensagensPara(naoConfirmado).ShouldNotContain(m => m.Assunto.Contains("senha", StringComparison.OrdinalIgnoreCase));
        var mensagem = api.Emails.MensagensPara(confirmado)[^1];
        mensagem.Assunto.ShouldBe("Redefina sua senha no JobTracker");
        mensagem.Texto.ShouldContain("Olá, Ana");
        LinkDeRedefinicaoDeSenha(mensagem).GetLeftPart(UriPartial.Path).ShouldBe("https://localhost/redefinir-senha");
    }

    [Fact]
    public async Task Redefinir_com_link_valido_troca_a_senha_e_entra_no_app()
    {
        var email = await CadastrarAsync(confirmarEmail: true);
        var (usuario, token) = await PedirLinkAsync(email);

        using var navegadorDoLink = api.CriarCliente();
        var redefinicao = await navegadorDoLink.RedefinirSenhaAsync(usuario, token, NovaSenha);

        redefinicao.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await LerContaAsync(navegadorDoLink)).Email.ShouldBe(email);
        using var outro = api.CriarCliente();
        (await outro.EntrarAsync(email, SenhaAntiga)).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await outro.EntrarAsync(email, NovaSenha)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Link_com_mais_de_1_hora_e_recusado_com_mensagem_e_opcao_de_pedir_outro()
    {
        var email = await CadastrarAsync(confirmarEmail: true);
        var (usuario, token) = await PedirLinkAsync(email);

        api.Relogio.Advance(TimeSpan.FromHours(1) + TimeSpan.FromSeconds(1));
        using var cliente = api.CriarCliente();
        var redefinicao = await cliente.RedefinirSenhaAsync(usuario, token, NovaSenha);

        await DeveSerLinkRecusadoAsync(redefinicao);
        (await cliente.EntrarAsync(email, SenhaAntiga)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Link_ja_usado_e_recusado()
    {
        var email = await CadastrarAsync(confirmarEmail: true);
        var (usuario, token) = await PedirLinkAsync(email);
        using var cliente = api.CriarCliente();
        (await cliente.RedefinirSenhaAsync(usuario, token, NovaSenha)).StatusCode.ShouldBe(HttpStatusCode.NoContent);

        using var outro = api.CriarCliente();
        var reuso = await outro.RedefinirSenhaAsync(usuario, token, "terceira senha qualquer");

        await DeveSerLinkRecusadoAsync(reuso);
        (await outro.EntrarAsync(email, NovaSenha)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Redefinir_a_senha_encerra_as_sessoes_de_outros_navegadores()
    {
        var email = await CadastrarAsync(confirmarEmail: true);
        using var outroNavegador = api.CriarCliente();
        (await outroNavegador.EntrarAsync(email, SenhaAntiga)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var (usuario, token) = await PedirLinkAsync(email);

        using var navegadorDoLink = api.CriarCliente();
        (await navegadorDoLink.RedefinirSenhaAsync(usuario, token, NovaSenha)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        api.Relogio.Advance(TimeSpan.FromMinutes(1) + TimeSpan.FromSeconds(1));

        (await outroNavegador.ObterContaAtualAsync()).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await navegadorDoLink.ObterContaAtualAsync()).StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Redefinir_a_senha_desbloqueia_o_login_bloqueado_por_tentativas()
    {
        var email = await CadastrarAsync(confirmarEmail: true);
        using var cliente = api.CriarCliente();
        for (var tentativa = 0; tentativa < 5; tentativa++)
        {
            await cliente.EntrarAsync(email, "senha errada");
        }

        (await cliente.EntrarAsync(email, SenhaAntiga)).StatusCode.ShouldBe(HttpStatusCode.Locked);
        var (usuario, token) = await PedirLinkAsync(email);
        (await cliente.RedefinirSenhaAsync(usuario, token, NovaSenha)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await cliente.SairAsync()).StatusCode.ShouldBe(HttpStatusCode.NoContent);

        (await cliente.EntrarAsync(email, NovaSenha)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Nova_senha_com_menos_de_8_caracteres_e_recusada_sem_gastar_o_link()
    {
        var email = await CadastrarAsync(confirmarEmail: true);
        var (usuario, token) = await PedirLinkAsync(email);
        using var cliente = api.CriarCliente();

        var curta = await cliente.RedefinirSenhaAsync(usuario, token, "curta");

        await DeveSerErroDeValidacao(curta, "novaSenha", "A senha deve ter pelo menos 8 caracteres.");
        (await cliente.RedefinirSenhaAsync(usuario, token, NovaSenha)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    private static async Task DeveSerLinkRecusadoAsync(HttpResponseMessage resposta)
    {
        resposta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problema = await LerProblemaAsync(resposta);
        problema.Title.ShouldBe("Este link de redefinição expirou ou já foi usado.");
        problema.Detail.ShouldBe("Peça um novo link em \"Esqueci minha senha\".");
    }

    /// <summary>Cria a conta "Ana" num navegador próprio, que sai em seguida.</summary>
    private async Task<string> CadastrarAsync(bool confirmarEmail)
    {
        using var cliente = api.CriarCliente();
        var email = EmailUnico();
        (await cliente.CadastrarAsync("Ana", email, SenhaAntiga)).StatusCode.ShouldBe(HttpStatusCode.Created);
        if (confirmarEmail)
        {
            var (usuario, token) = LerUsuarioETokenDoLink(LinkDeConfirmacao(api.Emails.MensagensPara(email).Single()));
            (await cliente.ConfirmarEmailAsync(usuario, token)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }

        (await cliente.SairAsync()).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        return email;
    }

    private async Task<(string Usuario, string Token)> PedirLinkAsync(string email)
    {
        using var cliente = api.CriarCliente();
        (await cliente.SolicitarRecuperacaoDeSenhaAsync(email)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        return LerUsuarioETokenDoLink(LinkDeRedefinicaoDeSenha(api.Emails.MensagensPara(email)[^1]));
    }
}
