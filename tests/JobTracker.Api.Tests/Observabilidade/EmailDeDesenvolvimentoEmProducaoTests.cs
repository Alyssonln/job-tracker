using JobTracker.Api.Tests.Infraestrutura;
using Microsoft.AspNetCore.Hosting;

namespace JobTracker.Api.Tests.Observabilidade;

public class EmailDeDesenvolvimentoEmProducaoTests
{
    [Fact]
    public void Api_nao_sobe_em_producao_com_o_email_de_desenvolvimento_que_escreve_mensagens_no_log()
    {
        using var api = new ApiEmProducaoComEmailEmMemoria();

        var erro = Should.Throw<InvalidOperationException>(() => api.CreateClient());

        erro.Message.ShouldContain("não é permitido em produção");
    }

    private sealed class ApiEmProducaoComEmailEmMemoria : ApiFactory
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.UseEnvironment("Production");
        }
    }
}
