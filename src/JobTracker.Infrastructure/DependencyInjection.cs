using Azure.Communication.Email;
using Azure.Identity;
using JobTracker.Application.Conta;
using JobTracker.Application.Email;
using JobTracker.Application.Sistema;
using JobTracker.Infrastructure.Email;
using JobTracker.Infrastructure.Identidade;
using JobTracker.Infrastructure.Persistencia;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace JobTracker.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "JobTracker";

    private const int MaximoDeRetentativasDoBanco = 7;
    private static readonly TimeSpan EsperaMaximaEntreRetentativas = TimeSpan.FromSeconds(30);

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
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
            .AddDefaultTokenProviders()
            .AddTokenProvider<TokenDeLinkPorEmailProvider>(TokenOptions.DefaultProvider);

        // Links enviados por e-mail (confirmação, recuperação, troca de e-mail) valem por 1 hora.
        services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = RegrasDaConta.ValidadeDosLinksPorEmail);

        services.AddScoped<IContaService, ContaService>();
        services.AddScoped<IDisponibilidadeDoBanco, DisponibilidadeDoBanco>();
        services.AddEnvioDeEmail(configuration, environment);

        return services;
    }

    /// <summary>
    /// Email:Provedor escolhe o adaptador: "EmMemoria" (desenvolvimento e testes, nada é enviado)
    /// ou "AzureCommunicationServices" (produção, com Email:Endpoint e Email:Remetente).
    /// </summary>
    private static void AddEnvioDeEmail(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var email = configuration.GetSection("Email");
        switch (email["Provedor"])
        {
            case "EmMemoria" when environment.IsProduction():
                // O adaptador em memória escreve destinatário e link no log: nunca em produção.
                throw new InvalidOperationException("Email:Provedor \"EmMemoria\" não é permitido em produção.");

            case "EmMemoria":
                services.AddSingleton<EmailEmMemoria>();
                services.AddSingleton<IEnvioDeEmail>(sp => sp.GetRequiredService<EmailEmMemoria>());
                break;

            case "AzureCommunicationServices":
                var endpoint = Uri.TryCreate(email["Endpoint"], UriKind.Absolute, out var uri)
                    ? uri
                    : throw new InvalidOperationException("Configure Email:Endpoint com o endereço do Azure Communication Services.");
                var remetente = !string.IsNullOrWhiteSpace(email["Remetente"])
                    ? email["Remetente"]!
                    : throw new InvalidOperationException("Configure Email:Remetente com o endereço do domínio de e-mail do Azure.");

                var cliente = new EmailClient(endpoint, new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned));
                services.AddSingleton<IEnvioDeEmail>(new EmailPeloAzure(cliente, remetente));
                break;

            default:
                throw new InvalidOperationException("Configure Email:Provedor como \"EmMemoria\" ou \"AzureCommunicationServices\".");
        }
    }
}
