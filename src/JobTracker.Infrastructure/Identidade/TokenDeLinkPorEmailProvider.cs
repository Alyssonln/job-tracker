using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace JobTracker.Infrastructure.Identidade;

/// <summary>
/// Provedor dos tokens dos links enviados por e-mail. Mesmas garantias do
/// <see cref="DataProtectorTokenProvider{TUser}"/> padrão — protegido pelo Data Protection e ligado
/// à conta, à finalidade e ao carimbo de segurança —, mas a validade é medida pelo
/// <see cref="TimeProvider"/> injetado (o provedor padrão lê o relógio do sistema diretamente).
/// </summary>
public sealed class TokenDeLinkPorEmailProvider(
    IDataProtectionProvider dataProtectionProvider,
    IOptions<DataProtectionTokenProviderOptions> options,
    TimeProvider timeProvider)
    : IUserTwoFactorTokenProvider<Usuario>
{
    private readonly IDataProtector _protector = dataProtectionProvider.CreateProtector("JobTracker.TokenDeLinkPorEmail");

    public async Task<string> GenerateAsync(string purpose, UserManager<Usuario> manager, Usuario user)
    {
        ArgumentNullException.ThrowIfNull(manager);
        ArgumentNullException.ThrowIfNull(user);

        using var conteudo = new MemoryStream();
        await using (var escritor = new BinaryWriter(conteudo))
        {
            escritor.Write(timeProvider.GetUtcNow().UtcTicks);
            escritor.Write(await manager.GetUserIdAsync(user));
            escritor.Write(purpose ?? string.Empty);
            escritor.Write(await CarimboDeSegurancaAsync(manager, user));
        }

        return Convert.ToBase64String(_protector.Protect(conteudo.ToArray()));
    }

    public async Task<bool> ValidateAsync(string purpose, string token, UserManager<Usuario> manager, Usuario user)
    {
        ArgumentNullException.ThrowIfNull(manager);
        ArgumentNullException.ThrowIfNull(user);

        try
        {
            var conteudo = _protector.Unprotect(Convert.FromBase64String(token));
            using var leitor = new BinaryReader(new MemoryStream(conteudo));

            var criadoEm = new DateTimeOffset(leitor.ReadInt64(), TimeSpan.Zero);
            if (criadoEm + options.Value.TokenLifespan < timeProvider.GetUtcNow())
            {
                return false;
            }

            return leitor.ReadString() == await manager.GetUserIdAsync(user)
                && leitor.ReadString() == (purpose ?? string.Empty)
                && leitor.ReadString() == await CarimboDeSegurancaAsync(manager, user)
                && leitor.PeekChar() == -1;
        }
        catch (Exception erro) when (erro is FormatException or System.Security.Cryptography.CryptographicException or EndOfStreamException or IOException)
        {
            // Token adulterado, truncado ou protegido com outra chave.
            return false;
        }
    }

    /// <summary>Não serve como segundo fator de login, só para links enviados por e-mail.</summary>
    public Task<bool> CanGenerateTwoFactorTokenAsync(UserManager<Usuario> manager, Usuario user) => Task.FromResult(false);

    private static async Task<string> CarimboDeSegurancaAsync(UserManager<Usuario> manager, Usuario user) =>
        manager.SupportsUserSecurityStamp
            ? await manager.GetSecurityStampAsync(user) ?? string.Empty
            : string.Empty;
}
