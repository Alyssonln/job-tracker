using System.Net;
using JobTracker.Api.Tests.Infraestrutura;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using static JobTracker.Api.Tests.Infraestrutura.RespostasDaApi;

namespace JobTracker.Api.Tests.Observabilidade;

public class PoliticaDeLogsTests(PoliticaDeLogsTests.ApiComTodosOsLogs api) : IClassFixture<PoliticaDeLogsTests.ApiComTodosOsLogs>
{
    [Fact]
    public async Task Requisicoes_com_nome_email_e_senha_nao_deixam_esses_valores_em_nenhum_registro_de_log()
    {
        var nome = $"Nome Secreto {Guid.NewGuid():N}";
        var email = EmailUnico();
        var senha = $"senha secreta {Guid.NewGuid():N}";
        var senhaErrada = $"senha errada {Guid.NewGuid():N}";
        using var cliente = api.CriarCliente();
        api.Logs.Clear();

        (await cliente.CadastrarAsync(nome, email, senha)).StatusCode.ShouldBe(HttpStatusCode.Created);
        (await cliente.CadastrarAsync(nome, email, senha)).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await cliente.SairAsync()).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await cliente.EntrarAsync(email, senhaErrada)).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await cliente.EntrarAsync(email, senha)).StatusCode.ShouldBe(HttpStatusCode.NoContent);
        (await cliente.ObterContaAtualAsync()).StatusCode.ShouldBe(HttpStatusCode.OK);

        var registros = api.Logs.GetSnapshot();

        // Garante que a captura viu de fato os detalhes (inclusive os comandos SQL do EF Core).
        registros.ShouldContain(r => r.Category == "Microsoft.EntityFrameworkCore.Database.Command");
        foreach (var registro in registros.Where(r => r.Category != CategoriaDoEmailDeDesenvolvimento))
        {
            var texto = TextoCompleto(registro);
            foreach (var segredo in new[] { nome, email, senha, senhaErrada })
            {
                texto.ShouldNotContain(segredo, Case.Insensitive, $"Registro de {registro.Category} contém dado pessoal.");
            }
        }
    }

    /// <summary>
    /// O adaptador de e-mail de desenvolvimento escreve as mensagens no console de propósito (para
    /// mostrar o link); a Api se recusa a subir com ele em produção, então fica fora da política.
    /// </summary>
    private const string CategoriaDoEmailDeDesenvolvimento = "JobTracker.Infrastructure.Email.EmailEmMemoria";

    /// <summary>Mensagem, valores estruturados, escopos e exceção do registro.</summary>
    private static string TextoCompleto(FakeLogRecord registro) =>
        string.Join(
            Environment.NewLine,
            new[] { registro.Message, registro.Exception?.ToString() }
                .Concat(registro.StructuredState?.Select(par => $"{par.Key}={par.Value}") ?? [])
                .Concat(registro.Scopes.Select(escopo => escopo?.ToString())));

    /// <summary>Api com todos os logs ligados (nível Trace em todas as categorias), capturados em memória.</summary>
    public sealed class ApiComTodosOsLogs : ApiComBancoFactory
    {
        public FakeLogCollector Logs => Services.GetFakeLogCollector();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.UseSetting("Logging:LogLevel:Default", "Trace");
            builder.UseSetting("Logging:LogLevel:Microsoft.AspNetCore", "Trace");
            builder.ConfigureLogging(logging => logging.AddFakeLogging());
        }
    }
}
