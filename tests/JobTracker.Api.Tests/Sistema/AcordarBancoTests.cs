using System.Net;
using System.Net.Http.Json;
using JobTracker.Api.Tests.Infraestrutura;

namespace JobTracker.Api.Tests.Sistema;

public class AcordarBancoTests(ApiComBancoFactory api) : IClassFixture<ApiComBancoFactory>
{
    internal const string Rota = "/api/sistema/acordar-banco";

    [Fact]
    public async Task Acordar_banco_responde_que_o_sistema_esta_no_ar_quando_o_banco_responde()
    {
        using var cliente = api.CriarCliente();

        var resposta = await cliente.Http.GetAsync(Rota, TestContext.Current.CancellationToken);

        resposta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var corpo = await resposta.Content.ReadFromJsonAsync<StatusResposta>(TestContext.Current.CancellationToken);
        corpo.ShouldNotBeNull().Situacao.ShouldBe("no-ar");
    }

    internal sealed record StatusResposta(string Situacao);
}

public class AcordarBancoForaDoArTests(AcordarBancoForaDoArTests.ApiComBancoForaDoAr api)
    : IClassFixture<AcordarBancoForaDoArTests.ApiComBancoForaDoAr>
{
    [Fact]
    public async Task Acordar_banco_falha_quando_o_banco_nao_responde_e_status_continua_no_ar()
    {
        var cliente = api.CreateClient(new() { BaseAddress = new Uri("https://localhost") });

        var acordar = await cliente.GetAsync(AcordarBancoTests.Rota, TestContext.Current.CancellationToken);
        var status = await cliente.GetAsync("/api/sistema/status", TestContext.Current.CancellationToken);

        // 5xx: o SPA trata como falha transitória e tenta de novo.
        ((int)acordar.StatusCode).ShouldBeGreaterThanOrEqualTo(500);
        status.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    /// <summary>Api apontando para um servidor de banco que não existe, sem retentativas para o teste não esperar.</summary>
    public sealed class ApiComBancoForaDoAr : ApiFactory
    {
        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.UseSetting(
                $"ConnectionStrings:{JobTracker.Infrastructure.DependencyInjection.ConnectionStringName}",
                "Server=127.0.0.1,1;Database=Nenhum;User Id=ninguem;Password=x;Connect Timeout=2;TrustServerCertificate=True");
            builder.UseSetting("Banco:MaximoDeRetentativas", "0");
        }
    }
}

public class LimiteParaAcordarBancoTests(LimiteParaAcordarBancoTests.ApiComLimiteBaixo api)
    : IClassFixture<LimiteParaAcordarBancoTests.ApiComLimiteBaixo>
{
    [Fact]
    public async Task Excesso_de_chamadas_para_acordar_o_banco_pelo_mesmo_ip_responde_429()
    {
        using var cliente = api.CriarCliente();
        for (var chamada = 1; chamada <= ApiComLimiteBaixo.Limite; chamada++)
        {
            (await cliente.Http.GetAsync(AcordarBancoTests.Rota, TestContext.Current.CancellationToken)).StatusCode.ShouldBe(HttpStatusCode.OK);
        }

        var excesso = await cliente.Http.GetAsync(AcordarBancoTests.Rota, TestContext.Current.CancellationToken);

        excesso.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        (await RespostasDaApi.LerProblemaAsync(excesso)).Title.ShouldBe("Muitas tentativas em pouco tempo.");
    }

    public sealed class ApiComLimiteBaixo : ApiComBancoFactory
    {
        public const int Limite = 3;

        protected override int LimiteDeChamadasParaAcordarOBanco => Limite;
    }
}
