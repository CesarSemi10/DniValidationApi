using DniValidation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DniValidation.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<ApiClient> ApiClients { get; set; }
        public DbSet<DniQueryLog> DniQueryLogs { get; set; }
        public DbSet<DniCacheEntry> DniCacheEntries { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // DniCacheEntry: índice único en Dni para búsquedas rápidas
            modelBuilder.Entity<DniCacheEntry>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Dni).IsUnique();
                entity.Property(e => e.Dni).HasMaxLength(8).IsRequired();
                entity.Property(e => e.Nombres).HasMaxLength(200);
                entity.Property(e => e.ApellidoPaterno).HasMaxLength(200);
                entity.Property(e => e.ApellidoMaterno).HasMaxLength(200);
                entity.Property(e => e.NombreCompleto).HasMaxLength(500);
            });

            // ApiClient
            modelBuilder.Entity<ApiClient>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityColumn();
                entity.HasIndex(e => e.ApiKey).IsUnique();
                entity.Property(e => e.ApiKey).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Name).HasMaxLength(100);
                entity.Property(e => e.Plan).HasMaxLength(50);
                entity.Property(e => e.RequestsCount).HasDefaultValue(0);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            });

            // DniQueryLog
            modelBuilder.Entity<DniQueryLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Dni).HasMaxLength(8).IsRequired();
                entity.HasIndex(e => e.ClientId);
                entity.HasOne<ApiClient>()
                    .WithMany()
                    .HasForeignKey(e => e.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
