using JobTracker.Application.Conta;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace JobTracker.Infrastructure.Identidade;

internal sealed class ContaService(
    UsuarioManager usuarios,
    SignInManager<Usuario> signIn,
    IHttpContextAccessor httpContextAccessor) : IContaService
{
    public async Task<Guid?> CadastrarEEntrarAsync(string nome, string email, string senha, CancellationToken cancellationToken)
    {
        var usuario = new Usuario { Nome = nome, UserName = email, Email = email };
        var resultado = await usuarios.CreateAsync(usuario, senha);

        if (!resultado.Succeeded)
        {
            if (resultado.Errors.Any(e => e.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName)))
            {
                return null;
            }

            // A validação da Application já cobre senha e e-mail; qualquer outro erro é inesperado.
            throw new InvalidOperationException(
                $"Falha inesperada ao criar a conta: {string.Join(", ", resultado.Errors.Select(e => e.Code))}");
        }

        await signIn.SignInAsync(usuario, isPersistent: true);
        return usuario.Id;
    }

    public async Task<ResultadoDoLogin> EntrarAsync(string email, string senha, CancellationToken cancellationToken)
    {
        var usuario = await usuarios.FindByEmailAsync(email);
        if (usuario is null)
        {
            return ResultadoDoLogin.CredenciaisInvalidas;
        }

        var resultado = await signIn.PasswordSignInAsync(usuario, senha, isPersistent: true, lockoutOnFailure: true);
        return resultado switch
        {
            { Succeeded: true } => ResultadoDoLogin.Entrou,
            { IsLockedOut: true } => ResultadoDoLogin.Bloqueada,
            _ => ResultadoDoLogin.CredenciaisInvalidas,
        };
    }

    public Task SairAsync(CancellationToken cancellationToken) => signIn.SignOutAsync();

    public async Task<ContaAtual?> ObterContaAtualAsync(CancellationToken cancellationToken)
    {
        var principal = httpContextAccessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var usuario = await usuarios.GetUserAsync(principal);
        return usuario is null ? null : new ContaAtual(usuario.Id, usuario.Nome, usuario.Email!, usuario.EmailConfirmed);
    }

    public async Task<LinkPorEmailPendente> GerarConfirmacaoDeEmailAsync(Guid usuarioId, CancellationToken cancellationToken)
    {
        var usuario = await usuarios.FindByIdAsync(usuarioId.ToString())
            ?? throw new InvalidOperationException($"Conta {usuarioId} não encontrada.");
        var token = await usuarios.GenerateEmailConfirmationTokenAsync(usuario);
        return new LinkPorEmailPendente(usuario.Id, usuario.Nome, usuario.Email!, token);
    }

    public async Task<bool> ConfirmarEmailAsync(Guid usuarioId, string token, CancellationToken cancellationToken)
    {
        var usuario = await usuarios.FindByIdAsync(usuarioId.ToString());
        return usuario is not null && (await usuarios.ConfirmEmailAsync(usuario, token)).Succeeded;
    }

    public async Task<LinkPorEmailPendente?> GerarRecuperacaoDeSenhaAsync(string email, CancellationToken cancellationToken)
    {
        var usuario = await usuarios.FindByEmailAsync(email);
        if (usuario is null || !usuario.EmailConfirmed)
        {
            return null;
        }

        var token = await usuarios.GeneratePasswordResetTokenAsync(usuario);
        return new LinkPorEmailPendente(usuario.Id, usuario.Nome, usuario.Email!, token);
    }

    public async Task<bool> RedefinirSenhaEEntrarAsync(Guid usuarioId, string token, string novaSenha, CancellationToken cancellationToken)
    {
        var usuario = await usuarios.FindByIdAsync(usuarioId.ToString());
        if (usuario is null)
        {
            return false;
        }

        // Troca a senha e o carimbo de segurança: o token deixa de valer (uso único) e as sessões
        // abertas em outros navegadores são recusadas na próxima validação do carimbo.
        var resultado = await usuarios.ResetPasswordAsync(usuario, token, novaSenha);
        if (!resultado.Succeeded)
        {
            if (resultado.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.InvalidToken)))
            {
                return false;
            }

            // A validação da Application já cobre a senha; qualquer outro erro é inesperado.
            throw new InvalidOperationException(
                $"Falha inesperada ao redefinir a senha: {string.Join(", ", resultado.Errors.Select(e => e.Code))}");
        }

        // Quem provou ter acesso ao e-mail não precisa esperar o fim de um bloqueio por tentativas.
        await usuarios.SetLockoutEndDateAsync(usuario, null);
        await usuarios.ResetAccessFailedCountAsync(usuario);

        await signIn.SignInAsync(usuario, isPersistent: true);
        return true;
    }
}
