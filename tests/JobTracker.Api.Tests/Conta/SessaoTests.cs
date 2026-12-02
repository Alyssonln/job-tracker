using System.Net;
using JobTracker.Api.Tests.Infraestrutura;
using static JobTracker.Api.Tests.Infraestrutura.RespostasDaApi;

namespace JobTracker.Api.Tests.Conta;

public class SessaoTests(ApiComBancoFactory api) : IClassFixture<ApiComBancoFactory>
{
    [Fact]
    public async Task Recurso_interno_sem_sessao_responde_401_sem_redirecionar()
    {
        using var cliente = api.CriarCliente();

        var resposta = await cliente.ObterContaAtualAsync();

        resposta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        resposta.Headers.Location.ShouldBeNull();
        resposta.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
    }

    [Fact]
    public async Task Sair_encerra_a_sessao_imediatamente()
    {
        using var cliente = api.CriarCliente();
        (await cliente.CadastrarAsync("Ana", EmailUnico(), "senha longa e facil")).StatusCode.ShouldBe(HttpStatusCode.Created);
        (await cliente.ObterContaAtualAsync()).StatusCode.ShouldBe(HttpStatusCode.OK);

        var saida = await cliente.SairAsync();

        saida.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await cliente.ObterContaAtualAsync()).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
