using JobTracker.Application.Conta;
using JobTracker.Application.Sistema;
using JobTracker.Infrastructure.Identidade;
using JobTracker.Infrastructure.Persistencia;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace JobTracker.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "JobTracker";

    private const int MaximoDeRetentativasDoBanco = 7;
    private static readonly TimeSpan EsperaMaximaEntreRetentativas = TimeSpan.FromSeconds(30);

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();

        // O banco do plano gratuito pausa sem uso e leva cerca de um minuto para retomar (erro 40613).
        // Falhas transitórias são retentadas com espera exponencial limitada a 30 s:
        // 0 + 1 + 3 + 7 + 15 + 30 + 30 s ≈ 86 s de espera em 7 retentativas.
        var maximoDeRetentativas = configuration.GetValue("Banco:MaximoDeRetentativas", MaximoDeRetentativasDoBanco);
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString(ConnectionStringName),
                sql => sql.EnableRetryOnFailure(maximoDeRetentativas, EsperaMaximaEntreRetentativas, errorNumbersToAdd: null)));

        services
            .AddIdentity<Usuario, IdentityRole<Guid>>(options =>
            {
                options.User.RequireUniqueEmail = true;

                // O nome de usuário é o próprio e-mail, já validado pela Application;
                // sem restringir caracteres, e-mails como o'neil@ ou joão@ também cadastram.
                options.User.AllowedUserNameCharacters = string.Empty;

                // Mínimo de 8 caracteres, sem regras de composição.
                options.Password.RequiredLength = RegrasDaConta.TamanhoMinimoDaSenha;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredUniqueChars = 1;

                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = RegrasDaConta.TentativasAntesDoBloqueio;
                options.Lockout.DefaultLockoutTimeSpan = RegrasDaConta.DuracaoDoBloqueio;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddUserManager<UsuarioManager>()
            .AddDefaultTokenProviders();

        services.AddScoped<IContaService, ContaService>();
        services.AddScoped<IDisponibilidadeDoBanco, DisponibilidadeDoBanco>();

        return services;
    }
}
