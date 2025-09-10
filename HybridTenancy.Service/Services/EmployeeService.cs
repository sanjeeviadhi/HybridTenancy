using Dapper;
using HybridTenancy.Application.Models;
using HybridTenancy.Application.Services;
using HybridTenancy.Persistence.Entities;
using HybridTenancy.Service.Mappers;
using HybridTenancy.Service.Multitenancy;

namespace HybridTenancy.Service.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly TenantConnectionFactory _connectionFactory;
        private readonly EmployeeMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(
            TenantConnectionFactory connectionFactory,
            EmployeeMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            ILogger<EmployeeService> logger)
        {
            _connectionFactory = connectionFactory;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        private Guid GetTenantId()
        {
            var tenant = _httpContextAccessor.HttpContext?.Items["TenantInfo"] as TenantInfo;
            if (tenant == null || tenant.TenantId == null)
                throw new InvalidOperationException("TenantInfo missing.");
            return tenant.TenantId.Value;
        }

        public async Task AddEmployeeAsync(EmployeeDto dto)
        {
            var employee = _mapper.ToEntity(dto, GetTenantId());
            var sql = @"INSERT INTO ""Employees"" 
                        (""Id"", ""TenantId"", ""Name"", ""Position"", ""DateOfJoining"", ""Salary"")
                        VALUES (@Id, @TenantId, @Name, @Position, @DateOfJoining, @Salary)";
            using var conn = _connectionFactory.CreateConnection();
            await conn.ExecuteAsync(sql, employee);
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
        {
            var sql = @"SELECT * FROM ""Employees"" WHERE ""TenantId"" = @TenantId";
            using var conn = _connectionFactory.CreateConnection();
            var entities = await conn.QueryAsync<Employee>(sql, new { TenantId = GetTenantId() });
            return entities.Select(_mapper.ToDto);
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(Guid id)
        {
            var sql = @"SELECT * FROM ""Employees"" WHERE ""Id"" = @Id AND ""TenantId"" = @TenantId";
            using var conn = _connectionFactory.CreateConnection();
            var entity = await conn.QuerySingleOrDefaultAsync<Employee>(sql, new { Id = id, TenantId = GetTenantId() });
            return entity == null ? null : _mapper.ToDto(entity);
        }

        public async Task UpdateEmployeeAsync(EmployeeDto dto)
        {
            var employee = _mapper.ToEntity(dto, GetTenantId());
            var sql = @"UPDATE ""Employees"" 
                        SET ""Name"" = @Name, ""Position"" = @Position, 
                            ""DateOfJoining"" = @DateOfJoining, ""Salary"" = @Salary 
                        WHERE ""Id"" = @Id AND ""TenantId"" = @TenantId";
            using var conn = _connectionFactory.CreateConnection();
            await conn.ExecuteAsync(sql, employee);
        }

        public async Task DeleteEmployeeAsync(Guid id)
        {
            var sql = @"DELETE FROM ""Employees"" WHERE ""Id"" = @Id AND ""TenantId"" = @TenantId";
            using var conn = _connectionFactory.CreateConnection();
            await conn.ExecuteAsync(sql, new { Id = id, TenantId = GetTenantId() });
        }
    }
}
