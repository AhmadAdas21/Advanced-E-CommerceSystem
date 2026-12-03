# High-Traffic E-Commerce Inventory & Order System

A high-performance backend REST API designed to handle concurrent e-commerce operations while maintaining inventory consistency, transactional integrity, secure access control, and efficient data access.

The project focuses on advanced backend engineering, including concurrency control, JWT authentication, refresh token rotation, resource ownership validation, database optimization, Redis caching, extensible design patterns, automated testing, performance benchmarking, and containerized deployment.

## Technology Stack

- ASP.NET Core Web API (.NET 8)
- C#
- Entity Framework Core
- SQL Server
- Redis
- Docker & Docker Compose
- xUnit
- Moq
- WebApplicationFactory
- Swagger / OpenAPI
- ASP.NET Core JWT Bearer Authentication
- ASP.NET Core Identity PasswordHasher
- Role-Based and Policy-Based Authorization
- SQL Server Application Locks (sp_getapplock)

## Architecture

The project follows a Layered Monolithic Architecture with a clear separation of responsibilities.

```text
HTTP Client
    |
Authentication Middleware (JWT)
    |
Authorization Policies
    |
Controllers / DTOs
    |
Service Interfaces
    |
Business Services
    |--- Authentication Service
    |--- JWT Service
    |--- Refresh Token Service
    |--- Pricing Engine
    |--- Notification System
    |--- Auditing
    |--- Result Pattern
    |
    |--- Entity Framework Core ---> SQL Server
    |
    |--- Distributed Cache -------> Redis
```

### Architectural Decisions

- A layered monolith was selected instead of microservices to reduce deployment complexity and maintain transactional consistency.
- Controllers are responsible for HTTP request handling and response mapping.
- Services encapsulate business logic and application operations.
- Interfaces provide abstraction, loose coupling, and testability.
- DTOs separate API contracts from database entities.
- Entity Framework Core is used directly instead of introducing an unnecessary generic repository abstraction.

## Design Patterns and Engineering Decisions

| Pattern / Technique | Implementation and Purpose |
|---|---|
| Strategy Pattern | Encapsulates different pricing and discount algorithms. |
| Strategy Selector | Selects the appropriate pricing strategy based on business conditions. |
| Provider Registry | Resolves notification providers dynamically based on the notification channel. |
| Dependency Injection | Reduces coupling and improves maintainability and testability. |
| Result Pattern | Represents expected business errors explicitly without relying on exceptions for normal control flow. |
| Cache-Aside Pattern | Reduces repeated database reads by caching product metadata in Redis. |
| Custom Attributes | Marks selected operations for auditing. |
| Reflection | Detects auditable operations dynamically. |
| Atomic Database Updates | Protects inventory from concurrent stock deductions. |
| Database Transactions | Ensures consistency between order creation and inventory updates. |
| Unique Indexes | Enforces SKU uniqueness and duplicate request protection. |
| SemaphoreSlim | Reduces cache stampedes within an application instance. |
| SQL Projection | Retrieves only the required database columns. |
| AsNoTracking | Reduces tracking overhead for read-only queries. |
| Policy-Based Authorization | Centralizes permission management. |
| Resource Ownership Validation | Restricts access to user-owned orders. |
| Refresh Token Rotation | Replaces tokens after successful renewal. |
| Token Family Management | Enables session revocation and reuse detection. |
| Distributed Application Locks | Coordinates token operations across API instances. |
| Cryptographic Hashing | Protects passwords and stored refresh tokens. |

Advanced C# features include generics, records, asynchronous programming, pattern matching, custom attributes, reflection, cancellation tokens, and synchronization primitives.

## Core Features

### Product Management

- Create and update products.
- Retrieve all products.
- Retrieve products by ID or SKU.
- Unique SKU validation.
- Product availability management.
- Inventory stock management.
- Redis metadata caching.

### Customer Management

- Create, retrieve, update, and delete customers.
- VIP customer support.
- Preferred notification channel.

### Order Management

- Create orders containing multiple products.
- Validate customer and product information.
- Calculate prices on the server.
- Apply pricing strategies.
- Prevent duplicate requests.
- Prevent inventory overselling.
- Cancel pending orders.
- Restore inventory upon successful cancellation.
## Authentication & Authorization

The application implements JWT-based authentication and layered authorization to protect business operations and enforce resource ownership.

### Authentication Features

