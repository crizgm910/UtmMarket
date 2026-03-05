using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UtmMarket.Infrastructure.Data;
using UtmMarket.Core.Repositories;
using UtmMarket.Infrastructure.Repositories;

namespace UtmMarket.Infrastructure;

/// <summary>
/// Extension block for registering infrastructure services.
/// Utilizes C# 14 extension syntax for cleaner service registration.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IProductRepository, ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, SaleRepositoryImpl>();
        services.AddScoped<ICustomerRepository, CustomerRepositoryImpl>();

        return services;
    }
}
