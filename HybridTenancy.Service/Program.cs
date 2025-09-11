using HybridTenancy.Application.Services;
using HybridTenancy.Service.Helpers;
using HybridTenancy.Service.Middleware;
using HybridTenancy.Service.Multitenancy;
using HybridTenancy.Service.Services;
using HybridTenancy.Persistence.DbContexts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;
using HybridTenancy.Shared.Enums;
using HybridTenancy.Service.Mappers;
using Persistence.Services;

var builder = WebApplication.CreateBuilder(args);

// 1️ Serilog Logging
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();
builder.Host.UseSerilog();

// 2️ JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtIssuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey!))
        };
    });

// 3️ Swagger Setup
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Hybrid Tenancy API", Version = "v1" });
    c.EnableAnnotations();
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Enter JWT Bearer token:",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// 4️ Connection Strings
var sharedConnection = builder.Configuration.GetConnectionString("SharedConnection");
var tenantInfoConnection = builder.Configuration.GetConnectionString("TenantConnection");

// 5️ DbContexts
builder.Services.AddDbContext<TenantDbContext>(options =>
    options.UseNpgsql(sharedConnection, x => x.MigrationsAssembly("HybridTenancy.Persistence")));

builder.Services.AddDbContext<TenantInfoDbContext>(options =>
    options.UseNpgsql(tenantInfoConnection, x => x.MigrationsAssembly("HybridTenancy.Persistence")));

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
{
    options.UseNpgsql("DummyConnection", x => x.MigrationsAssembly("HybridTenancy.Persistence"));
});

// 6️ Core Services
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<ITenantMigrator, EfCoreTenantMigrator>();
builder.Services.AddScoped<TenantConnectionFactory>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddSingleton<EmployeeMapper>();

var app = builder.Build();

// ✅ Apply Migrations Automatically on Startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        // Migrate Shared DbContexts
        var tenantDbContext = services.GetRequiredService<TenantDbContext>();
        tenantDbContext.Database.Migrate();

        var tenantInfoDbContext = services.GetRequiredService<TenantInfoDbContext>();
        tenantInfoDbContext.Database.Migrate();

        // Migrate Isolated Tenants
        var tenantService = services.GetRequiredService<ITenantService>();
        var tenantMigrator = services.GetRequiredService<ITenantMigrator>();

        var tenants = tenantService.GetAllTenantsAsync().Result; // blocking call for startup
        foreach (var tenant in tenants)
        {
            tenantMigrator.ApplyMigrationsAsync(tenant).Wait();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

// 7 Middleware + Endpoints
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TenantResolutionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => "Hybrid Tenancy Service is running");
app.MapControllers();

app.Run();