- User registration and authentication.
- Secure password hashing using ASP.NET Core Identity PasswordHasher.
- Automatic password rehashing when required.
- JWT access tokens signed using HMAC-SHA256.
- Issuer, audience, signature, algorithm, and expiration validation.
- Cryptographically secure refresh token generation.
- SHA-256 refresh token hashing before database persistence.
- Refresh token rotation and revocation.
- Refresh token reuse detection.
- Token family-based session management.
- Distributed concurrency control using SQL Server application locks.
- Swagger Bearer token integration.
- Sensitive property protection during JSON serialization.

### Token Configuration

| Token | Configuration |
|---|---|
| Access Token | JWT |
| Signing Algorithm | HS256 |
| Minimum Signing Key Size | 256 bits |
| Access Token Lifetime | 20 minutes |
| Refresh Token Entropy | 512 bits |
| Refresh Token Storage | SHA-256 hash |
| Refresh Token Lifetime | 1 day |
| Session Expiration | Absolute |

Token lifetimes are configurable through application settings.

### Refresh Token Rotation

Each successful refresh operation:

1. Hashes the refresh token received from the client.
2. Retrieves the corresponding token and session family.
3. Acquires a transaction-scoped SQL Server application lock.
4. Validates token expiration and revocation status.
5. Generates a new access token and refresh token.
6. Revokes the previous refresh token.
7. Persists the changes within a database transaction.
8. Returns the new token pair.

The replacement refresh token retains the original session expiration time.

### Token Reuse Detection

Refresh tokens are grouped into session families using a unique FamilyId.

If a previously revoked refresh token is reused, the application revokes all remaining active refresh tokens belonging to the same family.

This mechanism limits further refresh operations when a previously issued token is compromised.

### Distributed Concurrency Control

Refresh token rotation and revocation use SQL Server's sp_getapplock with transaction-scoped exclusive locks.

Unlike process-local synchronization mechanisms, SQL Server application locks coordinate operations across application instances connected to the same database.

Additional RowVersion concurrency protection is configured on refresh token entities.

### Authorization

The application supports four user roles:

- User
- Admin
- InventoryManager
- Support

| Permission | User | Admin | InventoryManager | Support |
|---|---|---|---|---|
| Browse products | Yes | Yes | Yes | Yes |
| Create and update products | No | Yes | Yes | No |
| Create personal orders | Yes | No | No | No |
| View and cancel owned orders | Yes | Yes | No | No |
| View all orders | No | Yes | No | No |
| Manage customers | No | Yes | No | Yes |
| Delete customers | No | Yes | No | No |

Product browsing is also available to anonymous users.

### Resource Ownership Validation

Order access is restricted to the corresponding account owner or an administrator.

The authenticated user identifier is extracted from the validated JWT and matched against the customer associated with the requested order.

During order creation, the server resolves the CustomerId from the authenticated account rather than trusting the CustomerId supplied by the client.

This prevents users from creating orders on behalf of unrelated customers or accessing orders belonging to other accounts.

### User-Customer Relationship

User accounts and customer profiles are connected through an optional one-to-one database relationship.

New user registrations automatically create an associated customer profile within the same database save operation.

A filtered unique index prevents multiple customer profiles from being linked to the same user.

### Security Trade-offs and Limitations

