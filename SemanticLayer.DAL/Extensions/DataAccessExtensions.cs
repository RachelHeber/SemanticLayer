using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SemanticLayer.DAL.Data;
using SemanticLayer.DAL.Interfaces;
using SemanticLayer.DAL.Services;

namespace SemanticLayer.DAL.Extensions;

public static class DataAccessExtensions
{

    public static IServiceCollection AddDataAccessLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SemanticDb");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'SemanticDb' is not configured.");
        }

        services.AddDbContext<SemanticDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ISchemaReader, SchemaReader>();
        services.AddScoped<IConnectionRepository, ConnectionRepository>();

        return services;
    }
}
