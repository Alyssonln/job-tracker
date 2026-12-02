namespace JobTracker.Application.Conta;

/// <summary>
/// Porta para o armazenamento de contas e a sessão da pessoa (implementada com
/// ASP.NET Core Identity na Infrastructure).
/// </summary>
public interface IContaService
{
    /// <summary>Cria a conta e já abre a sessão. Devolve o Id da conta, ou null se o e-mail já está cadastrado.</summary>
    Task<Guid?> CadastrarEEntrarAsync(string nome, string email, string senha, CancellationToken cancellationToken);

    Task<ResultadoDoLogin> EntrarAsync(string email, string senha, CancellationToken cancellationToken);

    Task SairAsync(CancellationToken cancellationToken);

    /// <summary>Conta da sessão atual, ou null se não houver sessão.</summary>
    Task<ContaAtual?> ObterContaAtualAsync(CancellationToken cancellationToken);

    /// <summary>Gera um token de confirmação do e-mail da conta, válido por <see cref="RegrasDaConta.ValidadeDosLinksPorEmail"/>.</summary>
    Task<ConfirmacaoDeEmailPendente> GerarConfirmacaoDeEmailAsync(Guid usuarioId, CancellationToken cancellationToken);

    /// <summary>Marca o e-mail como confirmado; false se a conta não existe ou o token é inválido ou expirou.</summary>
    Task<bool> ConfirmarEmailAsync(Guid usuarioId, string token, CancellationToken cancellationToken);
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

public sealed record ContaAtual(Guid Id, string Nome, string Email, bool EmailConfirmado);

public sealed record ConfirmacaoDeEmailPendente(Guid UsuarioId, string Nome, string Email, string Token);