- Logout revokes the refresh token family but does not immediately invalidate previously issued access tokens.
- Access tokens remain valid until their configured expiration.
- Refresh token reuse detection follows a strict session revocation policy.
- Clients should avoid concurrent refresh requests for the same session.
- Existing customer records require verified account linking.
- Authentication-specific automated tests have not yet been added.
- Rate limiting, email verification, password recovery, and multi-factor authentication remain future improvements.
## API Endpoints
### Authentication

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/auth/signup` | Public |
| POST | `/api/auth/signin` | Public |
| POST | `/api/auth/refresh` | Valid refresh token |
| POST | `/api/auth/logout` | Refresh token |

### Users

| Method | Endpoint | Access |
|---|---|---|
| GET | `/api/user/me` | Authenticated |
| GET | `/api/user/admin` | Admin |
### Products

| Method | Endpoint |
|---|---|
| GET | `/api/product` |
| GET | `/api/product/id/{id}` |
| GET | `/api/product/sku/{sku}` |
| POST | `/api/product` |
| PUT | `/api/product/id/{id}` |

### Customers

| Method | Endpoint |
|---|---|
| GET | `/api/customer` |
| GET | `/api/customer/{id}` |
| POST | `/api/customer` |
| PUT | `/api/customer/{id}` |
| DELETE | `/api/customer/{id}` |

### Orders

| Method | Endpoint |
|---|---|
| GET | `/api/orders` |
| GET | `/api/orders/{id}` |
| POST | `/api/orders` |
| PATCH | `/api/orders?orderId={id}` |

## Pricing Engine

The Strategy Pattern separates pricing algorithms from order processing.

Supported pricing strategies:

| Strategy | Discount |
|---|---:|
| Normal Pricing | 0% |
| VIP Pricing | 15% |
| Seasonal Pricing | 20% |
| Flash Sale Pricing | 40% |

The pricing strategy selector applies the following priority:

```text
Flash Sale > Seasonal > VIP > Normal
```

Only one pricing strategy is applied to an order. Promotion availability is determined using configured time periods.

This design allows new pricing strategies to be introduced without modifying the core order processing logic.

## Concurrency and Data Integrity

### Overselling Prevention

Inventory deductions are performed using conditional atomic database updates.

The database updates stock only when sufficient inventory is available.

The number of affected rows determines whether the operation succeeds.

This approach prevents concurrent requests from reducing stock below zero.

Database-level concurrency control was selected instead of relying exclusively on application-level locks because the database coordinates operations across multiple application instances.

### Transaction Management

Order creation and inventory deductions are executed within a database transaction.

If any product fails validation or has insufficient stock, the transaction is rolled back to prevent partial inventory deductions.

### Idempotency

Each order request contains a unique `RequestId`.

A unique database index prevents duplicate orders even when multiple requests with the same identifier arrive concurrently.

Duplicate-key violations are handled as conflict responses.

### Deadlock Risk Reduction

Products are processed in a consistent SKU order during order creation.

Consistent lock ordering reduces the probability of deadlocks when concurrent orders contain multiple products.

### Concurrent Order Cancellation

Order cancellation uses an atomic status transition from pending to cancelled.

Inventory restoration occurs within the same transaction.

This prevents repeated cancellation requests from restoring stock multiple times.

## Database Design

The relational database contains the following main entities:

```text
User
    |
    |--- One-to-Many ---> RefreshToken
    |
    | Optional One-to-One
    |
Customer
    |
    | One-to-Many
    |
Order
    |
    | One-to-Many
    |
OrderItem
    |
    | Many-to-One
    |
Product

AuditLog
```

### Database Optimization

- Unique SKU index.
- Unique RequestId index.
- Foreign key indexes.
- Decimal precision configuration for monetary values.
- Product RowVersion for optimistic concurrency.
- Atomic inventory updates.
- Read-only queries using AsNoTracking.
- SQL projection to retrieve required columns.
- Transactional consistency.

SQL Server is the authoritative source for inventory quantities and order data.

## Redis Caching

Redis is used to cache product metadata through the Cache-Aside Pattern.

### Cache Keys

```text
products:v2:all
products:v2:id:{id}
```

Cache entries use an absolute expiration of 15 seconds.

### Cache Read Flow

```text
Request
    |
Check Redis
    |
    |--- Cache Hit ---> Retrieve Cached Metadata
    |
    |--- Cache Miss --> Retrieve Metadata from SQL Server
                             |
                        Populate Redis
    |
Retrieve Current Stock from SQL Server
    |
