using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using HybridTenancy.Persistence.DbContexts;
using HybridTenancy.Application.Services;
using HybridTenancy.Shared.Enums;

namespace Persistence.Services
{
    public class EfCoreTenantMigrator : ITenantMigrator
    {
        private readonly TenantDbContext _sharedDbContext;
        private readonly ILogger<EfCoreTenantMigrator> _logger;

        public EfCoreTenantMigrator(
            TenantDbContext sharedDbContext,
            ILogger<EfCoreTenantMigrator> logger)
        {
            _sharedDbContext = sharedDbContext;
            _logger = logger;
        }

        /// <summary>
        /// Applies migrations for a given tenant (isolated or shared).
        /// </summary>
        public async Task ApplyMigrationsAsync(TenantInfo tenant)
        {
            try
            {
                if (tenant.Mode == TenantMode.Isolated)
                {
                    var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
                    optionsBuilder.UseNpgsql(
                        tenant.ConnectionString,
                        x => x.MigrationsAssembly("HybridTenancy.Persistence"));

                    using var isolatedContext = new ApplicationDbContext(optionsBuilder.Options);
                    await isolatedContext.Database.MigrateAsync();

                    _logger.LogInformation(" Isolated tenant migrated: {TenantId}", tenant.TenantId);
                }
                else if (tenant.Mode == TenantMode.Shared)
                {
                    await _sharedDbContext.Database.MigrateAsync();
                    _logger.LogInformation(" Shared DB migration completed for tenant {TenantId}", tenant.TenantId);
                }
                else
                {
                    _logger.LogWarning(" Unknown tenant mode for {TenantId}", tenant.TenantId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " Migration failed for tenant {TenantId}", tenant.TenantId);
                throw;
            }
        }

        /// <summary>
        /// Applies migrations to the global shared DB only.
        /// </summary>
        //public async Task ApplyMigrationsToSharedAsync()
        //{
        //    try
        //    {
        //        await _sharedDbContext.Database.MigrateAsync();
        //        _logger.LogInformation(" Shared DB migrations applied successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, " Failed to migrate shared DB");
        //        throw;
        //    }
        //}
    }
}
