using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using JobTracker.Application.Email;
using Microsoft.AspNetCore.WebUtilities;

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

    /// <summary>Conta da sessão do cliente (falha se não houver sessão).</summary>
    public static async Task<ContaResposta> LerContaAsync(ClienteDaApi cliente)
    {
        var resposta = await cliente.ObterContaAtualAsync();
        resposta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var conta = await resposta.Content.ReadFromJsonAsync<ContaResposta>(TestContext.Current.CancellationToken);
        return conta.ShouldNotBeNull();
    }

    /// <summary>O link de confirmação contido no texto do e-mail.</summary>
    public static Uri LinkDeConfirmacao(MensagemDeEmail mensagem) => LinkDoEmail(mensagem, "confirmar-email");

    /// <summary>O link de redefinição de senha contido no texto do e-mail.</summary>
    public static Uri LinkDeRedefinicaoDeSenha(MensagemDeEmail mensagem) => LinkDoEmail(mensagem, "redefinir-senha");

    /// <summary>Usuário e token do link, como o SPA os lê da barra de endereço.</summary>
    public static (string Usuario, string Token) LerUsuarioETokenDoLink(Uri link)
    {
        var parametros = QueryHelpers.ParseQuery(link.Query);
        return (parametros["usuario"].ToString(), parametros["token"].ToString());
    }

    private static Uri LinkDoEmail(MensagemDeEmail mensagem, string rota)
    {
        var link = Regex.Match(mensagem.Texto, $@"https://\S+/{rota}\?\S+");
        link.Success.ShouldBeTrue($"O e-mail não tem link para {rota}:{Environment.NewLine}{mensagem.Texto}");
        return new Uri(link.Value);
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

public sealed record ProblemaResposta(string Title, string? Detail, Dictionary<string, string[]>? Errors);
