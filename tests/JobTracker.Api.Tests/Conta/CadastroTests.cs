using System.Net;
using System.Net.Http.Json;
using JobTracker.Api.Tests.Infraestrutura;

namespace JobTracker.Api.Tests.Conta;

public class CadastroTests(ApiComBancoFactory api) : IClassFixture<ApiComBancoFactory>
{
    [Fact]
    public async Task Cadastro_valido_cria_a_conta_e_ja_entra_no_app()
    {
        using var cliente = api.CriarCliente();
        var email = EmailUnico();

        var cadastro = await cliente.CadastrarAsync("Ana Souza", email, "senha longa e facil");

        cadastro.StatusCode.ShouldBe(HttpStatusCode.Created);
        var conta = await cliente.ObterContaAtualAsync();
        conta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var corpo = await conta.Content.ReadFromJsonAsync<ContaResposta>(TestContext.Current.CancellationToken);
        corpo.ShouldBe(new ContaResposta("Ana Souza", email, EmailConfirmado: false));
    }

    [Fact]
    public async Task Senha_com_menos_de_8_caracteres_e_recusada_com_mensagem_clara()
    {
        using var cliente = api.CriarCliente();

        var resposta = await cliente.CadastrarAsync("Ana", EmailUnico(), "1234567");

        await DeveSerErroDeValidacao(resposta, "senha", "A senha deve ter pelo menos 8 caracteres.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("sem-arroba")]
    [InlineData("ana@")]
    [InlineData("ana@exemplo")]
    [InlineData("Ana <ana@exemplo.com>")]
    public async Task Email_invalido_e_recusado_com_mensagem_clara(string email)
    {
        using var cliente = api.CriarCliente();

        var resposta = await cliente.CadastrarAsync("Ana", email, "senha longa e facil");

        await DeveSerErroDeValidacao(resposta, "email", "Informe um e-mail válido.");
    }

    [Fact]
    public async Task Email_ja_cadastrado_e_recusado_com_caminho_para_entrar_ou_recuperar_a_senha()
    {
        var email = EmailUnico();
        using (var primeiro = api.CriarCliente())
        {
            (await primeiro.CadastrarAsync("Ana", email, "senha longa e facil")).StatusCode.ShouldBe(HttpStatusCode.Created);
        }

        using var segundo = api.CriarCliente();
        var resposta = await segundo.CadastrarAsync("Outra Ana", email.ToUpperInvariant(), "outra senha qualquer");

        resposta.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var problema = await resposta.Content.ReadFromJsonAsync<ProblemaDeValidacao>(TestContext.Current.CancellationToken);
        problema.ShouldNotBeNull().Title.ShouldBe("Já existe uma conta com este e-mail.");
    }

    internal static async Task DeveSerErroDeValidacao(HttpResponseMessage resposta, string campo, string mensagem)
    {
        resposta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        resposta.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
        var problema = await resposta.Content.ReadFromJsonAsync<ProblemaDeValidacao>(TestContext.Current.CancellationToken);
        problema.ShouldNotBeNull().Errors.ShouldContainKey(campo);
        problema.Errors[campo].ShouldContain(mensagem);
    }

    internal static string EmailUnico() => $"pessoa-{Guid.NewGuid():N}@exemplo.com.br";

    internal sealed record ContaResposta(string Nome, string Email, bool EmailConfirmado);

    internal sealed record ProblemaDeValidacao(string Title, Dictionary<string, string[]> Errors);
}
