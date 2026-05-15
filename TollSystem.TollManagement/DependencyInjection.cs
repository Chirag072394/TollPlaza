using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TollSystem.TollManagement.Abstraction;
using TollSystem.TollManagement.Services;

namespace TollSystem.TollManagement;

public static class DependencyInjection
{
    public static IServiceCollection AddTollManagement(this IServiceCollection services)
    {
        services.AddScoped<ITollLogService, TollLogService>();
        services.AddValidatorsFromAssemblyContaining<TollLogService>();
        return services;
    }
}
