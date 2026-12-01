using System.Diagnostics;
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Caching.Distributed;
using High_Traffic_E_Commerce_Inventory_Order_System.DataBase;
using Xunit.Abstractions;
using High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.OrderDto_s;
using High_Traffic_E_Commerce_Inventory_Order_System.models.ProductsModel;
namespace AdvancedE_CommerceTests.PerformanceTests
{
    public sealed class PerformanceFactAttribute : FactAttribute
    {
        public PerformanceFactAttribute()
        {
            if (Environment.GetEnvironmentVariable("RUN_PERFORMANCE")!= "1")
            {
                Skip = "Enable RUN_PERFORMANCE to run benchmarks.";
            }
        }
    }

    public class PerformanceTests: IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient client;
        private readonly WebApplicationFactory<Program> factory;
        private readonly ITestOutputHelper output;

        public PerformanceTests(
            WebApplicationFactory<Program> factory,
            ITestOutputHelper output)
        {
            this.factory = factory;
            this.output = output;

            client = factory.CreateClient();
            client.Timeout = TimeSpan.FromMinutes(5);
        }

        [PerformanceFact]
        public async Task SeedPerformanceDatabase()
        {
            using var scope = factory.Services.CreateScope();

            var database = scope.ServiceProvider.GetRequiredService<DataBaseContext>();

            await database.Database.MigrateAsync();

            await PerformanceSeeder.SeedAsync(database);

            Assert.Equal(50000, await database.Products.CountAsync());

            Assert.Equal(100000,await database.Orders.CountAsync());

            Assert.Equal(300000,await database.OrderItems.CountAsync());
        }
        
