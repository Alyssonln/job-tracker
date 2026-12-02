using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JobTracker.Infrastructure.Identidade;

/// <summary>
/// UserManager cujo bloqueio por tentativas usa o <see cref="TimeProvider"/> injetado
/// (o UserManager padrão lê o relógio do sistema diretamente).
/// </summary>
public sealed class UsuarioManager(
    IUserStore<Usuario> store,
    IOptions<IdentityOptions> optionsAccessor,
    IPasswordHasher<Usuario> passwordHasher,
    IEnumerable<IUserValidator<Usuario>> userValidators,
    IEnumerable<IPasswordValidator<Usuario>> passwordValidators,
    ILookupNormalizer keyNormalizer,
    IdentityErrorDescriber errors,
    IServiceProvider services,
    ILogger<UserManager<Usuario>> logger,
    TimeProvider timeProvider)
    : UserManager<Usuario>(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
{
    public override async Task<bool> IsLockedOutAsync(Usuario user)
    {
        ArgumentNullException.ThrowIfNull(user);
        if (!SupportsUserLockout || !await GetLockoutEnabledAsync(user))
        {
            return false;
        }

        var lockoutEnd = await LockoutStore.GetLockoutEndDateAsync(user, CancellationToken);
        return lockoutEnd >= timeProvider.GetUtcNow();
    }

    public override async Task<IdentityResult> AccessFailedAsync(Usuario user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var count = await LockoutStore.IncrementAccessFailedCountAsync(user, CancellationToken);
        if (count >= Options.Lockout.MaxFailedAccessAttempts)
        {
            await LockoutStore.SetLockoutEndDateAsync(user, timeProvider.GetUtcNow().Add(Options.Lockout.DefaultLockoutTimeSpan), CancellationToken);
            await LockoutStore.ResetAccessFailedCountAsync(user, CancellationToken);
        }

        return await UpdateUserAsync(user);
    }

    private IUserLockoutStore<Usuario> LockoutStore =>
        Store as IUserLockoutStore<Usuario> ?? throw new NotSupportedException("O armazenamento de usuários não suporta bloqueio.");
}
