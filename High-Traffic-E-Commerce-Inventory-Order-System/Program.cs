using High_Traffic_E_Commerce_Inventory_Order_System.DataBase;
using High_Traffic_E_Commerce_Inventory_Order_System.interfaces;
using High_Traffic_E_Commerce_Inventory_Order_System.Services;
using High_Traffic_E_Commerce_Inventory_Order_System.Exceptions;
using Microsoft.EntityFrameworkCore;
using High_Traffic_E_Commerce_Inventory_Order_System.PricingEngine.Interfaces;
using High_Traffic_E_Commerce_Inventory_Order_System.PricingEngine;
using High_Traffic_E_Commerce_Inventory_Order_System.PricingEngine.Models;
using High_Traffic_E_Commerce_Inventory_Order_System.NotifcationSystem.CommunicationChanels;
using High_Traffic_E_Commerce_Inventory_Order_System.NotifcationSystem.Interfaces;
using High_Traffic_E_Commerce_Inventory_Order_System.NotifcationSystem;
using High_Traffic_E_Commerce_Inventory_Order_System.Auditing;
using High_Traffic_E_Commerce_Inventory_Order_System.models.UsersModels;
using Microsoft.AspNetCore.Identity;
using High_Traffic_E_Commerce_Inventory_Order_System.models.JwtAuth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using High_Traffic_E_Commerce_Inventory_Order_System.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add<AuditActionFilter>();
});
builder.Services.AddDbContext<DataBaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration =builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";

    options.InstanceName = "AdvancedCommerce:";
});
builder.Services.AddScoped<IOrderServices, OrderServices>();
builder.Services.AddScoped<ICustomerServices, CustomerServices>();

builder.Services.AddScoped<IProductServices, ProductServices>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT access token"
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});
builder.Services.AddExceptionHandler<OrderConflictExceptionHandler>();
builder.Services.AddScoped<IPricingEngine, PricingEngine>();
builder.Services.Configure<PricingRulesOptions>(builder.Configuration.GetSection("Pricing"));
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddScoped<IAuthinticationServices, AuthinticationServices>();
builder.Services.AddScoped<IPricingStrategySelector,PricingStrategySelector>();
builder.Services.AddProblemDetails();
builder.Services.AddTransient<INotificationSystem, EmailNotificationChanel>();
builder.Services.AddTransient<INotificationSystem, SmsNotificationChanel>();
builder.Services.AddTransient<INotificationSystem, PushNotificationChanel>();

builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings")
);

builder.Services.AddScoped<IJwtService, JwtService>();

var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "JWT settings are missing"
    );

var signingKey = Convert.FromBase64String(
    jwtSettings.SecretKey
);

if (signingKey.Length < 32)
{
    throw new InvalidOperationException(
        "JWT signing key must be at least 256 bits"
    );
}

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme
    )
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtSettings.Issuer,

                ValidAudience = jwtSettings.Audience,

                IssuerSigningKey =new SymmetricSecurityKey(signingKey),

                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha256
                },

                NameClaimType = "sub",
                RoleClaimType = "role",

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ManageProducts", policy =>
        policy.RequireRole(
            UserRoles.Admin,
            UserRoles.InventoryManager
        ));

    options.AddPolicy("ManageCustomers", policy =>
        policy.RequireRole(
            UserRoles.Admin,
            UserRoles.Support
        ));

    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole(UserRoles.Admin));

    options.AddPolicy("PlaceOrders", policy =>
        policy.RequireRole(UserRoles.User));
});
builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>(
        "database",
        tags: new[] { "ready" },
        timeout: TimeSpan.FromSeconds(3))
    .AddCheck<RedisHealthCheck>(
        "redis",
        tags: new[] { "ready" },
        timeout: TimeSpan.FromSeconds(3));
var app = builder.Build();
if (args.Contains("--migrate"))
{
    await using var scope = app.Services.CreateAsyncScope();

    var db = scope.ServiceProvider.GetRequiredService<DataBaseContext>();

    await db.Database.MigrateAsync();

    Console.WriteLine("Database migrations completed.");

    return;
}
app.UseExceptionHandler();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (app.Configuration.GetValue(
    "HttpsRedirection:Enabled", true))
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();


app.MapHealthChecks(
    "/health/live",
    new HealthCheckOptions
    {
        Predicate = _ => false
    })
    .AllowAnonymous();

app.MapHealthChecks(
    "/health",
    new HealthCheckOptions
    {
        Predicate = check =>
            check.Tags.Contains("ready")
    })
    .AllowAnonymous();
app.Run();


public partial class Program { }