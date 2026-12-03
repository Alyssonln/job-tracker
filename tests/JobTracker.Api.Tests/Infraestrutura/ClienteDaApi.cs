using System.Net.Http.Json;

namespace JobTracker.Api.Tests.Infraestrutura;

/// <summary>
/// Chama a Api como o SPA chamaria: guarda os cookies e envia o token antiforgery
/// no cabeçalho, renovando-o após entrar ou sair (o token é ligado à identidade).
/// </summary>
public sealed class ClienteDaApi(HttpClient http) : IDisposable
{
    public const string CabecalhoAntiforgery = "X-XSRF-TOKEN";

    private static CancellationToken Cancelamento => TestContext.Current.CancellationToken;

    public HttpClient Http => http;

    public async Task RenovarTokenAntiforgeryAsync()
    {
        var resposta = await http.GetFromJsonAsync<TokenAntiforgery>("/api/antiforgery", Cancelamento);
        http.DefaultRequestHeaders.Remove(CabecalhoAntiforgery);
        http.DefaultRequestHeaders.Add(CabecalhoAntiforgery, resposta!.Token);
    }

    public Task<HttpResponseMessage> CadastrarAsync(string nome, string email, string senha) =>
        EnviarERenovarTokenAsync("/api/conta/cadastrar", new { nome, email, senha });

    public Task<HttpResponseMessage> EntrarAsync(string email, string senha) =>
        EnviarERenovarTokenAsync("/api/conta/entrar", new { email, senha });

    public Task<HttpResponseMessage> SairAsync() =>
        EnviarERenovarTokenAsync("/api/conta/sair", new { });

    public Task<HttpResponseMessage> ConfirmarEmailAsync(string usuario, string token) =>
        EnviarERenovarTokenAsync("/api/conta/confirmar-email", new { usuario, token });

    public Task<HttpResponseMessage> ReenviarConfirmacaoAsync() =>
        EnviarERenovarTokenAsync("/api/conta/reenviar-confirmacao", new { });

    public Task<HttpResponseMessage> SolicitarRecuperacaoDeSenhaAsync(string email) =>
        EnviarERenovarTokenAsync("/api/conta/recuperar-senha", new { email });

    public Task<HttpResponseMessage> RedefinirSenhaAsync(string usuario, string token, string novaSenha) =>
        EnviarERenovarTokenAsync("/api/conta/redefinir-senha", new { usuario, token, novaSenha });

    public Task<HttpResponseMessage> ObterContaAtualAsync() => http.GetAsync("/api/conta", Cancelamento);

    public void Dispose() => http.Dispose();

    private async Task<HttpResponseMessage> EnviarERenovarTokenAsync(string caminho, object corpo)
    {
        if (!http.DefaultRequestHeaders.Contains(CabecalhoAntiforgery))
        {
            await RenovarTokenAntiforgeryAsync();
        }

        var resposta = await http.PostAsJsonAsync(caminho, corpo, Cancelamento);
        if (resposta.IsSuccessStatusCode)
        {
            await RenovarTokenAntiforgeryAsync();
        }

        return resposta;
    }

    private sealed record TokenAntiforgery(string Token);
}
