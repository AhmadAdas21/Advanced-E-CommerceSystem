using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using High_Traffic_E_Commerce_Inventory_Order_System.DataBase;

namespace High_Traffic_E_Commerce_Inventory_Order_System.HealthChecks;

public sealed class DatabaseHealthCheck : IHealthCheck
{
    private readonly IServiceScopeFactory _scopeFactory;

    public DatabaseHealthCheck(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();

            var db = scope.ServiceProvider
                .GetRequiredService<DataBaseContext>();

            var connected = await db.Database
                .CanConnectAsync(cancellationToken);

            return connected
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy(
                    "Database unavailable");
        }
        catch (Exception)
        {
            return HealthCheckResult.Unhealthy(
                "Database connection failed");
        }
    }
}