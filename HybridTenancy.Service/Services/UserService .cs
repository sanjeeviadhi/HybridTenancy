using Dapper;
using HybridTenancy.Application.Models;
using HybridTenancy.Application.Services;
using HybridTenancy.Persistence.Entities;
using HybridTenancy.Service.Multitenancy;
using System.Security.Authentication;

namespace HybridTenancy.Service.Services
{
    public class UserService : IUserService
    {
        private readonly TenantConnectionFactory _connectionFactory;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly ILogger<UserService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(
            TenantConnectionFactory connectionFactory,
            IJwtTokenService jwtTokenService,
            ILogger<UserService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _connectionFactory = connectionFactory;
            _jwtTokenService = jwtTokenService;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task RegisterAsync(UserRegisterRequest request)
        {
            try
            {
                var tenant = GetTenantInfo();

                using var conn = _connectionFactory.CreateConnection();
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

                var sql = @"
                    INSERT INTO ""Users"" (""TenantId"", ""Username"", ""Password"", ""Role"")
                    VALUES (@TenantId, @Username, @Password, @Role)";

                var user = new User
                {
                    TenantId = tenant.TenantId!.Value,
                    Username = request.Username,
                    Password = hashedPassword,
                    Role = "User"
                };

                await conn.ExecuteAsync(sql, user);
                _logger.LogInformation("User registered: {Username} for tenant {TenantId}", request.Username, tenant.TenantId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration");
                throw;
            }
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var tenant = GetTenantInfo();

                using var conn = _connectionFactory.CreateConnection();

                var sql = @"SELECT * FROM ""Users"" WHERE ""Username"" = @Username AND ""TenantId"" = @TenantId";

                var user = await conn.QuerySingleOrDefaultAsync<User>(sql, new
                {
                    Username = request.Username,
                    TenantId = tenant.TenantId
                });

                if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                {
                    throw new UnauthorizedAccessException("Invalid username or password.");
                }

                var token = _jwtTokenService.GenerateToken(tenant);

                _logger.LogInformation("Login successful for user {Username} in tenant {TenantId}", user.Username, tenant.TenantId);

                return new LoginResponse
                {
                    Token = token,
                    Username = user.Username
                };
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed.");
                throw new AuthenticationException("Login error occurred.");
            }
        }

        private TenantInfo GetTenantInfo()
        {
            var tenant = _httpContextAccessor.HttpContext?.Items["TenantInfo"] as TenantInfo;
            if (tenant == null || tenant.TenantId == null)
                throw new InvalidOperationException("TenantInfo is missing in HttpContext.");
            return tenant;
        }
    }
}
