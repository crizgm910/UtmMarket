using Microsoft.Extensions.DependencyInjection;
using UtmMarket.Core.UseCases;

namespace UtmMarket.Application;

/// <summary>
/// Extension block for registering Application Use Case services.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Product Use Cases
        services.AddScoped<IGetAllProductsUseCase, GetAllProductsUseCaseImpl>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCaseImpl>();
        services.AddScoped<ISearchProductsUseCase, SearchProductsUseCaseImpl>();
        services.AddScoped<ICreateProductUseCase, CreateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductStockUseCase, UpdateProductStockUseCaseImpl>();
        services.AddScoped<ILowStockAlertUseCase, LowStockAlertUseCaseImpl>();

        // Sale Use Cases
        services.AddScoped<IFetchAllSalesUseCase, FetchAllSalesUseCaseImpl>();
        services.AddScoped<IFetchSaleByIdUseCase, FetchSaleByIdUseCaseImpl>();
        services.AddScoped<IFetchSalesByFilterUseCase, FetchSalesByFilterUseCaseImpl>();
        services.AddScoped<ICreateSaleUseCase, CreateSaleUseCaseImpl>();
        services.AddScoped<IUpdateSaleStatusUseCase, UpdateSaleStatusUseCaseImpl>();

        // Customer Use Cases
        services.AddScoped<IRegisterCustomerUseCase, RegisterCustomerUseCaseImpl>();
        services.AddScoped<IFindCustomerByEmailUseCase, FindCustomerByEmailUseCaseImpl>();
        services.AddScoped<IFetchAllCustomersUseCase, FetchAllCustomersUseCaseImpl>();

        return services;
    }
}
