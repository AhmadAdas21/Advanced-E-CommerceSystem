# High-Traffic E-Commerce Inventory & Order System

A backend REST API designed to maintain inventory consistency under concurrent order requests. The project focuses on transactional integrity, duplicate request protection, extensible business logic, caching, and containerized deployment.

## Technology Stack

- ASP.NET Core Web API / .NET 8 / C#
- Entity Framework Core / SQL Server 2022
- Redis / StackExchange.Redis distributed cache
- Docker / Docker Compose
- xUnit / Moq / WebApplicationFactory / Swagger

## Architecture

The application uses a layered monolith with a separate test project. Controllers handle HTTP requests, DTOs define API contracts, services implement business rules, and EF Core manages persistence. Pricing, notifications, auditing, and error handling are separated into dedicated components.

```text
HTTP Client
    |
Controllers / DTOs / Audit Filter
    |
Service Interfaces & Business Services
    |-- Pricing Engine
    |-- Notification Service
    |-- EF Core --> SQL Server
    `-- IDistributedCache --> Redis
```

A layered monolith was selected instead of microservices to reduce deployment complexity and keep inventory and order operations within a single database transaction. EF Core is used directly rather than introducing a generic repository that would duplicate its existing abstractions.

## Design Patterns and Engineering Decisions

| Pattern / Decision | Purpose and rationale |
|---|---|
| Strategy | Encapsulates normal pricing, VIP, seasonal and flash-sale discounts. New pricing algorithms can be introduced without changing order processing. |
| Strategy Selector | Selects one pricing strategy using configured promotion periods and customer status. Priority: flash sale, seasonal, VIP, normal. |
| Strategy / Provider Registry | Resolves notification providers by channel using a dictionary of injected implementations, keeping controllers independent of concrete providers. |
| Dependency Injection | Uses service interfaces and ASP.NET Core DI to decouple components and support isolated tests. |
| Result Pattern | Represents expected business failures explicitly and maps them to HTTP 400, 404 and 409 without using exceptions for normal control flow. |
| Cache-Aside | Loads product metadata from SQL Server on cache misses and stores it in Redis to reduce repeated metadata reads. |
| Attribute-based Auditing | Uses `[Auditable]`, reflection and an action filter to record selected operations without duplicating audit logic in controllers. |

Advanced C# features include records for DTOs, generic `Result<T>`, pattern matching for pricing and error handling, asynchronous operations, `CancellationToken`, `Task.WhenAll`, and `SemaphoreSlim` for cache population.

## Core Features and API

| Resource | Operations |
|---|---|
| Products | `GET /api/product`, `GET /api/product/id/{id}`, `GET /api/product/sku/{sku}`, `POST /api/product`, `PUT /api/product/id/{id}` |
| Customers | `GET /api/customer`, `GET /api/customer/{id}`, `POST /api/customer`, `PUT /api/customer/{id}`, `DELETE /api/customer/{id}` |
| Orders | `GET /api/orders`, `GET /api/orders/{id}`, `POST /api/orders`, `PATCH /api/orders?orderId={id}` |

Order validation checks customer and product existence, product activity, quantities, duplicate SKUs and request IDs. Prices are calculated on the server from database values and the selected pricing strategy.

## Concurrency and Data Integrity

- **Overselling protection:** conditional `ExecuteUpdateAsync` deducts stock atomically only when sufficient stock exists. Affected-row counts determine whether an operation succeeds.
- **Transactions:** inventory updates and order persistence are committed together; failed multi-item orders roll back earlier stock deductions.
- **Duplicate request protection:** a unique `RequestId` index prevents duplicate orders at database level. SQL Server duplicate-key errors are handled as conflicts with transaction rollback.
- **Safe cancellation:** an atomic pending-to-cancelled status update ensures stock is restored at most once. Non-pending orders cannot be cancelled through this operation.
- **Lock ordering:** order items are processed in SKU order to reduce deadlock risk for multi-product purchases.
- **Indexes:** unique SKU and RequestId indexes enforce uniqueness and support lookups. EF Core also configures relationship indexes. Product `RowVersion` supports optimistic concurrency for tracked updates.

Database-level correctness was preferred over application-only locks because the database coordinates concurrent requests across application instances.

## Redis Caching

Product metadata is cached with a 15-second absolute expiration:

- `products:v2:all` — product list metadata.
- `products:v2:id:{id}` — individual product metadata.

Stock is intentionally read from SQL Server rather than cached, because it changes frequently and must remain current. Product writes invalidate relevant entries; order creation and cancellation invalidate entries after transaction commit. Redis failures are logged and reads fall back to SQL Server. In-process `SemaphoreSlim` locks and double-checked cache reads reduce cache stampedes within one application instance.

The trade-off is additional database stock queries in exchange for inventory freshness. Cache invalidation is best-effort, so metadata can remain stale briefly if Redis removal fails.

## Auditing and Notifications

Auditable order operations record the operation name, UTC timestamp, outcome and HTTP status code without storing request payloads. Audit persistence uses a separate DI scope and failures are logged.

Email, SMS and push notification providers are registered through DI. Order notifications are attempted after commit so notification failure does not roll back a successful order. Delivery is currently simulated; the order workflow supports email and SMS recipient selection.

## Docker Setup and Running the Application

Prerequisites: Docker Engine or Docker Desktop with Docker Compose v2.

```bash
git clone https://github.com/AhmadAdas21/Advanced-E-CommerceSystem.git
cd Advanced-E-CommerceSystem
# Until the performance branch is merged into the default branch:
git checkout feature/Performence
cd High-Traffic-E-Commerce-Inventory-Order-System
```

Create a local `.env` file beside `docker-compose.yml` with a strong SQL Server password (do not commit the file):

```dotenv
MSSQL_SA_PASSWORD=REPLACE_WITH_A_STRONG_PASSWORD
```

```bash
docker compose up -d --build
docker compose ps -a
```

Swagger: http://localhost:8085/swagger

| Service | Purpose |
|---|---|
| API | ASP.NET Core application; host port 8085 |
| SQL Server | Persistent database; host port 1434 bound to loopback |
| Redis | Internal cache service on port 6379 |
| Migrator | One-time service that applies EF Core migrations before API startup |

Compose provides service-name networking (`sqlserver:1433`, `redis:6379`) and a persistent `sql_data` volume. The Dockerfile uses a multi-stage SDK/runtime build. No manual SQL Server or Redis installation is required for the Compose application.

Stop services with `docker compose down`. The SQL volume is preserved by default.

## Database Setup

EF Core migrations define the schema for products, customers, orders, order items and audit logs. Docker applies them automatically through the migrator. For local development, configure `ConnectionStrings:DefaultConnection` and `ConnectionStrings:Redis`, then run from the API project directory:

```bash
dotnet run -- --migrate true
dotnet run
```

The committed development configuration uses Windows SQL Server LocalDB and Redis at `127.0.0.1:6379`. Docker Compose overrides these settings through environment variables.

## Running Tests

Run from the repository root with a compatible .NET SDK and the .NET 8 runtime:

```bash
dotnet test

