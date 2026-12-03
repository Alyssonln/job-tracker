using System.Net;
using System.Net.Http.Json;
using JobTracker.Api.Tests.Infraestrutura;
using static JobTracker.Api.Tests.Infraestrutura.RespostasDaApi;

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
            (await LerProblemaAsync(resposta)).Title.ShouldBe("Muitas tentativas em pouco tempo.");
        }
    }

    [Fact]
    public async Task Excesso_de_pedidos_de_recuperacao_de_senha_pelo_mesmo_ip_responde_429()
    {
        using var cliente = api.CriarCliente();
        cliente.Http.DefaultRequestHeaders.Add("X-Forwarded-For", "203.0.113.30");
        for (var tentativa = 1; tentativa <= ApiComLimiteBaixo.Limite; tentativa++)
        {
            (await cliente.SolicitarRecuperacaoDeSenhaAsync(EmailUnico())).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }

        var excesso = await cliente.SolicitarRecuperacaoDeSenhaAsync(EmailUnico());

        excesso.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        (await LerProblemaAsync(excesso)).Title.ShouldBe("Muitas tentativas em pouco tempo.");
    }

    [Fact]
    public async Task Limite_vale_por_ip_de_origem_informado_pelo_proxy_do_app_service()
    {
        // Em produção a Api fica atrás do proxy do App Service, que informa o IP de origem em X-Forwarded-For.
        using var atacante = api.CriarCliente();
        atacante.Http.DefaultRequestHeaders.Add("X-Forwarded-For", "203.0.113.10");
        for (var tentativa = 1; tentativa <= ApiComLimiteBaixo.Limite; tentativa++)
        {
            await atacante.EntrarAsync(EmailUnico(), "senha qualquer");
        }

        (await atacante.EntrarAsync(EmailUnico(), "senha qualquer")).StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);

        using var outraPessoa = api.CriarCliente();
        outraPessoa.Http.DefaultRequestHeaders.Add("X-Forwarded-For", "198.51.100.20");
        (await outraPessoa.EntrarAsync(EmailUnico(), "senha qualquer")).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    public sealed class ApiComLimiteBaixo : ApiComBancoFactory
    {
        public const int Limite = 3;

        protected override int LimiteDeTentativasDaConta => Limite;
    }
}
