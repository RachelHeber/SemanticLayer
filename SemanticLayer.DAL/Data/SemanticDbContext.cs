using Microsoft.EntityFrameworkCore;
using SemanticLayer.DAL.Entities;

namespace SemanticLayer.DAL.Data
{
    public class SemanticDbContext : DbContext
    {
        public SemanticDbContext(DbContextOptions<SemanticDbContext> options) : base(options)
        {
        }

        public DbSet<Connection> Connections { get; set; } = null!;
        public DbSet<SemanticTable> SemanticTables { get; set; } = null!;
        public DbSet<SemanticColumn> SemanticColumns { get; set; } = null!;
        public DbSet<SemanticProperty> SemanticProperties { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("semantic");

            base.OnModelCreating(modelBuilder);

            // Connection
            modelBuilder.Entity<Connection>(b =>
            {
                b.ToTable("Connections");
                b.HasKey(x => x.Id);
                b.Property(x => x.Name).IsRequired().HasMaxLength(200);
                b.Property(x => x.ConnectionStringReference).HasMaxLength(500);
                b.Property(x => x.CreatedAt).IsRequired();
                b.Property(x => x.ModifiedAt).IsRequired();

                b.HasMany(x => x.SemanticTables)
                 .WithOne(t => t.Connection)
                 .HasForeignKey(t => t.ConnectionId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // SemanticTable
            modelBuilder.Entity<SemanticTable>(b =>
            {
                b.ToTable("SemanticTables");
                b.HasKey(x => x.Id);

                b.Property(x => x.Schema).IsRequired().HasMaxLength(128);
                b.Property(x => x.TableName).IsRequired().HasMaxLength(256);

                b.Property(x => x.BusinessName).HasMaxLength(256);
                b.Property(x => x.Description).HasMaxLength(2000);
                b.Property(x => x.Category).HasMaxLength(200);
                b.Property(x => x.Visible).IsRequired();
                b.Property(x => x.CreatedAt).IsRequired();
                b.Property(x => x.ModifiedAt).IsRequired();

                b.HasIndex(x => new { x.ConnectionId, x.Schema, x.TableName }).IsUnique();

                b.HasMany(x => x.Columns)
                 .WithOne(c => c.SemanticTable)
                 .HasForeignKey(c => c.SemanticTableId)
                 .OnDelete(DeleteBehavior.Cascade);

                b.HasMany(x => x.Properties)
                 .WithOne()
                 .HasForeignKey(p => p.EntityId)
                 .HasPrincipalKey(x => x.Id);
            });

            // SemanticColumn
            modelBuilder.Entity<SemanticColumn>(b =>
            {
                b.ToTable("SemanticColumns");
                b.HasKey(x => x.Id);

                b.Property(x => x.ColumnName).IsRequired().HasMaxLength(256);
                b.Property(x => x.BusinessName).HasMaxLength(256);
                b.Property(x => x.Description).HasMaxLength(2000);
                b.Property(x => x.DataTypeHint).HasMaxLength(200);
                b.Property(x => x.Ordinal).IsRequired();
                b.Property(x => x.Visible).IsRequired();
                b.Property(x => x.CreatedAt).IsRequired();
                b.Property(x => x.ModifiedAt).IsRequired();

                b.HasIndex(x => new { x.SemanticTableId, x.ColumnName }).IsUnique();
            });

            // SemanticProperty
            modelBuilder.Entity<SemanticProperty>(b =>
            {
                b.ToTable("SemanticProperties");
                b.HasKey(x => x.Id);

                b.Property(x => x.EntityType).IsRequired().HasMaxLength(200);
                b.Property(x => x.EntityId).IsRequired();
                b.Property(x => x.PropertyName).IsRequired().HasMaxLength(200);
                b.Property(x => x.PropertyValue).HasMaxLength(2000);

                b.HasIndex(x => new { x.EntityType, x.EntityId, x.PropertyName });
            });
        }
    }
}
