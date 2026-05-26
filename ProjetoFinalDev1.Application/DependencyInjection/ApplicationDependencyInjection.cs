using Microsoft.Extensions.DependencyInjection;
using ProjetoFinalDev1.Application.Interfaces;
using ProjetoFinalDev1.Application.Services;
using ProjetoFinalDev1.Domain.Interfaces;
using ProjetoFinalDev1.Infrastructure.Repositories;

namespace ProjetoFinalDev1.Application.DependencyInjection;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<RepositoryConfig>();

        services.AddTransient<ITarefaService, TarefaItemService>();

        services.AddTransient(provider =>
        {
            var config = provider.GetRequiredService<RepositoryConfig>();

            return (Func<ITarefaRepository>)(() => new TarefaRepository());
        });

        return services;
    }
}