using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TORServices.Data.Sql.Interfaces;
using WangJengPOS.Infrastructure.Models;
using WangJengPOS.Infrastructure.Repositorys;

namespace WangJengPOS.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddWangJengPOSInfrastructure(
        this IServiceCollection services,
        string? configurationPath = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        configurationPath ??= Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(configurationPath))
        {
            var assemblyDirectory = Path.GetDirectoryName(typeof(InfrastructureServiceCollectionExtensions).Assembly.Location);
            var assemblyConfigurationPath = assemblyDirectory is null
                ? null
                : Path.Combine(assemblyDirectory, "appsettings.json");

            if (assemblyConfigurationPath is null || !File.Exists(assemblyConfigurationPath))
            {
                throw new FileNotFoundException(
                    "WangJengPOS.Infrastructure could not find appsettings.json.",
                    configurationPath);
            }

            configurationPath = assemblyConfigurationPath;
        }

        using var configuration = JsonDocument.Parse(File.ReadAllText(configurationPath));
        if (!configuration.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings) ||
            !connectionStrings.TryGetProperty("WangJengPOSDB", out var connectionStringElement) ||
            string.IsNullOrWhiteSpace(connectionStringElement.GetString()))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:WangJengPOSDB is missing or empty in appsettings.json.");
        }

        var connectionString = connectionStringElement.GetString()!;
        services.AddDbContext<WangJengPOSDBContext>(options => options.UseSqlServer(connectionString));

        var infrastructureAssembly = typeof(InfrastructureServiceCollectionExtensions).Assembly;
        foreach (var repositoryType in infrastructureAssembly.GetTypes().Where(type =>
                     type.IsClass &&
                     !type.IsAbstract &&
                     type.Namespace == typeof(ProductRepository).Namespace &&
                     type.GetInterfaces().Any(contract =>
                         contract.IsGenericType &&
                         contract.GetGenericTypeDefinition() == typeof(IRepository<,>))))
        {
            services.AddScoped(repositoryType);
            foreach (var contract in repositoryType.GetInterfaces().Where(contract =>
                         contract.IsGenericType &&
                         contract.GetGenericTypeDefinition() == typeof(IRepository<,>)))
            {
                services.AddScoped(contract, repositoryType);
            }
        }

        foreach (var serviceType in infrastructureAssembly.GetTypes().Where(type =>
                     type.IsClass &&
                     !type.IsAbstract &&
                     type.Namespace == "WangJengPOS.Infrastructure.Services"))
        {
            services.AddScoped(serviceType);
        }

        return services;
    }
}
