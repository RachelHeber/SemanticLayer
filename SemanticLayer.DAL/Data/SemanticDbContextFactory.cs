using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SemanticLayer.DAL.Data;

public class SemanticDbContextFactory
    : IDesignTimeDbContextFactory<SemanticDbContext>
{
    public SemanticDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SemanticDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=SemanticLayerDB;Trusted_Connection=True;TrustServerCertificate=True");

        return new SemanticDbContext(optionsBuilder.Options);
    }
}