dotnet test --filter FullyQualifiedName~UnitTests
dotnet test --filter FullyQualifiedName~IntegrationTests
dotnet test --filter FullyQualifiedName~CuncerrencyTests
```

Integration and concurrency tests use `WebApplicationFactory` and require reachable SQL Server and Redis instances. Configure a dedicated test database through the connection string and apply migrations before testing. For host-based tests, Redis can be started separately (if port 6379 is free):

```bash
docker run -d --name integration-redis -p 127.0.0.1:6379:6379 redis:7-alpine
```

| Test category | Written methods | Required |
|---|---:|---:|
| Unit | 31 | 25 |
| Integration | 10 | 10 |
| Concurrency | 5 (4 implemented, 1 incomplete) | 5 |
| Performance | 4 (including dataset seeding) | — |

Coverage includes pricing, validation, result handling, auditing, cache hits/misses, Redis failure, invalidation, order creation and cancellation, overselling, duplicate requests and concurrent reads.

### Concurrency Scenarios

| Scenario | Expected result | Current scope |
|---|---|---|
| Overselling | 25 successful orders, zero remaining stock | 100 requests; required 500-request run pending |
| Duplicate RequestId | One order and one stock deduction | 50 requests |
| Concurrent cancellation | One successful cancellation; stock restored once | 50 requests |
| Multi-product rollback | No partial inventory deductions | Implementation pending |
| Concurrent product reads | Consistent stock before and after an order | 100 reads per phase |

These are test definitions and expected invariants, not independently verified execution results.

## Performance Benchmarking

<<<<<<< HEAD
Benchmarks were run locally in Release mode with a dedicated SQL Server LocalDB database and an isolated Redis instance. All three benchmark tests and the dataset seeding test passed in the reported runs.
=======
The assignment requires a dataset of at least 50,000 products, 100,000 orders and 300,000 order items. No reproducible benchmark results were found in the reviewed repository snapshot.

| Metric | Before optimization | After optimization |
|---|---|---|
| Product list latency | Not measured | Not measured |
| Product lookup latency | Not measured | Not measured |
| Order creation latency | Not measured | Not measured |
| SQL query count / allocated memory | Not measured | Not measured |

Optimizations implemented include read-only queries with `AsNoTracking`, projection of required product fields, indexed SKU and request ID lookups, atomic SQL stock updates, and Redis metadata caching. Benchmark cold and warm cache behavior separately, record p50/p95 latency, SQL query count and memory allocation, and use identical data and load for before/after comparisons.
## Performance Benchmarking

Performance benchmarks were conducted using a dedicated SQL Server database, an isolated Redis instance, and Release-mode .NET builds.

### Dataset

| Entity | Records |
|---|---:|
| Products | 50,000 |
| Orders | 100,000 |
| Order Items | 300,000 |
| Total | 450,000 |

### Performance Results

| Optimization | Before | After | Reduction |
|---|---:|---:|---:|
| Redis Response Time | 538.71 ms | 428.13 ms | 20.53% |
| Redis Memory Allocation | 124.56 MB | 89.84 MB | 27.87% |
| EF Core Query Execution | 618.42 ms | 221.94 ms | 64.11% |
| EF Core Memory Allocation | 155.99 MB | 61.51 MB | 60.57% |
| SKU Index Lookup | 7.45 ms | 1.54 ms | 79.33% |
| SKU Index P95 Latency | 9.35 ms | 2.32 ms | 75.19% |

### Engineering Decisions

- **Redis Cache-Aside:** Reduced average product retrieval latency and managed memory allocations while preserving fresh inventory stock reads from SQL Server.
- **SQL Projection:** Retrieved only required columns instead of materializing complete entities, achieving a 2.79x query speedup.
- **AsNoTracking:** Avoided unnecessary entity tracking for read-only operations.
- **Database Indexing:** Used a unique SKU index to improve product lookup performance, achieving a 4.84x speedup compared with a forced scan.
- **Batch Seeding:** Inserted large datasets in batches of 1,000 records and cleared the EF Core change tracker to control memory overhead.
- **Environment Isolation:** Separated performance data and Redis instances from development and integration testing environments.

### Performance Findings and Limitations

- The initial tracked query benchmark exceeded the configured 120-second hang detection timeout. Removing entity tracking allowed the benchmark to complete successfully. Relationship fixup is a suspected contributor, but the exact cause was not confirmed through dump analysis.
- The final query comparison used no-tracking queries on both sides to isolate the impact of SQL projection.
- Warm-cache average latency improved, but P95 latency increased during the Redis benchmark.
- Redis and query benchmarks used 10 and 3 iterations respectively, while the index benchmark used 100 iterations.
- Memory measurements represent approximate process-wide managed allocations rather than peak application memory consumption.
- Index performance was compared against a forced scan without removing database constraints. Actual execution plans were not independently analyzed.
- Product pagination and larger benchmark samples remain potential future improvements.
>>>>>>> 5ec3e0f6a973f9be4fe08fd13b321aedeaaf39f3

### Dataset

| Entity | Records |
|---|---:|
| Products | 50,000 |
| Orders | 100,000 |
| Order Items | 300,000 |
| Total (these three tables) | 450,000 |

The synthetic dataset also includes one customer. Orders and order items are inserted directly for benchmarking rather than through the order business workflow.

### Performance Results

| Metric | Baseline | Optimized | Reduction |
|---|---:|---:|---:|
| Redis average response time | 538.71 ms | 428.13 ms | 20.53% |
| Redis average memory allocation | 124.56 MiB | 89.84 MiB | 27.87% |
| EF Core average query latency | 618.42 ms | 221.94 ms | 64.11% |
| EF Core average memory allocation | 155.99 MiB | 61.51 MiB | 60.57% |
| SKU average lookup latency | 7.45 ms | 1.54 ms | 79.33% |
| SKU P95 lookup latency | 9.35 ms | 2.32 ms | 75.19% |

| Benchmark | Baseline P95 | Optimized P95 | Iterations per scenario |
|---|---:|---:|---:|
| Redis cold vs. warm cache | 823.24 ms | 1062.06 ms | 10 |
| EF Core entity loading vs. projection | 719.25 ms | 261.69 ms | 3 |
| SKU forced scan vs. normal lookup | 9.35 ms | 2.32 ms | 100 |

### Engineering Findings

- **Redis Cache-Aside:** Warm-cache product-list requests reduced average latency and managed allocations while preserving fresh stock reads from SQL Server. Returning 50,000 products still introduces substantial serialization and allocation overhead.
- **SQL Projection:** Selecting only the required columns instead of materializing complete entities achieved a 2.79x speedup for the order query. Both scenarios used `AsNoTracking()` to isolate projection from tracking overhead.
- **Database Indexing:** The normal SKU lookup was 4.84x faster than the forced scan baseline. The unique SKU index supports this lookup without sacrificing uniqueness enforcement.
- **Batch Seeding:** Batches of 1,000 root entities and `ChangeTracker.Clear()` limit tracking overhead while generating the dataset.
- **Environment Isolation:** Dedicated SQL Server and Redis settings separate performance data from ordinary development and integration tests.

### Reproducing the Benchmarks (PowerShell)

Run from the repository root on Windows with LocalDB and Docker running. Use a dedicated PowerShell session so the performance settings do not affect regular tests.

```powershell
docker run -d --name performance-redis -p 127.0.0.1:6380:6379 redis:7-alpine
# If this container already exists, use docker start performance-redis instead.
docker exec performance-redis redis-cli ping

