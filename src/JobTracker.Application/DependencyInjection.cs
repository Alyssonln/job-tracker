using System.Reflection;
using JobTracker.Application.Abstractions;
using JobTracker.Application.Conta;
using Microsoft.Extensions.DependencyInjection;

namespace JobTracker.Application;

public static class DependencyInjection
{
    private static readonly Type[] ScannedInterfaces = [typeof(ICommandHandler<,>), typeof(IQueryHandler<,>), typeof(IValidator<>)];

    /// <summary>
    /// Registra todos os handlers e validadores de casos de uso desta camada e aplica os decorators transversais.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddHandlersFrom(typeof(DependencyInjection).Assembly);
        services.AddScoped<EnvioDaConfirmacaoDeEmail>();
        services.AddScoped<EnvioDaRecuperacaoDeSenha>();

        // O último decorator registrado é o mais externo: logging envolve a validação.
        services.Decorate(typeof(ICommandHandler<,>), typeof(ValidationCommandHandlerDecorator<,>));
        services.Decorate(typeof(ICommandHandler<,>), typeof(LoggingCommandHandlerDecorator<,>));
        services.Decorate(typeof(IQueryHandler<,>), typeof(LoggingQueryHandlerDecorator<,>));

        return services;
    }

    internal static IServiceCollection AddHandlersFrom(this IServiceCollection services, Assembly assembly)
    {
        var handlers = assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false });

        foreach (var implementation in handlers)
        {
            foreach (var service in implementation.GetInterfaces().Where(IsScannedInterface))
            {
                services.AddScoped(service, implementation);
            }
        }

        return services;
    }

    /// <summary>
    /// Envolve cada handler fechado já registrado de <paramref name="openInterface"/> com
    /// <paramref name="openDecorator"/>, que recebe o handler original pelo construtor.
    /// </summary>
    internal static IServiceCollection Decorate(this IServiceCollection services, Type openInterface, Type openDecorator)
    {
        for (var i = 0; i < services.Count; i++)
        {
            var descriptor = services[i];
            if (!descriptor.ServiceType.IsGenericType || descriptor.ServiceType.GetGenericTypeDefinition() != openInterface)
            {
                continue;
            }

            var decoratorType = openDecorator.MakeGenericType(descriptor.ServiceType.GetGenericArguments());
            services[i] = ServiceDescriptor.Describe(
                descriptor.ServiceType,
                sp => ActivatorUtilities.CreateInstance(sp, decoratorType, CreateInner(sp, descriptor)),
                descriptor.Lifetime);
        }

        return services;
    }

    private static object CreateInner(IServiceProvider sp, ServiceDescriptor descriptor) =>
        descriptor switch
        {
            { ImplementationInstance: { } instance } => instance,
            { ImplementationFactory: { } factory } => factory(sp),
            { ImplementationType: { } type } => ActivatorUtilities.CreateInstance(sp, type),
            _ => throw new InvalidOperationException($"Registro sem implementação para {descriptor.ServiceType}."),
        };

    private static bool IsScannedInterface(Type type) =>
        type.IsGenericType && ScannedInterfaces.Contains(type.GetGenericTypeDefinition());
}
