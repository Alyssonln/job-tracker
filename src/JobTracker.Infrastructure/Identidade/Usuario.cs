using Microsoft.AspNetCore.Identity;

namespace JobTracker.Infrastructure.Identidade;

/// <summary>Conta de acesso da pessoa usuária (ASP.NET Core Identity).</summary>
public sealed class Usuario : IdentityUser<Guid>
{
    /// <summary>Nome de exibição, obrigatório no cadastro.</summary>
    public required string Nome { get; set; }
}
