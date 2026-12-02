using JobTracker.Api.Tests.Infraestrutura;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JobTracker.Api.Tests.Banco;

public class BancoDeTesteTests(ApiComBancoFactory api) : IClassFixture<ApiComBancoFactory>
{
    [Fact]
    public async Task Api_de_teste_recebe_um_sql_server_real_que_aceita_consultas()
    {
        var configuracao = api.Services.GetRequiredService<IConfiguration>();
        configuracao[ApiComBancoFactory.ChaveDaConnectionString].ShouldBe(api.SqlServer.GetConnectionString());

        var resultado = await api.SqlServer.ExecScriptAsync("SELECT 1", TestContext.Current.CancellationToken);

        resultado.ExitCode.ShouldBe(0, resultado.Stderr);
    }
}
