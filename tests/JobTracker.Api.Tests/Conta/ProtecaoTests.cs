using System.Net;
using System.Net.Http.Json;
using JobTracker.Api.Tests.Infraestrutura;
using static JobTracker.Api.Tests.Infraestrutura.RespostasDaApi;

namespace JobTracker.Api.Tests.Conta;

public class ProtecaoTests(ApiComBancoFactory api) : IClassFixture<ApiComBancoFactory>
{
    [Fact]
    public async Task Cadastro_sem_token_antiforgery_e_rejeitado()
    {
        using var cliente = api.CriarCliente();

        var resposta = await cliente.Http.PostAsJsonAsync(
            "/api/conta/cadastrar",
            new { nome = "Ana", email = EmailUnico(), senha = "senha longa e facil" },
            TestContext.Current.CancellationToken);

        resposta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await cliente.ObterContaAtualAsync()).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Sair_sem_token_antiforgery_e_rejeitado_e_a_sessao_continua()
    {
        using var cliente = api.CriarCliente();
        (await cliente.CadastrarAsync("Ana", EmailUnico(), "senha longa e facil")).StatusCode.ShouldBe(HttpStatusCode.Created);
        cliente.Http.DefaultRequestHeaders.Remove(ClienteDaApi.CabecalhoAntiforgery);

        var resposta = await cliente.Http.PostAsync("/api/conta/sair", content: null, TestContext.Current.CancellationToken);

        resposta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await cliente.ObterContaAtualAsync()).StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