Return Response
```

### Cache Invalidation

Relevant cache entries are invalidated after:

- Product creation.
- Product updates.
- Successful order creation.
- Successful order cancellation.

Order-related invalidation occurs after transaction commit.

### Cache Stampede Prevention

SemaphoreSlim and double-checked cache reads are used to reduce simultaneous cache population requests within an application instance.

### Redis Failure Handling

If Redis becomes unavailable, product reads fall back to SQL Server.

Cache failures are logged without preventing normal database operations.

### Engineering Trade-off

Inventory quantities are intentionally retrieved directly from SQL Server instead of being cached.

This introduces additional database reads but reduces the risk of returning stale inventory quantities.

Metadata caching improves performance while SQL Server remains the source of truth for stock availability.

## Notification System

The notification system uses injected providers and a provider registry to resolve notification implementations.

Registered channels:

- Email
- SMS
- Push Notification

The order workflow currently supports email and SMS recipient selection.

Notifications are attempted after a successful transaction commit.

Notification failures do not roll back committed orders.

Notification delivery is currently simulated.

## Auditing

Selected operations are marked using a custom `[Auditable]` attribute.

An action filter uses reflection to identify auditable operations and records:

- Operation name.
- UTC timestamp.
- Operation outcome.
- HTTP status code.

Audit persistence uses a separate dependency injection scope.

Audit failures are logged without interrupting the primary business operation.

## Result Pattern and Error Handling

The Result Pattern represents successful operations and expected business failures.

Business errors are mapped to appropriate HTTP responses.

| Status Code | Purpose |
|---|---|
| 200 | Successful operation |
| 201 | Resource created |
| 400 | Invalid request |
| 404 | Resource not found |
| 409 | Business or concurrency conflict |
| 500 | Unexpected server error |

Expected business failures are separated from unexpected application exceptions.

## Docker and Deployment

The application uses Docker Compose to provide a reproducible containerized environment.

### Services

| Service | Purpose |
|---|---|
| API | ASP.NET Core application |
| SQL Server | Relational database |
| Redis | Distributed cache |
| Migrator | Applies EF Core database migrations |

### Container Architecture

```text
Docker Compose Network
    |
    |--- API :8080
    |
    |--- SQL Server :1433
    |
    |--- Redis :6379
    |
    |--- Database Migrator
```

### Engineering Decisions

- Multi-stage Docker builds reduce runtime image size.
- SQL Server uses a persistent Docker volume.
- Container health checks support startup coordination.
- A dedicated migrator applies database migrations before application startup.
- Internal Docker networking allows services to communicate using service names.
- Environment variables override application connection strings.

## Running the Application

### Prerequisites

- Docker Desktop or Docker Engine.
- Docker Compose.
- .NET 8 SDK for local development and testing.

### Clone the Repository

```bash
git clone https://github.com/AhmadAdas21/Advanced-E-CommerceSystem.git

cd Advanced-E-CommerceSystem
```

If the final changes have not been merged into the default branch:

```bash
git checkout feature/Performence
```

Navigate to the API project:

```bash
cd High-Traffic-E-Commerce-Inventory-Order-System
```

Create a local `.env` file beside the Docker Compose configuration:

```dotenv
MSSQL_SA_PASSWORD=REPLACE_WITH_A_STRONG_PASSWORD
```

Do not commit actual passwords or the local environment file.

Start the application:

```bash
docker compose up -d --build
```

Verify container status:

```bash
docker compose ps -a
```

### Swagger

```text
http://localhost:8085/swagger
```

### Stop the Application

```bash
docker compose down
```

The SQL Server volume is preserved by default.

## Automated Testing

The project uses xUnit, Moq, and WebApplicationFactory.

| Test Category | Written Test Methods |
|---|---:|
| Unit Tests | 31 |
| Integration Tests | 10 |
| Concurrency Tests | 5 |
| Performance Tests | 4 |
| Total | 50 |

One concurrency test requires implementation completion. Written test counts do not imply that every scenario is fully verified.

### Unit Testing

Unit tests cover:

- Pricing strategies.
- Order validation.
- Result Pattern.
- Controller response mapping.
- Redis caching behavior.
- Audit attributes.

### Integration Testing

Integration tests cover:

- Product operations.
- Customer operations.
- Order creation.
- Order cancellation.
- Database integration.
- Redis cache invalidation.

### Concurrency Testing

| Scenario | Expected Invariant |
|---|---|
| Concurrent Order Creation | Inventory must not become negative. |
| Duplicate Requests | Only one order is created for the same RequestId. |
| Concurrent Cancellation | Inventory is restored only once. |
| Multi-product Orders | Failed transactions must not leave partial stock deductions. |
| Concurrent Cache Reads | Returned inventory quantities remain consistent with database values. |

Implemented concurrency scenarios include:

- 100 concurrent order requests.
- 50 concurrent requests sharing the same RequestId.
- 50 concurrent cancellation requests.
- 100 concurrent product reads per phase.

The multi-product concurrency test and the required 500-request overselling verification remain outstanding.

### Running Tests

Run commands from the repository root.

```bash
dotnet test
```

Run individual test categories:

```bash
dotnet test --filter FullyQualifiedName~UnitTests

dotnet test --filter FullyQualifiedName~IntegrationTests

