using System.Net;
using System.Net.Http.Json;
using JobTracker.Api.Tests.Infraestrutura;

namespace JobTracker.Api.Tests.Sistema;

public class StatusDoSistemaTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Status_responde_que_o_servidor_esta_no_ar_sem_precisar_de_banco()
    {
        // ApiFactory não fornece banco algum: se o status dependesse dele, falharia.
        var resposta = await api.CreateClient().GetAsync("/api/sistema/status", TestContext.Current.CancellationToken);

        resposta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var corpo = await resposta.Content.ReadFromJsonAsync<StatusResposta>(TestContext.Current.CancellationToken);
        corpo.ShouldNotBeNull().Situacao.ShouldBe("no-ar");
    }

    private sealed record StatusResposta(string Situacao);
}
