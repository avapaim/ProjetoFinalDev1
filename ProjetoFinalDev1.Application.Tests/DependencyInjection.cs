using Microsoft.Extensions.DependencyInjection;
using ProjetoFinalDev1.Application.DependencyInjection;

namespace ProjetoFinalDev1.Application.Tests;

public static class DependencyInjection
{
    public static IServiceCollection ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddApplicationServices();

        return services;
    }

    public static ServiceProvider BuildServiceProvider(IServiceCollection services)
    {
        return services.BuildServiceProvider();
    }
}