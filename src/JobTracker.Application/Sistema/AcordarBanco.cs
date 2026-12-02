using JobTracker.Application.Abstractions;

namespace JobTracker.Application.Sistema;

/// <summary>
/// Acorda o banco (que pausa sem uso no plano gratuito) com uma consulta trivial e só responde
/// quando ele estiver disponível. Serve para a landing page preparar o app antes de redirecionar.
/// </summary>
public sealed record AcordarBanco;

/// <summary>Porta para verificar se o banco está respondendo.</summary>
public interface IDisponibilidadeDoBanco
{
    /// <summary>
    /// Executa uma consulta trivial (com as retentativas do acesso a dados); lança exceção se o
    /// banco não responder a tempo.
    /// </summary>
    Task ConsultarAsync(CancellationToken cancellationToken);
}

internal sealed class AcordarBancoHandler(IDisponibilidadeDoBanco banco) : IQueryHandler<AcordarBanco, StatusDoSistema>
{
    public async Task<StatusDoSistema> HandleAsync(AcordarBanco query, CancellationToken cancellationToken)
    {
        await banco.ConsultarAsync(cancellationToken);
        return StatusDoSistema.NoAr;
    }
}
