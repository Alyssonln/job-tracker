using System.Net;
using System.Net.Http.Json;

namespace JobTracker.Api.Tests.Infraestrutura;

/// <summary>Formatos de resposta da Api e verificações comuns aos testes.</summary>
public static class RespostasDaApi
{
    public static string EmailUnico() => $"pessoa-{Guid.NewGuid():N}@exemplo.com.br";

    public static async Task<ProblemaResposta> LerProblemaAsync(HttpResponseMessage resposta)
    {
        resposta.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
        var problema = await resposta.Content.ReadFromJsonAsync<ProblemaResposta>(TestContext.Current.CancellationToken);
        return problema.ShouldNotBeNull();
    }

    public static async Task DeveSerErroDeValidacao(HttpResponseMessage resposta, string campo, string mensagem)
    {
        resposta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problema = await LerProblemaAsync(resposta);
        problema.Errors.ShouldNotBeNull().ShouldContainKey(campo);
        problema.Errors[campo].ShouldContain(mensagem);
    }
}

public sealed record ContaResposta(string Nome, string Email, bool EmailConfirmado);

public sealed record ProblemaResposta(string Title, Dictionary<string, string[]>? Errors);