dotnet test --filter FullyQualifiedName~CuncerrencyTests
```

Integration and concurrency tests require a reachable SQL Server database and Redis instance.

Configure a dedicated test database and apply migrations before running these tests.

For local Redis testing:

```bash
docker run -d --name integration-redis -p 127.0.0.1:6379:6379 redis:7-alpine
```

Performance tests are disabled by default and must be enabled explicitly.

## Performance Benchmarking

Performance benchmarks were executed locally using Release-mode .NET builds, a dedicated SQL Server LocalDB database, and an isolated Redis instance.

The dataset seeding test and all three benchmark tests passed in the reported execution results.

### Benchmark Dataset

| Entity | Records |
|---|---:|
| Products | 50,000 |
| Orders | 100,000 |
| Order Items | 300,000 |
| Total | 450,000 |

The synthetic dataset also includes one customer.

Data was inserted in batches of 1,000 root entities. The EF Core change tracker was cleared between batches to reduce memory overhead.

Orders and order items were seeded directly for benchmarking rather than through the production order workflow.

### Redis Cache Performance

Endpoint:

```text
GET /api/product
```

| Metric | Cold Cache | Warm Cache |
|---|---:|---:|
| Average Response Time | 538.71 ms | 428.13 ms |
| Minimum Response Time | 463.14 ms | 267.68 ms |
| Maximum Response Time | 823.24 ms | 1062.06 ms |
| P95 Latency | 823.24 ms | 1062.06 ms |
| Average Memory Allocation | 124.56 MiB | 89.84 MiB |

Results:

- Average latency reduction: approximately 20.53%.
- Average memory allocation reduction: approximately 27.87%.
- Average allocation savings: 34.72 MiB.

Redis caching improved average response latency and memory allocations while preserving fresh inventory reads.

Warm-cache tail latency increased during this benchmark and requires further investigation.

### EF Core Query Optimization

The benchmark compares loading complete order and customer entities using Include against direct DTO projection using Select.

Both scenarios use AsNoTracking to isolate the impact of projection.

The benchmark retrieves 100,000 orders.

| Metric | Before | After |
|---|---:|---:|
| Average Execution Time | 618.42 ms | 221.94 ms |
| Minimum Execution Time | 532.85 ms | 197.56 ms |
| Maximum Execution Time | 719.25 ms | 261.69 ms |
| P95 Latency | 719.25 ms | 261.69 ms |
| Average Memory Allocation | 155.99 MiB | 61.51 MiB |

Results:

- Average query latency reduction: approximately 64.11%.
- Average memory allocation reduction: approximately 60.57%.
- Query speedup: approximately 2.79x.
- Average allocation savings: 94.48 MiB.

Direct SQL projection reduces the amount of retrieved data, entity materialization, and application-side mapping overhead.

### Database Index Performance

The benchmark compares a forced scan against a normal indexed SKU lookup using 50,000 products.

The forced scan baseline uses SQL Server table hints without removing existing database indexes or constraints.

| Metric | Forced Scan | Indexed Lookup |
|---|---:|---:|
| Average Execution Time | 7.45 ms | 1.54 ms |
| Minimum Execution Time | 6.58 ms | 0.81 ms |
| Maximum Execution Time | 14.55 ms | 13.12 ms |
| P95 Latency | 9.35 ms | 2.32 ms |
| Average Memory Allocation | 0.03 MiB | 0.02 MiB |

Results:

- Average lookup latency reduction: approximately 79.33%.
- P95 latency reduction: approximately 75.19%.
- Lookup speedup: approximately 4.84x.

The unique SKU index supports efficient product lookups while enforcing data integrity.

Actual SQL execution plans were not independently analyzed.

### Overall Performance Results

| Optimization | Before | After | Reduction |
|---|---:|---:|---:|
| Redis Response Time | 538.71 ms | 428.13 ms | 20.53% |
| Redis Memory Allocation | 124.56 MiB | 89.84 MiB | 27.87% |
| EF Core Query Execution | 618.42 ms | 221.94 ms | 64.11% |
| EF Core Memory Allocation | 155.99 MiB | 61.51 MiB | 60.57% |
| SKU Lookup Latency | 7.45 ms | 1.54 ms | 79.33% |
| SKU P95 Latency | 9.35 ms | 2.32 ms | 75.19% |

Percentage reductions are approximate.

### Performance Engineering Findings

- Redis caching reduces repeated metadata retrieval and average managed memory allocations.
- SQL projection provides significant improvements over loading complete entities.
- AsNoTracking reduces unnecessary tracking overhead for read-only operations.
- Database indexing improves product lookup efficiency.
- Returning 50,000 products in one response introduces significant serialization and memory overhead.
- Batch seeding controls memory consumption during large dataset generation.
- Keeping inventory stock in SQL Server prioritizes data freshness over maximum cache performance.

The initial tracked order-query benchmark exceeded the configured 120-second hang detection timeout.

After removing entity tracking, the benchmark completed successfully.

EF Core relationship fixup is a suspected contributor because the synthetic dataset associates 100,000 orders with one customer. However, the exact cause was not confirmed through hang dump analysis.

### Reproducing Performance Benchmarks

Run the following commands from the repository root using Windows PowerShell.

Start an isolated Redis instance:

```powershell
docker run -d --name performance-redis -p 127.0.0.1:6380:6379 redis:7-alpine
```

If the container already exists, start it using:

```powershell
docker start performance-redis
```

Verify Redis connectivity:

```powershell
docker exec performance-redis redis-cli ping
```

Configure the performance environment:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=(localdb)\MSSQLLocalDB;Database=AdvancedCommercePerformanceDb;Trusted_Connection=True;TrustServerCertificate=True;"

$env:ConnectionStrings__Redis = "127.0.0.1:6380"

$env:RUN_PERFORMANCE = "1"
```

