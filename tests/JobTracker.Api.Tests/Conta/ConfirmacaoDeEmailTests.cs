using System.Net;
using JobTracker.Api.Tests.Infraestrutura;
using static JobTracker.Api.Tests.Infraestrutura.RespostasDaApi;

namespace JobTracker.Api.Tests.Conta;

public class ConfirmacaoDeEmailTests(ApiComBancoFactory api) : IClassFixture<ApiComBancoFactory>
{
    [Fact]
    public async Task Cadastro_envia_email_de_confirmacao_em_portugues_com_link_para_o_app()
    {
        using var cliente = api.CriarCliente();
        var email = EmailUnico();

        (await cliente.CadastrarAsync("Ana Souza", email, "senha longa e facil")).StatusCode.ShouldBe(HttpStatusCode.Created);

        var mensagem = api.Emails.MensagensPara(email).ShouldHaveSingleItem();
        mensagem.Assunto.ShouldBe("Confirme seu e-mail no JobTracker");
        mensagem.Texto.ShouldContain("Olá, Ana Souza");
        mensagem.Html.ShouldContain("Olá, Ana Souza");
        LinkDeConfirmacao(mensagem).GetLeftPart(UriPartial.Path).ShouldBe("https://localhost/confirmar-email");
    }

    [Fact]
    public async Task Link_de_confirmacao_confirma_o_email_mesmo_aberto_em_outro_navegador()
    {
        using var cliente = api.CriarCliente();
        var email = EmailUnico();
        (await cliente.CadastrarAsync("Ana", email, "senha longa e facil")).StatusCode.ShouldBe(HttpStatusCode.Created);
        var (usuario, token) = LerUsuarioETokenDoLink(LinkDeConfirmacao(api.Emails.MensagensPara(email).Single()));

        using var outroNavegador = api.CriarCliente();
        var confirmacao = await outroNavegador.ConfirmarEmailAsync(usuario, token);

        confirmacao.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await LerContaAsync(cliente)).EmailConfirmado.ShouldBeTrue();
    }

    [Fact]
    public async Task Link_com_mais_de_1_hora_e_recusado_com_mensagem_e_opcao_de_reenviar()
    {
        using var cliente = api.CriarCliente();
        var email = EmailUnico();
        (await cliente.CadastrarAsync("Ana", email, "senha longa e facil")).StatusCode.ShouldBe(HttpStatusCode.Created);
        var (usuario, token) = LerUsuarioETokenDoLink(LinkDeConfirmacao(api.Emails.MensagensPara(email).Single()));

        api.Relogio.Advance(TimeSpan.FromHours(1) + TimeSpan.FromSeconds(1));
        var confirmacao = await cliente.ConfirmarEmailAsync(usuario, token);

        confirmacao.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problema = await LerProblemaAsync(confirmacao);
        problema.Title.ShouldBe("Este link de confirmação expirou ou não é mais válido.");
        problema.Detail.ShouldBe("Peça um novo link em \"Reenviar confirmação\".");
        (await LerContaAsync(cliente)).EmailConfirmado.ShouldBeFalse();
    }

    [Fact]
    public async Task Reenviar_confirmacao_envia_um_novo_link_que_confirma_o_email()
    {
        using var cliente = api.CriarCliente();
        var email = EmailUnico();
        (await cliente.CadastrarAsync("Ana", email, "senha longa e facil")).StatusCode.ShouldBe(HttpStatusCode.Created);
        api.Relogio.Advance(TimeSpan.FromHours(2));

        var reenvio = await cliente.ReenviarConfirmacaoAsync();

        reenvio.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var mensagens = api.Emails.MensagensPara(email);
        mensagens.Count.ShouldBe(2);
        var (usuario, token) = LerUsuarioETokenDoLink(LinkDeConfirmacao(mensagens[^1]));
        (await cliente.ConfirmarEmailAsync(usuario, token)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await LerContaAsync(cliente)).EmailConfirmado.ShouldBeTrue();
    }

    [Fact]
    public async Task Reenviar_confirmacao_de_email_ja_confirmado_responde_409_sem_enviar()
    {
        using var cliente = api.CriarCliente();
        var email = EmailUnico();
        (await cliente.CadastrarAsync("Ana", email, "senha longa e facil")).StatusCode.ShouldBe(HttpStatusCode.Created);
        var (usuario, token) = LerUsuarioETokenDoLink(LinkDeConfirmacao(api.Emails.MensagensPara(email).Single()));
        (await cliente.ConfirmarEmailAsync(usuario, token)).StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var reenvio = await cliente.ReenviarConfirmacaoAsync();

        reenvio.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await LerProblemaAsync(reenvio)).Title.ShouldBe("Seu e-mail já está confirmado.");
        api.Emails.MensagensPara(email).Count.ShouldBe(1);
    }

    [Fact]
    public async Task Sem_confirmar_o_email_a_pessoa_entra_e_usa_o_app_normalmente()
    {
        using var cliente = api.CriarCliente();
        var email = EmailUnico();
        (await cliente.CadastrarAsync("Ana", email, "senha longa e facil")).StatusCode.ShouldBe(HttpStatusCode.Created);
        (await cliente.SairAsync()).StatusCode.ShouldBe(HttpStatusCode.NoContent);

        (await cliente.EntrarAsync(email, "senha longa e facil")).StatusCode.ShouldBe(HttpStatusCode.NoContent);

        (await LerContaAsync(cliente)).EmailConfirmado.ShouldBeFalse();
    }

    [Theory]
    [InlineData("nao-e-um-guid", null)]
    [InlineData(null, "token-adulterado")]
    [InlineData("00000000-0000-0000-0000-000000000001", null)]
    public async Task Link_adulterado_e_recusado(string? usuarioTrocado, string? tokenTrocado)
    {
        using var cliente = api.CriarCliente();
        var email = EmailUnico();
        (await cliente.CadastrarAsync("Ana", email, "senha longa e facil")).StatusCode.ShouldBe(HttpStatusCode.Created);
        var (usuario, token) = LerUsuarioETokenDoLink(LinkDeConfirmacao(api.Emails.MensagensPara(email).Single()));

        var confirmacao = await cliente.ConfirmarEmailAsync(usuarioTrocado ?? usuario, tokenTrocado ?? token);

        confirmacao.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await LerContaAsync(cliente)).EmailConfirmado.ShouldBeFalse();
    }
}
