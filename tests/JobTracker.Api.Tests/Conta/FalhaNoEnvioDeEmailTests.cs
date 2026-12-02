using System.Net;
using JobTracker.Api.Tests.Infraestrutura;
using JobTracker.Application.Email;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using static JobTracker.Api.Tests.Infraestrutura.RespostasDaApi;

namespace JobTracker.Api.Tests.Conta;

public class FalhaNoEnvioDeEmailTests(FalhaNoEnvioDeEmailTests.ApiComEmailForaDoAr api)
    : IClassFixture<FalhaNoEnvioDeEmailTests.ApiComEmailForaDoAr>
{
    [Fact]
    public async Task Cadastro_funciona_mesmo_com_o_servico_de_email_fora_do_ar()
    {
        using var cliente = api.CriarCliente();

        var cadastro = await cliente.CadastrarAsync("Ana", EmailUnico(), "senha longa e facil");

        cadastro.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await LerContaAsync(cliente)).EmailConfirmado.ShouldBeFalse();
    }

    public sealed class ApiComEmailForaDoAr : ApiComBancoFactory
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEnvioDeEmail>();
                services.AddSingleton<IEnvioDeEmail, EmailForaDoAr>();
            });
        }
    }

    private sealed class EmailForaDoAr : IEnvioDeEmail
    {
        public Task EnviarAsync(MensagemDeEmail mensagem, CancellationToken cancellationToken) =>
            throw new HttpRequestException("Serviço de e-mail indisponível.");
    }
}
