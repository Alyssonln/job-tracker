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
    Task<LinkPorEmailPendente> GerarConfirmacaoDeEmailAsync(Guid usuarioId, CancellationToken cancellationToken);

    /// <summary>Marca o e-mail como confirmado; false se a conta não existe ou o token é inválido ou expirou.</summary>
    Task<bool> ConfirmarEmailAsync(Guid usuarioId, string token, CancellationToken cancellationToken);

    /// <summary>
    /// Gera um token de redefinição de senha, válido por <see cref="RegrasDaConta.ValidadeDosLinksPorEmail"/>
    /// e de uso único. Null se não houver conta com este e-mail ou se o e-mail não estiver confirmado.
    /// </summary>
    Task<LinkPorEmailPendente?> GerarRecuperacaoDeSenhaAsync(string email, CancellationToken cancellationToken);

    /// <summary>
    /// Troca a senha, desbloqueia o login, encerra as outras sessões e abre a sessão neste navegador.
    /// False se a conta não existe ou o token é inválido, expirou ou já foi usado.
    /// </summary>
    Task<bool> RedefinirSenhaEEntrarAsync(Guid usuarioId, string token, string novaSenha, CancellationToken cancellationToken);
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

/// <summary>Dados para montar um link enviado ao e-mail da conta (confirmação, recuperação de senha).</summary>
public sealed record LinkPorEmailPendente(Guid UsuarioId, string Nome, string Email, string Token);
