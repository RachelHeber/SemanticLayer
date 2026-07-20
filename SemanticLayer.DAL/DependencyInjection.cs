using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SemanticLayer.DAL.Data;

namespace SemanticLayer.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccessLayer(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("SemanticDb");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string 'SemanticDb' is not configured.");
            }

            services.AddDbContext<SemanticDbContext>(options => options.UseSqlServer(connectionString));
            return services;
        }
    }
}
