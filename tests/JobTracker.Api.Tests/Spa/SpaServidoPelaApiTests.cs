using System.Net;
using JobTracker.Api.Tests.Infraestrutura;

namespace JobTracker.Api.Tests.Spa;

public class SpaServidoPelaApiTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/")]
    [InlineData("/candidaturas")]
    [InlineData("/minha-trilha/qualquer/coisa")]
    public async Task Rota_do_cliente_carrega_o_index_html_do_spa(string rota)
    {
        var resposta = await api.CreateClient().GetAsync(rota, TestContext.Current.CancellationToken);

        resposta.StatusCode.ShouldBe(HttpStatusCode.OK);
        resposta.Content.Headers.ContentType?.MediaType.ShouldBe("text/html");
        var html = await resposta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        html.ShouldContain(ApiFactory.MarcadorDoIndex);
    }

    [Theory]
    [InlineData("/api/rota-que-nao-existe")]
    [InlineData("/api/sistema/rota-que-nao-existe")]
    public async Task Rota_desconhecida_da_api_responde_404_em_vez_do_spa(string rota)
    {
        var resposta = await api.CreateClient().GetAsync(rota, TestContext.Current.CancellationToken);

        resposta.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var corpo = await resposta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        corpo.ShouldNotContain(ApiFactory.MarcadorDoIndex);
    }
}
