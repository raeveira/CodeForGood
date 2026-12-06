using Application;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString, bool development)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        string schema = development ? "development" : "public";
        NpgsqlConnectionStringBuilder settings = new NpgsqlConnectionStringBuilder(connectionString) { SearchPath = schema };
        services.AddSingleton(new DatabaseSettings(schema, development));
        services.AddSingleton(_ => NpgsqlDataSource.Create(settings.ConnectionString));
        services.AddScoped<IDealRepository, DealRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IRequirementRepository, RequirementRepository>();
        services.AddScoped<IModuleRepository, ModuleRepository>();
        return services;
    }
}
