using Brio.Activaciones.Application.Abstractions;
using Brio.Activaciones.Application.Abstractions.Persistence;
using Brio.Activaciones.Infrastructure.Persistence;
using Brio.Activaciones.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Brio.Activaciones.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddDatabaseInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Brio")
            ?? "Data Source=brio.db";

        services.AddDbContext<BrioDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ICampaignRepository, CampaignRepository>();
        services.AddScoped<IProspectRepository, ProspectRepository>();
        services.AddScoped<IRegistrationUnitOfWork, RegistrationUnitOfWork>();
        services.AddSingleton<IClock, SystemClock>();

        return services;
    }
}