        [PerformanceFact]
        public async Task MeasureProductCachePerformance()
        {
            using var scope = factory.Services.CreateScope();

            var database = scope.ServiceProvider.GetRequiredService<DataBaseContext>();

            var cache = scope.ServiceProvider.GetRequiredService<IDistributedCache>();

            Assert.Equal("AdvancedCommercePerformanceDb",database.Database.GetDbConnection().Database);

            Assert.True(await database.Products.CountAsync()>= 50000);

            
            var warmup = await client.GetAsync("/api/product");
            warmup.EnsureSuccessStatusCode();
            warmup.Dispose();

            const int iterations = 10;
            const string cacheKey = "products:v2:all";

            var coldTimes = new List<double>();
            var warmTimes = new List<double>();

            var coldMemory = new List<long>();
            var warmMemory = new List<long>();

            for (int i = 0; i < iterations; i++)
            {
               
                await cache.RemoveAsync(cacheKey);

                Assert.Null(await cache.GetStringAsync(cacheKey));

                var cold = await MeasureAsync("/api/product");

                coldTimes.Add(cold.ElapsedMs);
                coldMemory.Add(cold.AllocatedBytes);

                
                Assert.NotNull(await cache.GetStringAsync(cacheKey));

                var warm = await MeasureAsync("/api/product");

                warmTimes.Add(warm.ElapsedMs);
                warmMemory.Add(warm.AllocatedBytes);
            }

            PrintResults("Cold Cache", coldTimes, coldMemory);
            PrintResults("Warm Cache", warmTimes, warmMemory);
        }
        [PerformanceFact]
        public async Task MeasureOrderQueryOptimization()
        {
            using var scope = factory.Services.CreateScope();

            var database = scope.ServiceProvider.GetRequiredService<DataBaseContext>();

            Assert.Equal("AdvancedCommercePerformanceDb",database.Database.GetDbConnection().Database);

            Assert.True(await database.Orders.CountAsync() >= 100000);

            const int iterations = 3;

            var beforeTimes = new List<double>();
            var afterTimes = new List<double>();

            var beforeMemory = new List<long>();
            var afterMemory = new List<long>();

            async Task<List<GetOrders>> BeforeOptimization()
            {
                var orders = await database.Orders
                    .AsNoTracking()
                    .Include(o => o.Customer)
                    .ToListAsync();

                return orders.Select(o => new GetOrders
                {
                    OrderId = o.OrderId,
                    CustomerName = o.Customer.CustomerName,
                    TotalAmount = o.TotalAmount
                }).ToList();
            }

            async Task<List<GetOrders>> AfterOptimization()
            {
                return await database.Orders.AsNoTracking()
                    .Select(o => new GetOrders
                    {
                        OrderId = o.OrderId,
                        CustomerName = o.Customer.CustomerName,
                        TotalAmount = o.TotalAmount
                    }).ToListAsync();
            }

          
            await BeforeOptimization();
            database.ChangeTracker.Clear();

            await AfterOptimization();

            for (int i = 0; i < iterations; i++)
            {
                database.ChangeTracker.Clear();

                var before = await MeasureQueryAsync(BeforeOptimization);

                beforeTimes.Add(before.ElapsedMs);
                beforeMemory.Add(before.AllocatedBytes);

                database.ChangeTracker.Clear();

                var after = await MeasureQueryAsync(AfterOptimization);

                afterTimes.Add(after.ElapsedMs);
                afterMemory.Add(after.AllocatedBytes);
            }

            PrintResults("Before Query Optimization", beforeTimes, beforeMemory);

            PrintResults("After Query Optimization",afterTimes, afterMemory);
        }
        [PerformanceFact]
        public async Task MeasureProductIndexPerformance()
        {
            using var scope = factory.Services.CreateScope();

            var database = scope.ServiceProvider.GetRequiredService<DataBaseContext>();

            Assert.Equal("AdvancedCommercePerformanceDb", database.Database.GetDbConnection().Database);

            Assert.True(await database.Products.CountAsync() >= 50000);

            const int iterations = 100;

            var scanTimes = new List<double>();
            var indexTimes = new List<double>();

            var scanMemory = new List<long>();
            var indexMemory = new List<long>();

            var sku = "PERF-00049999";

            async Task<Product> ScanQuery()
            {
                return await database.Products.FromSqlInterpolated($@"
                SELECT *
                FROM dbo.Products WITH (INDEX(0), FORCESCAN)
                WHERE SKU = {sku}").AsNoTracking().SingleAsync();
            }

            async Task<Product> IndexedQuery()
            {
                return await database.Products.AsNoTracking().SingleAsync(p => p.SKU == sku);
            }

            
            await ScanQuery();
            await IndexedQuery();

            for (int i = 0; i < iterations; i++)
            {
                var memoryBeforeScan =GC.GetTotalAllocatedBytes(true);

                var scanWatch = Stopwatch.StartNew();

                var scanProduct = await ScanQuery();

                scanWatch.Stop();

                scanTimes.Add(scanWatch.Elapsed.TotalMilliseconds);

                scanMemory.Add(GC.GetTotalAllocatedBytes(true) - memoryBeforeScan);

                var memoryBeforeIndex =GC.GetTotalAllocatedBytes(true);

                var indexWatch = Stopwatch.StartNew();

                var indexedProduct = await IndexedQuery();

                indexWatch.Stop();

                indexTimes.Add(indexWatch.Elapsed.TotalMilliseconds);

                indexMemory.Add(GC.GetTotalAllocatedBytes(true)- memoryBeforeIndex);

                Assert.Equal( scanProduct.ProductId,indexedProduct.ProductId);
            }

            PrintResults("Forced Scan",scanTimes, scanMemory);

            PrintResults("Indexed Lookup",indexTimes, indexMemory);
        }
        private async Task<(double ElapsedMs, long AllocatedBytes)>MeasureAsync(string endpoint)
        {
            var memoryBefore = GC.GetTotalAllocatedBytes(true);

            var stopwatch = Stopwatch.StartNew();

            using var response = await client.GetAsync(endpoint);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            await response.Content.ReadAsByteArrayAsync();

            stopwatch.Stop();

            var memoryAfter = GC.GetTotalAllocatedBytes(true);

            return (stopwatch.Elapsed.TotalMilliseconds, memoryAfter - memoryBefore
            );
        }

        private void PrintResults(string name, List<double> times,List<long> memory)
        {
            var sorted = times.OrderBy(x => x).ToList();

            var p95Index = (int)Math.Ceiling(sorted.Count * 0.95) - 1;

            output.WriteLine($"===== {name} =====");

            output.WriteLine( $"Average: {times.Average():F2} ms");

            output.WriteLine($"Minimum: {times.Min():F2} ms");

            output.WriteLine($"Maximum: {times.Max():F2} ms");

            output.WriteLine($"P95: {sorted[p95Index]:F2} ms");

            output.WriteLine( $"Average allocated memory: " +$"{memory.Average() / 1024 / 1024:F2} MB");
        }
        private async Task<(double ElapsedMs, long AllocatedBytes)> MeasureQueryAsync<T>(Func<Task<List<T>>> query)
        {
            var memoryBefore = GC.GetTotalAllocatedBytes(true);

            var stopwatch = Stopwatch.StartNew();

            var result = await query();

            stopwatch.Stop();

            var memoryAfter = GC.GetTotalAllocatedBytes(true);

            Assert.Equal(100000, result.Count);
            Assert.Equal(100000,result.Count);

            return (stopwatch.Elapsed.TotalMilliseconds,memoryAfter - memoryBefore
            );
        }
    }
}