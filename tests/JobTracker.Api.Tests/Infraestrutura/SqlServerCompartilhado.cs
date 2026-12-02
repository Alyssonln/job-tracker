using Testcontainers.MsSql;

namespace JobTracker.Api.Tests.Infraestrutura;

/// <summary>
/// Um único SQL Server em container para todo o processo de testes; cada fábrica cria
/// o próprio banco nele. O container é removido pelo Testcontainers ao fim do processo.
/// </summary>
internal static class SqlServerCompartilhado
{
    private static readonly Lazy<Task<MsSqlContainer>> Container = new(IniciarAsync);

    public static Task<MsSqlContainer> ObterAsync() => Container.Value;

    private static async Task<MsSqlContainer> IniciarAsync()
    {
        var container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();
        await container.StartAsync();
        return container;
    }
}
