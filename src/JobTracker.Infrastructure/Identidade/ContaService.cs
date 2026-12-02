using JobTracker.Application.Conta;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace JobTracker.Infrastructure.Identidade;

internal sealed class ContaService(
    UsuarioManager usuarios,
    SignInManager<Usuario> signIn,
    IHttpContextAccessor httpContextAccessor) : IContaService
{
    public async Task<ResultadoDoCadastro> CadastrarEEntrarAsync(string nome, string email, string senha, CancellationToken cancellationToken)
    {
        var usuario = new Usuario { Nome = nome, UserName = email, Email = email };
        var resultado = await usuarios.CreateAsync(usuario, senha);

        if (!resultado.Succeeded)
        {
            if (resultado.Errors.Any(e => e.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName)))
            {
                return ResultadoDoCadastro.EmailJaCadastrado;
            }

            // A validação da Application já cobre senha e e-mail; qualquer outro erro é inesperado.
            throw new InvalidOperationException(
                $"Falha inesperada ao criar a conta: {string.Join(", ", resultado.Errors.Select(e => e.Code))}");
        }

        await signIn.SignInAsync(usuario, isPersistent: true);
        return ResultadoDoCadastro.Cadastrada;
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
        return usuario is null ? null : new ContaAtual(usuario.Nome, usuario.Email!, usuario.EmailConfirmed);
    }
}
