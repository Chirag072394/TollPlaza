using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TollSystem.Infrastructure.Data;
using TollSystem.Infrastructure.Persistence;
using TollSystem.Infrastructure.Repositories;
using TollSystem.Infrastructure.Tenancy;
using TollSystem.Shared.Contracts;
using TollSystem.Shared.Persistence;
using TollSystem.TollManagement.Repositories;

namespace TollSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? "Data Source=tollsystem.db;Cache=Shared";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddSingleton<ITenantProvider, NullTenantProvider>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<ITollLogRepository, TollLogRepository>();
        services.AddScoped<ITollPlazaRepository, TollPlazaRepository>();

        return services;
    }
}
