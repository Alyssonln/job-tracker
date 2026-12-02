using System.Net;
using System.Net.Http.Json;
using JobTracker.Api.Tests.Infraestrutura;
using static JobTracker.Api.Tests.Conta.CadastroTests;

namespace JobTracker.Api.Tests.Conta;

public class LoginTests(ApiComBancoFactory api) : IClassFixture<ApiComBancoFactory>
{
    private const string Senha = "senha longa e facil";

    [Fact]
    public async Task Login_com_email_e_senha_corretos_abre_a_sessao()
    {
        var email = await CriarContaAsync();
        using var cliente = api.CriarCliente();

        var resposta = await cliente.EntrarAsync(email, Senha);

        resposta.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var conta = await cliente.ObterContaAtualAsync();
        conta.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await conta.Content.ReadFromJsonAsync<ContaResposta>(TestContext.Current.CancellationToken))!.Email.ShouldBe(email);
    }

    [Fact]
    public async Task Login_errado_tem_a_mesma_mensagem_generica_exista_ou_nao_a_conta()
    {
        var email = await CriarContaAsync();
        using var cliente = api.CriarCliente();

        var senhaErrada = await cliente.EntrarAsync(email, "senha errada demais");
        var contaInexistente = await cliente.EntrarAsync(EmailUnico(), Senha);

        foreach (var resposta in new[] { senhaErrada, contaInexistente })
        {
            resposta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
            (await TituloDoProblemaAsync(resposta)).ShouldBe("E-mail ou senha incorretos.");
        }

        (await cliente.ObterContaAtualAsync()).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Cinco_falhas_seguidas_bloqueiam_o_login_por_15_minutos()
    {
        var email = await CriarContaAsync();
        using var cliente = api.CriarCliente();

        for (var tentativa = 1; tentativa <= 4; tentativa++)
        {
            (await cliente.EntrarAsync(email, "senha errada demais")).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        }

        var quintaFalha = await cliente.EntrarAsync(email, "senha errada demais");
        var comSenhaCorreta = await cliente.EntrarAsync(email, Senha);

        foreach (var resposta in new[] { quintaFalha, comSenhaCorreta })
        {
            resposta.StatusCode.ShouldBe(HttpStatusCode.Locked);
            (await TituloDoProblemaAsync(resposta)).ShouldBe("Login bloqueado por 15 minutos após 5 tentativas sem sucesso.");
        }

        (await cliente.ObterContaAtualAsync()).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_volta_a_funcionar_depois_dos_15_minutos_de_bloqueio()
    {
        var email = await CriarContaAsync();
        using var cliente = api.CriarCliente();
        for (var tentativa = 1; tentativa <= 5; tentativa++)
        {
            await cliente.EntrarAsync(email, "senha errada demais");
        }

        api.Relogio.Advance(TimeSpan.FromMinutes(14));
        (await cliente.EntrarAsync(email, Senha)).StatusCode.ShouldBe(HttpStatusCode.Locked);

        api.Relogio.Advance(TimeSpan.FromMinutes(1) + TimeSpan.FromSeconds(1));
        (await cliente.EntrarAsync(email, Senha)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    private async Task<string> CriarContaAsync()
    {
        var email = EmailUnico();
        using var cliente = api.CriarCliente();
        (await cliente.CadastrarAsync("Ana", email, Senha)).StatusCode.ShouldBe(HttpStatusCode.Created);
        return email;
    }

    private static async Task<string?> TituloDoProblemaAsync(HttpResponseMessage resposta) =>
        (await resposta.Content.ReadFromJsonAsync<ProblemaDeValidacao>(TestContext.Current.CancellationToken))?.Title;
}
