using JobTracker.Application.Conta;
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
    public const int TentativasAntesDoBloqueio = 5;

    public static readonly TimeSpan DuracaoDoBloqueio = TimeSpan.FromMinutes(15);

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString(ConnectionStringName)));

        services
            .AddIdentity<Usuario, IdentityRole<Guid>>(options =>
            {
                options.User.RequireUniqueEmail = true;

                // Mínimo de 8 caracteres, sem regras de composição.
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredUniqueChars = 1;

                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = TentativasAntesDoBloqueio;
                options.Lockout.DefaultLockoutTimeSpan = DuracaoDoBloqueio;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddUserManager<UsuarioManager>()
            .AddDefaultTokenProviders();

        services.AddScoped<IContaService, ContaService>();

        return services;
    }
}
