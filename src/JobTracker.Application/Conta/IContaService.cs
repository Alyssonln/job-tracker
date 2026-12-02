namespace JobTracker.Application.Conta;

/// <summary>
/// Porta para o armazenamento de contas e a sessão da pessoa (implementada com
/// ASP.NET Core Identity na Infrastructure).
/// </summary>
public interface IContaService
{
    /// <summary>Cria a conta e já abre a sessão.</summary>
    Task<ResultadoDoCadastro> CadastrarEEntrarAsync(string nome, string email, string senha, CancellationToken cancellationToken);

    Task<ResultadoDoLogin> EntrarAsync(string email, string senha, CancellationToken cancellationToken);

    Task SairAsync(CancellationToken cancellationToken);

    /// <summary>Conta da sessão atual, ou null se não houver sessão.</summary>
    Task<ContaAtual?> ObterContaAtualAsync(CancellationToken cancellationToken);
}

public enum ResultadoDoCadastro
{
    Cadastrada,
    EmailJaCadastrado,
}

public enum ResultadoDoLogin
{
    Entrou,
    CredenciaisInvalidas,
    Bloqueada,
}

public sealed record ContaAtual(string Nome, string Email, bool EmailConfirmado);