Verify that the connection string targets the dedicated performance database before running migrations or seeding.

Generate the benchmark dataset:

```powershell
dotnet test -c Release --filter FullyQualifiedName~SeedPerformanceDatabase
```

The seeder must only be executed against an empty dedicated performance database.

Run the Redis benchmark:

```powershell
dotnet test -c Release --filter FullyQualifiedName~MeasureProductCachePerformance --logger "console;verbosity=detailed"
```

Run the query optimization benchmark:

```powershell
dotnet test -c Release --filter FullyQualifiedName~MeasureOrderQueryOptimization --logger "console;verbosity=detailed"
```

Run the index benchmark:

```powershell
dotnet test -c Release --filter FullyQualifiedName~MeasureProductIndexPerformance --logger "console;verbosity=detailed"
```

Clear the performance environment variables after testing:

```powershell
Remove-Item Env:RUN_PERFORMANCE
Remove-Item Env:ConnectionStrings__DefaultConnection
Remove-Item Env:ConnectionStrings__Redis
```

### Benchmark Limitations

- Redis benchmarks used 10 iterations per scenario.
- Query benchmarks used 3 iterations per scenario.
- Index benchmarks used 100 iterations per scenario.
- Small sample sizes limit the reliability of Redis and query P95 measurements.
- Memory measurements represent approximate process-wide managed allocations rather than peak application memory.
- Memory values are expressed in MiB, calculated by dividing allocated bytes by 1,048,576.
- Redis benchmarks measure an in-process HTTP endpoint, while query and index benchmarks measure EF Core data access directly.
- SQL command counts were not measured.
- Order creation latency under load and production-scale throughput were not measured.
- Results may vary depending on hardware, database configuration, and workload.

## Known Limitations and Future Improvements

- Product pagination, filtering, sorting, and advanced search.
- Completion of the multi-product concurrency test.
- Verification using 500 concurrent order requests.
- Stronger API and database assertions in selected integration tests.
- Distributed cache stampede protection across multiple application instances.
- Improved cache hit/miss observability.
- Automated database and cache isolation for tests.
- More specific duplicate-key exception handling.
- Deadlock retry policies.
- Durable notification delivery using a transactional outbox or message queue.
- Larger benchmark samples and SQL execution plan analysis.
- SQL query count and order-creation load measurements.
- Authentication and authorization.
- Production monitoring and operational hardening.

## Conclusion

The High-Traffic E-Commerce Inventory & Order System demonstrates practical backend engineering through transactional consistency, concurrency control, extensible design patterns, caching, database optimization, automated testing, and containerized deployment.

Measured benchmarks demonstrate improvements of approximately:

- 20.53% in average Redis response latency.
- 64.11% in average EF Core query execution time.
- 60.57% in average EF Core query memory allocations.
- 79.33% in average SKU lookup latency.

The project prioritizes data integrity, maintainability, testability, and measurable performance improvements through explicit engineering decisions and documented trade-offs.
