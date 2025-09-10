using HybridTenancy.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace HybridTenancy.Persistence.DbContexts
{
    public class TenantInfoDbContext : DbContext
    {
        public TenantInfoDbContext(DbContextOptions<TenantInfoDbContext> options)
            : base(options) { }

        public DbSet<TenantInfo> Tenants { get; set; }   // ✅ Table is "Tenants"

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TenantInfo>(entity =>
            {
                entity.ToTable("Tenants");             // ✅ matches your DB
                entity.HasKey(e => e.TenantId);        // ✅ explicit PK
                entity.Property(e => e.TenantId)
                      .ValueGeneratedNever();          // ✅ UUID provided by app/DB

                entity.Property(e => e.Identifier).IsRequired();
                entity.Property(e => e.ConnectionString).IsRequired();
                entity.Property(e => e.Mode).IsRequired();
                entity.Property(e => e.CreatedOn).IsRequired();
            });
        }
    }
}
