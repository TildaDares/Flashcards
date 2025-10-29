using System.Data;
using Flashcards.DataSource;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace TeamPulseConsole.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCustomServices(this IServiceCollection services)
    {
        return services;
    }
    
    public static IServiceCollection AddDatabase(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton(provider =>
        {
            var logger = provider.GetRequiredService<ILogger<SqlServerConnectionFactory>>();
            return new SqlServerConnectionFactory(logger, connectionString);
        });
        
        services.AddScoped<IDbConnection>(provider =>
        {
            var factory = provider.GetRequiredService<SqlServerConnectionFactory>();
            return factory.CreateConnection();
        });

        return services;
    }
}