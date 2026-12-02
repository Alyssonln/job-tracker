using Microsoft.AspNetCore.Hosting;
using Testcontainers.MsSql;

namespace JobTracker.Api.Tests.Infraestrutura;

/// <summary>
/// Sobe a Api apontando para um SQL Server real em container (Testcontainers),
/// igual na máquina local e no CI. Exige Docker em execução.
/// </summary>
public sealed class ApiComBancoFactory : ApiFactory, IAsyncLifetime
{
    public const string ChaveDaConnectionString = "ConnectionStrings:JobTracker";

    private readonly MsSqlContainer _sqlServer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public MsSqlContainer SqlServer => _sqlServer;

    public ValueTask InitializeAsync() => new(_sqlServer.StartAsync());

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting(ChaveDaConnectionString, _sqlServer.GetConnectionString());
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _sqlServer.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
