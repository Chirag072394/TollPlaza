using Microsoft.Extensions.DependencyInjection;
using TollSystem.Api.Tenancy;
using TollSystem.Pricing.Abstraction;
using TollSystem.Pricing.Services;
using TollSystem.Shared.Contracts;
using TollSystem.VehicleDetection.Abstraction;
using TollSystem.VehicleDetection.Services;

namespace TollSystem.Api;

public static class DependencyInjection
{
    /// <summary>
    /// Registers cross-cutting adapters wired at the API composition root (module implementations).
    /// Infrastructure and feature registrations remain explicit in Program.cs.
    /// </summary>
    public static IServiceCollection AddTollSystemApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ITollFeeCalculator, TollFeeCalculator>();
        services.AddScoped<IVehicleDetectionService, ManualVehicleDetectionService>();
        services.AddSingleton<ITenantProvider, PlaceholderTenantProvider>();

        return services;
    }
}
