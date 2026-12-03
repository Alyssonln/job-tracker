using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace JobTracker.Infrastructure.Persistencia;

/// <summary>
/// Usada só pelas ferramentas do EF Core (gerar migrations e o migration bundle do deploy), para
/// não depender de subir a Api com toda a configuração de produção. O bundle recebe a connection
/// string real em --connection.
/// </summary>
internal sealed class AppDbContextDesignTimeFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string BancoLocal = "Server=localhost,1433;Database=JobTracker;Integrated Security=False;TrustServerCertificate=True";

    public AppDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(BancoLocal).Options);
}