$env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\MSSQLLocalDB;Database=AdvancedCommercePerformanceDb;Trusted_Connection=True;TrustServerCertificate=True;'
$env:ConnectionStrings__Redis = '127.0.0.1:6380'
$env:RUN_PERFORMANCE = '1'

# Run once against an empty performance database.
dotnet test -c Release --filter FullyQualifiedName~SeedPerformanceDatabase

# Run each benchmark separately; do not reseed between runs.
dotnet test -c Release --filter FullyQualifiedName~MeasureProductCachePerformance --logger 'console;verbosity=detailed'
dotnet test -c Release --filter FullyQualifiedName~MeasureOrderQueryOptimization --logger 'console;verbosity=detailed'
dotnet test -c Release --filter FullyQualifiedName~MeasureProductIndexPerformance --logger 'console;verbosity=detailed'

# When finished, close this dedicated PowerShell session or clear its overrides.
Remove-Item Env:RUN_PERFORMANCE, Env:ConnectionStrings__DefaultConnection, Env:ConnectionStrings__Redis
```

### Performance Limitations

- The initial tracked query benchmark exceeded the 120-second hang detection timeout. The no-tracking version completed successfully; relationship fixup is a suspected contributor, but the hang dump was not analyzed.
- Warm-cache P95 latency increased despite improved average latency. With only 10 Redis and 3 order-query iterations, the reported P95 values are maxima rather than reliable tail-latency estimates.
- Redis measures the in-process HTTP endpoint; query and index benchmarks measure EF Core data access. Their absolute times are not directly comparable.
- Memory values are approximate process-wide managed allocations, expressed in MiB (bytes divided by 1,048,576), not peak application memory.
- Index testing uses a forced scan without removing database constraints. Actual execution plans were not analyzed.
- SQL command counts, order-creation latency under load, and production-scale throughput are not measured by these benchmarks.

## Known Limitations and Future Improvements

- Product pagination, filtering, sorting and general search are not implemented; product deletion exists in the service but is not exposed through the controller. Order search currently supports lookup by ID.
- The multi-product concurrency test and required 500-request overselling verification remain outstanding. Some integration tests need stronger API/database assertions.
- Cache locks are process-local, list caching is unbounded, and distributed invalidation is not guaranteed. Explicit cache hit/miss logging is not fully implemented.
- Duplicate-key handling should distinguish the RequestId index from unrelated unique constraints. Deadlock retry policies are not implemented.
- Test database/cache isolation is not automated through a dedicated fixture.
- Notifications are simulated; durable delivery would require a transactional outbox or message queue. Audit writes are best-effort.
- Authentication, authorization policies and production operational hardening are outside the current implementation.
- Larger benchmark samples, SQL command counts, execution-plan analysis, and order-creation load benchmarks remain future improvements.
