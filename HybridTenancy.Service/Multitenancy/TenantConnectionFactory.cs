using System.Data;
using HybridTenancy.Persistence.DbContexts;
using HybridTenancy.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace HybridTenancy.Service.Multitenancy
{
    public class TenantConnectionFactory
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<TenantConnectionFactory> _logger;

        public TenantConnectionFactory(IHttpContextAccessor httpContextAccessor, ILogger<TenantConnectionFactory> logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public IDbConnection CreateConnection()
        {
            try
            {
                var tenant = (TenantInfo)_httpContextAccessor.HttpContext!.Items["TenantInfo"]!;
                _logger.LogInformation("Creating NpgsqlConnection for tenant: {TenantId}", tenant.TenantId);

                var conn = new NpgsqlConnection(tenant.ConnectionString);
                conn.Open();

                _logger.LogInformation("Connection established successfully for tenant: {TenantId}", tenant.TenantId);
                return conn;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create or open connection for tenant.");
                throw;
            }
        }

        public DbContext CreateDbContext()
        {
            try
            {
                var tenant = (TenantInfo)_httpContextAccessor.HttpContext!.Items["TenantInfo"]!;
                _logger.LogInformation("Creating EF DbContext for tenant: {TenantId} (Mode: {Mode})", tenant.TenantId, tenant.Mode);

                if (tenant.Mode == TenantMode.Isolated)
                {
                    var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
                    optionsBuilder.UseNpgsql(tenant.ConnectionString);
                    return new ApplicationDbContext(optionsBuilder.Options);
                }
                else if (tenant.Mode == TenantMode.Shared)
                {
                    var optionsBuilder = new DbContextOptionsBuilder<TenantDbContext>();
                    optionsBuilder.UseNpgsql(tenant.ConnectionString);
                    return new TenantDbContext(optionsBuilder.Options);
                }

                throw new InvalidOperationException($"Unsupported tenant mode: {tenant.Mode}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create DbContext for tenant.");
                throw;
            }
        }
    }
}
