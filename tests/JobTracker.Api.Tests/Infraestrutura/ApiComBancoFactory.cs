using JobTracker.Infrastructure;
using JobTracker.Infrastructure.Email;
using JobTracker.Infrastructure.Persistencia;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace JobTracker.Api.Tests.Infraestrutura;

/// <summary>
/// Sobe a Api com um banco próprio (migrations aplicadas) num SQL Server real em container,
/// igual na máquina local e no CI, e com relógio controlado pelo teste. Exige Docker.
/// </summary>
public class ApiComBancoFactory : ApiFactory, IAsyncLifetime
{
    private string _connectionString = string.Empty;

    /// <summary>Relógio da Api; avance-o para simular a passagem do tempo.</summary>
    public FakeTimeProvider Relogio { get; } = new(DateTimeOffset.UtcNow);

    /// <summary>E-mails que a Api "enviou" (adaptador falso em memória).</summary>
    public EmailEmMemoria Emails => Services.GetRequiredService<EmailEmMemoria>();

    /// <summary>Tentativas permitidas por IP nos endpoints de cadastro e login, por janela.</summary>
    protected virtual int LimiteDeTentativasDaConta => 10_000;

    /// <summary>Chamadas permitidas por IP ao endpoint de acordar o banco, por janela.</summary>
    protected virtual int LimiteDeChamadasParaAcordarOBanco => 10_000;

    public async ValueTask InitializeAsync()
    {
        var servidor = await SqlServerCompartilhado.ObterAsync();
        _connectionString = new SqlConnectionStringBuilder(servidor.GetConnectionString())
        {
            InitialCatalog = $"jobtracker_testes_{Guid.NewGuid():N}",
        }.ConnectionString;

        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    /// <summary>Cliente HTTPS (os cookies de sessão são Secure) que guarda cookies entre requisições.</summary>
    public ClienteDaApi CriarCliente() =>
        new(CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") }));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting($"ConnectionStrings:{DependencyInjection.ConnectionStringName}", _connectionString);
        builder.UseSetting("LimiteDeRequisicoes:Conta:Tentativas", LimiteDeTentativasDaConta.ToString(System.Globalization.CultureInfo.InvariantCulture));
        builder.UseSetting("LimiteDeRequisicoes:AcordarBanco:Tentativas", LimiteDeChamadasParaAcordarOBanco.ToString(System.Globalization.CultureInfo.InvariantCulture));
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Relogio);
        });
    }
}
