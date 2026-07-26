using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SemanticLayer.BL.Interfaces;
using SemanticLayer.BL.Services;
using SemanticLayer.DAL.Extensions;

namespace SemanticLayer.BL.Extensions;

public static class BusinessExtensions
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        // Ensure DAL registrations are added first
        services.AddDataAccessLayer(configuration);

        // Register business services
        services.AddScoped<ISchemaService, SchemaService>();
        services.AddScoped<IConnectionService, ConnectionService>();
        services.AddScoped<ISemanticService, SemanticService>();
        return services;
    }
}
