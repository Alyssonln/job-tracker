using System.Net;
using System.Net.Http.Json;
using JobTracker.Api.Tests.Infraestrutura;
using static JobTracker.Api.Tests.Conta.CadastroTests;

namespace JobTracker.Api.Tests.Conta;

public class LimiteDeTentativasTests(LimiteDeTentativasTests.ApiComLimiteBaixo api)
    : IClassFixture<LimiteDeTentativasTests.ApiComLimiteBaixo>
{
    [Fact]
    public async Task Excesso_de_tentativas_de_login_e_cadastro_pelo_mesmo_ip_responde_429()
    {
        using var cliente = api.CriarCliente();
        for (var tentativa = 1; tentativa <= ApiComLimiteBaixo.Limite; tentativa++)
        {
            (await cliente.EntrarAsync(EmailUnico(), "senha qualquer")).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        }

        var login = await cliente.EntrarAsync(EmailUnico(), "senha qualquer");
        var cadastro = await cliente.CadastrarAsync("Ana", EmailUnico(), "senha longa e facil");

        foreach (var resposta in new[] { login, cadastro })
        {
            resposta.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
            var problema = await resposta.Content.ReadFromJsonAsync<ProblemaDeValidacao>(TestContext.Current.CancellationToken);
            problema.ShouldNotBeNull().Title.ShouldBe("Muitas tentativas em pouco tempo.");
        }
    }

    public sealed class ApiComLimiteBaixo : ApiComBancoFactory
    {
        public const int Limite = 3;

        protected override int LimiteDeTentativasDaConta => Limite;
    }
}
