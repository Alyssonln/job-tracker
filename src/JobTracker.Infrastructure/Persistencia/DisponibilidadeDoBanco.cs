using JobTracker.Application.Sistema;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Infrastructure.Persistencia;

/// <summary>
/// Consulta trivial pelo DbContext: passa pela mesma estratégia de retentativa das demais
/// consultas, que atravessa a retomada do banco pausado.
/// </summary>
internal sealed class DisponibilidadeDoBanco(AppDbContext db) : IDisponibilidadeDoBanco
{
    public async Task ConsultarAsync(CancellationToken cancellationToken) =>
        await db.Database.SqlQueryRaw<int>("SELECT 1 AS [Value]").SingleAsync(cancellationToken);
}
