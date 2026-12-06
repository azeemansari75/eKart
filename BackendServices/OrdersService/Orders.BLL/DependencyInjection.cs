using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Orders.BLL.HttpClientHelper;
using Orders.BLL.Mappers;
using Orders.BLL.ServiceContracts;
using Orders.BLL.Services;
using Orders.BLL.Validators;

namespace Orders.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IOrderService, OrderService>();

        // Register HttpClient for UsersService
        services.AddHttpClient<UsersServiceClient>(client =>
        {
            client.BaseAddress = new Uri("https://localhost:7000");
        });

        services.AddValidatorsFromAssemblyContaining<OrderAddRequestValidator>();

        services.AddAutoMapper(
            typeof(OrderAddRequestToOrderMappingProfile).Assembly);

        return services;
    }
}