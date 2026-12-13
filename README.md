
# High-Traffic E-Commerce Inventory & Order System

A cloud-deployed, high-performance backend REST API designed to handle concurrent e-commerce operations while maintaining inventory consistency, transactional integrity, secure access control, and efficient data access.

The project demonstrates practical backend, cloud, and DevOps engineering through advanced concurrency control, secure authentication, database optimization, distributed caching, Infrastructure as Code, automated CI/CD, cloud monitoring, and application rollback.

---

## Project Highlights

- Advanced ASP.NET Core backend architecture.
- Atomic inventory operations and overselling prevention.
- Transactional order processing.
- Database-level concurrency control.
- JWT authentication and refresh token rotation.
- Role-based and resource-based authorization.
- Redis distributed caching.
- Extensible design patterns.
- Performance benchmarking with 450,000 records.
- Containerized application deployment.
- Modular AWS infrastructure using Terraform.
- Automated CI/CD using GitHub Actions.
- Secure AWS authentication through OpenID Connect.
- Automated database migrations.
- AWS Secrets Manager integration.
- Application Load Balancer health monitoring.
- CloudWatch logging, dashboards, and alarms.
- Successfully verified application rollback.
- Automated infrastructure provisioning and destruction.

---

## Technology Stack

### Backend

| Technology | Purpose |
|---|---|
| ASP.NET Core (.NET 8) | REST API |
| C# | Application development |
| Entity Framework Core | Data access and migrations |
| SQL Server | Relational database |
| Redis | Distributed caching |
| Swagger / OpenAPI | API documentation |
| JWT | Authentication |
| ASP.NET Core Identity PasswordHasher | Password security |
| SQL Server Application Locks | Distributed concurrency control |

### Cloud & DevOps

| Technology | Purpose |
|---|---|
| Amazon Web Services | Cloud infrastructure |
| Terraform | Infrastructure as Code |
| Amazon EC2 | Application hosting |
| Amazon RDS | Managed SQL Server database |
| Amazon ElastiCache | Managed Valkey cache |
| Amazon ECR | Container image registry |
| Application Load Balancer | HTTP traffic routing |
| AWS Systems Manager | Remote application deployment |
| AWS Secrets Manager | Secure runtime secrets |
| AWS Parameter Store | Infrastructure configuration |
| Amazon CloudWatch | Logging and monitoring |
| AWS IAM | Identity and access management |
| Amazon VPC | Network isolation |
| Amazon S3 | Terraform remote state |
| AWS Budgets | Cost monitoring |
| GitHub Actions | Automated CI/CD |
| OpenID Connect | Temporary AWS credentials |
| Docker | Application containerization |
| Docker Compose | Container orchestration |
| Bash | Linux deployment automation |
| PowerShell | Infrastructure lifecycle automation |

### Testing

- xUnit
- Moq
- WebApplicationFactory
- Unit Testing
- Integration Testing
- Concurrency Testing
- Performance Benchmarking

---

## Application Architecture

The application follows a layered monolithic architecture with clearly separated responsibilities.

```text
HTTP Client
    |
Authentication Middleware
    |
Authorization Policies
    |
Controllers / DTOs
    |
Service Interfaces
    |
Business Services
    |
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

- A layered monolith was selected instead of microservices to reduce operational complexity and maintain transactional consistency.
- Controllers handle HTTP requests and response mapping.
- Services encapsulate business rules and application operations.
- Interfaces provide abstraction, loose coupling, and testability.
- DTOs separate API contracts from database entities.
- Entity Framework Core is used directly without introducing an unnecessary generic repository abstraction.
- Infrastructure concerns are separated from application business logic.
- Cloud resources are managed independently through Terraform modules.

---

## AWS Cloud Architecture

The application was successfully deployed to AWS using a reproducible, modular infrastructure.

```mermaid
flowchart TD
    Client[HTTP Client]
    ALB[Application Load Balancer]
    EC2[Amazon EC2 - ASP.NET Core Container]
    RDS[Amazon RDS - SQL Server]
    Cache[Amazon ElastiCache - Valkey]
    Secrets[AWS Secrets Manager]
    SSM[AWS Systems Manager]
    Params[AWS Parameter Store]
    CW[Amazon CloudWatch]
    ECR[Amazon ECR]
    GH[GitHub Actions]
    IAM[AWS IAM - OIDC]
    TF[Terraform]
    S3[Amazon S3 - Remote State]

    Client --> ALB
    ALB --> EC2
    EC2 --> RDS
    EC2 --> Cache
    EC2 --> Secrets
    EC2 --> Params
    EC2 --> CW

    GH --> IAM
    GH --> ECR
    GH --> SSM
    SSM --> EC2
    ECR --> EC2

    TF --> S3
    TF -. Provisions .-> ALB
    TF -. Provisions .-> EC2
    TF -. Provisions .-> RDS
    TF -. Provisions .-> Cache
```

### Cloud Infrastructure Components

| Component | Implementation |
|---|---|
| AWS Region | eu-west-1 |
| Networking | Dedicated VPC |
| Availability Zones | Two Availability Zones for subnet placement |
| Public Subnets | Application Load Balancer and EC2 |
| Private Subnets | Database and cache |
| Application Hosting | Amazon EC2 |
| Operating System | Ubuntu 24.04 |
| EC2 Instance Type | m7i-flex.large |
| Database | Amazon RDS SQL Server Express |
| Database Instance | db.t3.micro |
| Database Storage | Encrypted gp3 storage |
| Distributed Cache | Amazon ElastiCache Valkey |
| Cache Instance | cache.t4g.micro |
| Container Registry | Amazon ECR |
| Load Balancer | Application Load Balancer |
| Remote Deployment | AWS Systems Manager |
| Runtime Configuration | AWS Parameter Store |
| Secrets | AWS Secrets Manager |
| Monitoring | Amazon CloudWatch |
| Infrastructure State | Amazon S3 |
| Budget Monitoring | AWS Budgets |

The development environment uses a single application instance, a single database instance, and a single cache node to minimize infrastructure costs.

Although the network spans multiple Availability Zones, the deployed development environment is not a fully highly available production architecture.

---

## Infrastructure as Code

All application infrastructure is managed using Terraform.

### Infrastructure Organization

```text
infrastructure/
    bootstrap/
    environments/
        dev/
    modules/
    scripts/
```

### Infrastructure Responsibilities

- VPC and subnet provisioning.
- Internet connectivity and route configuration.
- Security group management.
- EC2 instance provisioning.
- IAM roles and instance profiles.
- RDS database provisioning.
- ElastiCache provisioning.
- Application Load Balancer configuration.
- Target group configuration.
- Amazon ECR repository management.
- GitHub OIDC integration.
- Secrets Manager configuration.
- Systems Manager parameter management.
- CloudWatch log groups, alarms, and dashboards.
- Terraform remote state management.

### Remote State Management

Terraform state is stored in Amazon S3.

The remote state backend includes:

- S3 bucket versioning.
- Server-side encryption.
- Public access blocking.
- State locking using S3 lock files.
- Lifecycle protection against accidental bucket destruction.

The bootstrap infrastructure is managed separately from the application environment.

Destroying the development environment does not intentionally destroy the Terraform state bucket or budget configuration.

### Infrastructure Lifecycle

```mermaid
flowchart LR
    A[Bootstrap] --> B[Validate]
    B --> C[Terraform Plan]
    C --> D[Provision]
    D --> E[Configure GitHub]
    E --> F[Deploy]
    F --> G[Monitor]
    G --> H[Rollback]
    H --> I[Destroy]
```

---

## Cloud Security Architecture

The AWS deployment applies security controls across networking, identity, application configuration, and secret management.

### Identity and Access Management

- Dedicated EC2 IAM instance role.
- Dedicated GitHub Actions deployment role.
- Temporary AWS credentials through OpenID Connect.
- Repository-specific GitHub trust policy.
- Branch-specific deployment authorization.
- Restricted access to deployment-related AWS resources.
- No permanent AWS access keys required by the CI/CD pipeline.
- IMDSv2 required for EC2 instance metadata access.

### Network Security

- Database and cache instances are deployed in private subnets.
- Database connections are restricted to the application security group.
- Cache connections are restricted to the application security group.
- Application traffic is routed through the Application Load Balancer.
- Development HTTP ingress is restricted to an explicitly allowed client IP.
- No inbound SSH access is required.
- Remote deployment is performed through AWS Systems Manager.

### Data Protection

- Encrypted RDS storage.
- TLS-enabled database connections.
- TLS-enabled ElastiCache connections.
- Encrypted Terraform remote state.
- Runtime retrieval of application secrets.
- Restricted permissions on generated runtime configuration files.

### GitHub OIDC Authentication

GitHub Actions authenticates with AWS using OpenID Connect rather than storing permanent AWS credentials in repository secrets.

```text
GitHub Actions
    |
OIDC Identity Token
    |
AWS Security Token Service
    |
AssumeRoleWithWebIdentity
    |
Temporary AWS Credentials
    |
Authorized Deployment Operations
```

The trust policy supports GitHub immutable OIDC subject claims.

The policy restricts authentication to the expected repository identity and deployment branch.

An initial OIDC authentication failure was resolved by updating the Terraform-managed IAM trust policy to match the repository's immutable subject claim format.

---

## Secrets Management

Sensitive application configuration is retrieved at deployment time.

### AWS Secrets Manager

Used for:

- Database credentials.
- JWT signing secret.

### AWS Systems Manager Parameter Store

Used for infrastructure configuration, including:

- Database hostname.
- Database port.
- Database name.
- Database secret reference.
- Cache hostname.
- Cache port.
- ECR repository URL.

### Runtime Configuration

```text
AWS Secrets Manager
        |
AWS Parameter Store
        |
Deployment Configuration Script
        |
Protected Runtime Environment
        |
Docker Compose
        |
ASP.NET Core Application
```

Runtime configuration is generated on the EC2 instance rather than committed to GitHub or included in the Docker image.

The generated runtime configuration file is protected using restrictive filesystem permissions.

---

## CI/CD Pipeline

GitHub Actions automates application packaging and AWS deployment.

### Deployment Workflow

```mermaid
flowchart TD
    A[Git Push] --> B[Checkout Repository]
    B --> C[AWS OIDC Authentication]
    C --> D[Amazon ECR Authentication]
    D --> E[Build Docker Image]
    E --> F[Push Commit-Tagged Image]
    F --> G[SSM Remote Command]
    G --> H[Retrieve Runtime Configuration]
    H --> I[Pull Docker Image]
    I --> J[Apply EF Core Migrations]
    J --> K[Start Application Container]
    K --> L[Readiness Health Check]
    L --> M{Healthy?}
    M -->|Yes| N[Record Successful Release]
    M -->|No| O[Attempt Previous Release Rollback]
```

### Pipeline Stages

1. Checkout the source code.
2. Authenticate with AWS using OIDC.
3. Authenticate with Amazon ECR.
4. Build the application Docker image.
5. Tag the image using the Git commit SHA.
6. Push the image to Amazon ECR.
7. Execute deployment commands through AWS Systems Manager.
8. Retrieve runtime configuration and secrets.
9. Pull the selected application image.
10. Execute EF Core database migrations.
11. Start or recreate the application container.
12. Verify application readiness.
13. Record the successful release.
14. Attempt rollback when deployment fails and a previous release exists.

### Deployment Controls

- Deployment is restricted to the configured GitHub branch.
- A GitHub repository variable controls whether deployment is enabled.
- Docker images use immutable Git SHA tags.
- ECR image scanning is enabled.
- An ECR lifecycle policy retains recent application images.
- A deployment lock prevents concurrent remote deployment operations.
- Application health checks determine deployment success.
- Release metadata tracks current and previous deployments.

### GitHub Repository Variables

| Variable | Purpose |
|---|---|
| DEPLOY_ENABLED | Enables or disables automatic deployment |
| AWS_DEPLOY_ROLE_ARN | IAM role assumed through OIDC |
| EC2_INSTANCE_ID | Target EC2 instance |

Deployment is disabled when the development infrastructure is not provisioned.

---

## Deployment Automation

The deployment implementation separates infrastructure provisioning from application release management.

```text
deployment/
    docker-compose.aws.yml
    scripts/
        configure.sh
        deploy.sh
        rollback.sh
```

### Configuration Script

Responsible for:

- Retrieving infrastructure configuration.
- Retrieving database credentials.
- Retrieving the JWT signing secret.
- Validating runtime settings.
- Generating protected runtime environment configuration.

### Deployment Script

Responsible for:

- Acquiring the deployment lock when required.
- Loading runtime configuration.
- Authenticating with Amazon ECR.
- Pulling the selected container image.
- Applying EF Core database migrations.
- Starting the application container.
- Executing readiness health checks.
- Recording successful release information.

### Rollback Script

Responsible for:

- Identifying the selected previous release.
- Reusing the corresponding application image.
- Recreating the application container.
- Executing health checks.
- Updating release metadata after successful recovery.

### Infrastructure Scripts

| Script | Responsibility |
|---|---|
| provision.ps1 | Validates, plans, and provisions the AWS development environment |
| initialize-secrets.ps1 | Initializes application runtime secrets |
| configure-github.ps1 | Configures GitHub deployment variables |
| destroy.ps1 | Safely destroys the AWS development environment |

---

## Release Management and Rollback

Application releases are identified using immutable Git commit SHA tags.

```text
Release 1
    |
Deploy Release 2
    |
Current Release: Release 2
Previous Release: Release 1
    |
Execute Rollback
    |
Restore Release 1
    |
Verify Application Health
```

### Release Management Features

- Commit-based application versioning.
- Immutable ECR image tags.
- Current release tracking.
- Previous release tracking.
- Deployment concurrency protection.
- Health-based release verification.
- Manual rollback support.
- Automatic rollback attempt on failed deployment when a previous release is available.

### Verified Rollback Results

A second application release was successfully deployed.

The rollback script was then executed remotely through AWS Systems Manager.

Observed results:

```text
Restoring previous application release...
Rollback health check 1/30: HTTP 000
Rollback completed successfully.
```

The application container was recreated and restarted.

Subsequent external health checks returned:

```text
GET /health       -> Healthy
GET /health/live  -> Healthy
```

The first health check temporarily failed while the container was restarting. The retry mechanism allowed the application to recover successfully.

Manual rollback was verified in the live AWS environment.

Automatic rollback during an intentionally failed deployment has not yet been independently tested.

Application rollback does not automatically reverse database migrations. Database schema compatibility remains an important release-management requirement.

---

## Health Checks and Monitoring

The application exposes separate liveness and readiness endpoints.

| Endpoint | Purpose |
|---|---|
| GET /health/live | Verifies application process availability |
| GET /health | Verifies application readiness and required dependencies |

### Readiness Checks

The readiness endpoint verifies connectivity to:

- Amazon RDS SQL Server.
- Amazon ElastiCache.

An unhealthy dependency causes the readiness endpoint to report an unhealthy status.

### Application Load Balancer

The Application Load Balancer uses the readiness endpoint to monitor the registered application target.

The deployment was verified through the external load balancer endpoint.

### CloudWatch Logging

Application container logs are delivered to Amazon CloudWatch.

```text
/advanced-ecommerce/dev/api
```

Log streams are associated with application release identifiers.

The development log retention period is seven days.

### CloudWatch Monitoring

Infrastructure monitoring includes:

- EC2 CPU utilization.
- RDS CPU utilization.
- RDS free storage space.
- Unhealthy load balancer targets.
- Application Load Balancer HTTP 5xx errors.
- CloudWatch dashboard.

The AWS deployment successfully demonstrated application logging and load balancer health verification.

Advanced distributed tracing and application-level metrics remain future improvements.

---

## AWS Deployment Validation

The cloud deployment was successfully executed and verified in December 2026.

### Actual Deployment Results

| Verification | Result |
|---|---|
| Terraform infrastructure provisioning | Successful |
| AWS OIDC authentication | Successful |
| Amazon ECR authentication | Successful |
| Docker image build and push | Successful |
| First automated deployment | Successful |
| Second automated deployment | Successful |
| AWS Systems Manager deployment | Successful |
| EF Core database migration | Successful |
| Amazon RDS readiness | Healthy |
| ElastiCache readiness | Healthy |
| Application liveness | Healthy |
| Application Load Balancer target | Healthy |
| CloudWatch logging | Verified |
| Manual application rollback | Successful |
| Post-rollback readiness | Healthy |
| Post-rollback liveness | Healthy |
| Terraform infrastructure destruction | Successful |

### Deployment Execution Times

| Deployment | Observed Duration |
|---|---:|
| First successful workflow | 78 seconds |
| Second build-and-deploy job | 56 seconds |

These durations are observed GitHub Actions execution times.

They should not be interpreted as a controlled deployment performance benchmark.

### Infrastructure Lifecycle Results

| Metric | Result |
|---|---:|
| Development resources provisioned | 60 |
| Development resources destroyed | 60 |
| Remaining development Terraform state resources | 0 |
| Successful automated deployments | 2 |
| Successful manual rollback tests | 1 |
| Permanent AWS access keys used by CI/CD | 0 |

### Infrastructure Destruction Result

```text
Apply complete!
Resources: 0 added, 0 changed, 60 destroyed.

DEV infrastructure destroyed successfully.
```

The development Terraform state was verified using:

```powershell
terraform -chdir=infrastructure/environments/dev state list
```

The command returned no resources.

The application environment was intentionally destroyed after validation to avoid unnecessary ongoing infrastructure costs.

The application is therefore not continuously hosted at a public endpoint.

The empty Terraform state confirms removal of Terraform-managed development resources. Account-wide AWS billing and independently managed resources require separate verification.

---

## Cloud Engineering Challenges and Solutions

| Challenge | Resolution |
|---|---|
| GitHub OIDC authentication failure | Updated IAM trust policy to support immutable GitHub OIDC subject claims |
| AWS Free Plan RDS instance restriction | Selected a compatible db.t3.micro SQL Server instance |
| Windows CRLF line endings in Linux scripts | Standardized Bash scripts to LF line endings |
| Remote application deployment | Used AWS Systems Manager instead of inbound SSH |
| Sensitive runtime configuration | Retrieved secrets dynamically from AWS Secrets Manager |
| Concurrent deployment operations | Implemented deployment locking |
| Container startup delays | Implemented readiness checks with retries |
| Application release recovery | Implemented and verified previous-release rollback |
| Unnecessary cloud costs | Implemented controlled infrastructure destruction |
| Terraform state persistence | Configured an encrypted and versioned S3 backend |

---

## Cost Management

The AWS environment is designed for temporary development and validation rather than continuous production hosting.

Cost management decisions include:

- Small development database and cache instances.
- Single-instance application deployment.
- Short CloudWatch log retention.
- ECR image lifecycle management.
- Automated infrastructure destruction.
- A monthly AWS Budget configured at USD 3.
- Budget notifications at configured spending thresholds.

AWS Budget notifications are alerts, not a hard spending limit.

Provisioning cloud infrastructure may incur charges depending on account eligibility, resource usage, and current AWS pricing.

---

## Running the AWS Environment

### Prerequisites

- Terraform.
- AWS CLI.
- GitHub CLI.
- Git.
- PowerShell.
- An AWS account with appropriate permissions.
- An authenticated GitHub account with access to the repository.

Run the following commands from the repository root.

### 1. Authenticate with AWS

```powershell
aws login --region eu-west-1
```

Verify authentication:

```powershell
aws sts get-caller-identity --region eu-west-1
```

### 2. Authenticate with GitHub

```powershell
gh auth login
```

### 3. Bootstrap Terraform Remote State

For a new infrastructure environment, initialize and review the bootstrap configuration.

```powershell
terraform -chdir=infrastructure/bootstrap init
```

```powershell
terraform -chdir=infrastructure/bootstrap validate
```

```powershell
terraform -chdir=infrastructure/bootstrap plan
```

Apply only after reviewing the planned resources and confirming the expected account and region.

```powershell
terraform -chdir=infrastructure/bootstrap apply
```

Existing bootstrap infrastructure can be reused.

### 4. Provision the Development Environment

```powershell
powershell -ExecutionPolicy Bypass -File infrastructure/scripts/provision.ps1
```

Review the Terraform plan before confirming infrastructure creation.

### 5. Configure GitHub Deployment Variables

```powershell
powershell -ExecutionPolicy Bypass -File infrastructure/scripts/configure-github.ps1
```

Verify the configuration:

```powershell
gh variable list --repo AhmadAdas21/Advanced-E-CommerceSystem
```

### 6. Enable Deployment

After infrastructure provisioning, runtime secret initialization, and Systems Manager connectivity verification:

```powershell
gh variable set DEPLOY_ENABLED --body "true" --repo AhmadAdas21/Advanced-E-CommerceSystem
```

Push a commit to the configured deployment branch.

The deployment branch used during cloud validation was:

```text
feature/Deployment
```

The workflow and IAM trust policy must be updated consistently if the deployment branch changes.

### 7. Monitor Deployment

```powershell
gh run list --limit 5
```

```powershell
gh run watch
```

### 8. Retrieve the Application URL

```powershell
$url = terraform -chdir=infrastructure/environments/dev output -raw application_url
```

```powershell
$url
```

### 9. Verify Application Health

```powershell
Invoke-RestMethod "$url/health"
```

```powershell
Invoke-RestMethod "$url/health/live"
```

Expected result:

```text
Healthy
```

### 10. Inspect Application Logs

```powershell
aws logs tail /advanced-ecommerce/dev/api --since 15m --region eu-west-1 --no-cli-pager
```

### 11. Destroy the Development Environment

Disable automatic deployment:

```powershell
gh variable set DEPLOY_ENABLED --body "false" --repo AhmadAdas21/Advanced-E-CommerceSystem
```

Verify that no GitHub deployment workflows or Systems Manager deployment commands are active.

Execute:

```powershell
powershell -ExecutionPolicy Bypass -File infrastructure/scripts/destroy.ps1
```

Review the destruction plan carefully.

Warning: destroying the development environment permanently deletes its application database contents and container registry images.

Verify the remaining Terraform state:

```powershell
terraform -chdir=infrastructure/environments/dev state list
```

Also inspect the AWS account for independently managed or remaining billable resources.

---

## Design Patterns and Engineering Decisions

| Pattern / Technique | Implementation and Purpose |
|---|---|
| Strategy Pattern | Encapsulates different pricing and discount algorithms |
| Strategy Selector | Selects pricing strategies based on business conditions |
| Provider Registry | Resolves notification providers dynamically |
| Dependency Injection | Reduces coupling and improves testability |
| Result Pattern | Represents expected business failures explicitly |
| Cache-Aside Pattern | Reduces repeated database reads |
| Custom Attributes | Marks selected operations for auditing |
| Reflection | Detects auditable operations dynamically |
| Atomic Database Updates | Prevents concurrent inventory overselling |
| Database Transactions | Maintains transactional consistency |
| Unique Indexes | Enforces SKU and request uniqueness |
| SemaphoreSlim | Reduces process-local cache stampedes |
| SQL Projection | Retrieves required database columns |
| AsNoTracking | Reduces read-only query tracking overhead |
| Policy-Based Authorization | Centralizes permission management |
| Resource Ownership Validation | Restricts access to user-owned orders |
| Refresh Token Rotation | Replaces refresh tokens after renewal |
| Token Family Management | Enables session revocation and reuse detection |
| Distributed Application Locks | Coordinates token operations across API instances |
| Cryptographic Hashing | Protects passwords and refresh tokens |
| Infrastructure as Code | Provides reproducible cloud environments |
| Immutable Image Versioning | Associates releases with Git commit identifiers |
| Deployment Locking | Prevents concurrent release operations |
| Health-Based Deployment | Verifies application readiness before release completion |

Advanced C# features include generics, records, asynchronous programming, pattern matching, custom attributes, reflection, cancellation tokens, and synchronization primitives.

---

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

---

## Authentication and Authorization

The application implements JWT-based authentication and layered authorization to protect business operations and enforce resource ownership.

### Authentication Features

- User registration and authentication.
- Password hashing using ASP.NET Core Identity PasswordHasher.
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

Refresh token rotation and revocation use SQL Server's `sp_getapplock` with transaction-scoped exclusive locks.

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
- Authentication-specific automated tests remain outstanding.
- Rate limiting, email verification, password recovery, and multi-factor authentication remain future improvements.
- Amazon Cognito integration is planned but not currently implemented.

---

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

### Operational Endpoints

| Method | Endpoint |
|---|---|
| GET | `/health` |
| GET | `/health/live` |

---

## Pricing Engine

The Strategy Pattern separates pricing algorithms from order processing.

### Supported Pricing Strategies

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

Only one pricing strategy is applied to an order.

Promotion availability is determined using configured time periods.

This design allows new pricing strategies to be introduced without modifying the core order processing logic.

---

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

---

## Database Design

The relational database contains the following main entities.

```mermaid
erDiagram
    USER ||--o{ REFRESH_TOKEN : owns
    USER o|--o| CUSTOMER : associated_with
    CUSTOMER ||--o{ ORDER : places
    ORDER ||--o{ ORDER_ITEM : contains
    PRODUCT ||--o{ ORDER_ITEM : referenced_by
```

AuditLog records selected application operations independently.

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

---

## Redis Caching

Redis is used to cache product metadata through the Cache-Aside Pattern.

The AWS deployment uses Redis-compatible Amazon ElastiCache Valkey.

### Cache Keys

```text
products:v2:all
products:v2:id:{id}
```

Cache entries use an absolute expiration of 15 seconds.

### Cache Read Flow

```mermaid
flowchart TD
    A[Product Request] --> B[Check Distributed Cache]
    B --> C{Cache Hit?}
    C -->|Yes| D[Retrieve Cached Metadata]
    C -->|No| E[Query SQL Server]
    E --> F[Populate Cache]
    D --> G[Retrieve Current Inventory]
    F --> G
    G --> H[Return Response]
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

This synchronization mechanism is process-local and does not currently provide distributed stampede protection across multiple application instances.

### Redis Failure Handling

If Redis becomes unavailable, product reads fall back to SQL Server.

Cache failures are logged without preventing normal database operations.

The deployment readiness endpoint nevertheless treats cache connectivity as a required dependency.

### Engineering Trade-off

Inventory quantities are intentionally retrieved directly from SQL Server instead of being cached.

This introduces additional database reads but reduces the risk of returning stale inventory quantities.

Metadata caching improves performance while SQL Server remains the source of truth for stock availability.

---

## Notification System

The notification system uses injected providers and a provider registry to resolve notification implementations.

### Registered Channels

- Email.
- SMS.
- Push Notification.

The order workflow currently supports email and SMS recipient selection.

Notifications are attempted after a successful transaction commit.

Notification failures do not roll back committed orders.

Notification delivery is currently simulated.

Durable asynchronous notification delivery is planned through event-driven architecture.

---

## Auditing

Selected operations are marked using a custom `[Auditable]` attribute.

An action filter uses reflection to identify auditable operations and records:

- Operation name.
- UTC timestamp.
- Operation outcome.
- HTTP status code.

Audit persistence uses a separate dependency injection scope.

Audit failures are logged without interrupting the primary business operation.

---

## Result Pattern and Error Handling

The Result Pattern represents successful operations and expected business failures.

Business errors are mapped to appropriate HTTP responses.

| Status Code | Purpose |
|---|---|
| 200 | Successful operation |
| 201 | Resource created |
| 400 | Invalid request |
| 401 | Authentication required or invalid credentials |
| 403 | Insufficient permissions |
| 404 | Resource not found |
| 409 | Business or concurrency conflict |
| 500 | Unexpected server error |
| 503 | Unhealthy application readiness |

Expected business failures are separated from unexpected application exceptions.

---

## Docker and Containerization

The application uses Docker Compose to provide reproducible local and cloud deployment environments.

### Local Services

| Service | Purpose |
|---|---|
| API | ASP.NET Core application |
| SQL Server | Relational database |
| Redis | Distributed cache |
| Migrator | Applies EF Core database migrations |

### Local Container Architecture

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

### AWS Container Architecture

```text
Application Load Balancer
    |
EC2 Instance
    |
Docker Compose
    |
ASP.NET Core Container :8080
    |
    |--- Amazon RDS
    |
    |--- Amazon ElastiCache
    |
    |--- CloudWatch Logs
```

### Container Engineering Decisions

- Multi-stage Docker builds reduce runtime image size.
- SQL Server uses a persistent Docker volume in the local environment.
- Container health checks support startup coordination.
- Database migrations are executed before application startup.
- Internal Docker networking supports local service communication.
- Environment variables override application configuration.
- Cloud images are versioned using Git commit SHA tags.
- AWS application logs are delivered to CloudWatch.
- Cloud database and cache services are managed independently of the application container.

---

## Running the Application Locally

### Prerequisites

- Docker Desktop or Docker Engine.
- Docker Compose.
- .NET 8 SDK for local development and testing.

### Clone the Repository

```bash
git clone https://github.com/AhmadAdas21/Advanced-E-CommerceSystem.git
```

```bash
cd Advanced-E-CommerceSystem
```

If the deployment changes have not yet been merged into the default branch:

```bash
git checkout feature/Deployment
```

Navigate to the API project:

```bash
cd High-Traffic-E-Commerce-Inventory-Order-System
```

Create a local `.env` file beside the Docker Compose configuration:

```dotenv
MSSQL_SA_PASSWORD=REPLACE_WITH_A_STRONG_PASSWORD
```

Configure the required JWT signing secret through an appropriate local configuration mechanism.

The signing secret must satisfy the application's minimum key requirements.

Do not commit actual passwords, signing secrets, or local environment files.

### Start the Application

```bash
docker compose up -d --build
```

### Verify Container Status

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

---

## Automated Testing

The project uses xUnit, Moq, and WebApplicationFactory.

### Written Test Coverage

| Test Category | Written Test Methods |
|---|---:|
| Unit Tests | 31 |
| Integration Tests | 10 |
| Concurrency Tests | 5 |
| Performance Tests | 4 |
| Total | 50 |

These counts represent previously documented test implementations rather than a newly verified passing test suite.

One concurrency test requires implementation completion.

Some existing controller tests require updates following authentication-related application changes.

The full automated test suite has not been revalidated after the latest deployment changes.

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
| Concurrent Order Creation | Inventory must not become negative |
| Duplicate Requests | Only one order is created for the same RequestId |
| Concurrent Cancellation | Inventory is restored only once |
| Multi-product Orders | Failed transactions must not leave partial stock deductions |
| Concurrent Cache Reads | Inventory quantities remain consistent with database values |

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
```

```bash
dotnet test --filter FullyQualifiedName~IntegrationTests
```

```bash
dotnet test --filter FullyQualifiedName~CuncerrencyTests
```

Integration and concurrency tests require a reachable SQL Server database and Redis instance.

Configure a dedicated test database and apply migrations before running these tests.

For local Redis testing:

```bash
docker run -d --name integration-redis -p 127.0.0.1:6379:6379 redis:7-alpine
```

Performance tests are disabled by default and must be enabled explicitly.

The current AWS deployment workflow builds and deploys the application but does not enforce a complete automated test-suite quality gate.

---

## Performance Benchmarking

Performance benchmarks were executed locally using Release-mode .NET builds, a dedicated SQL Server LocalDB database, and an isolated Redis instance.

The dataset seeding test and all three benchmark tests passed in the reported benchmark execution.

These benchmarks were conducted before the latest AWS deployment changes and should not be interpreted as cloud production performance measurements.

### Benchmark Dataset

| Entity | Records |
|---|---:|
| Products | 50,000 |
| Orders | 100,000 |
| Order Items | 300,000 |
| Total | 450,000 |

The synthetic dataset also includes one customer.

Data was inserted in batches of 1,000 root entities.

The EF Core change tracker was cleared between batches to reduce memory overhead.

Orders and order items were seeded directly for benchmarking rather than through the production order workflow.

---

## Redis Cache Performance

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

### Results

- Average latency reduction: approximately 20.53%.
- Average memory allocation reduction: approximately 27.87%.
- Average allocation savings: 34.72 MiB.

Redis caching improved average response latency and memory allocations while preserving fresh inventory reads.

Warm-cache tail latency increased during this benchmark and requires further investigation.

---

## EF Core Query Optimization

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

### Results

- Average query latency reduction: approximately 64.11%.
- Average memory allocation reduction: approximately 60.57%.
- Query speedup: approximately 2.79x.
- Average allocation savings: 94.48 MiB.

Direct SQL projection reduces retrieved data, entity materialization, and application-side mapping overhead.

---

## Database Index Performance

The benchmark compares a forced scan against a normal indexed SKU lookup using 50,000 products.

The forced scan baseline uses SQL Server table hints without removing existing database indexes or constraints.

| Metric | Forced Scan | Indexed Lookup |
|---|---:|---:|
| Average Execution Time | 7.45 ms | 1.54 ms |
| Minimum Execution Time | 6.58 ms | 0.81 ms |
| Maximum Execution Time | 14.55 ms | 13.12 ms |
| P95 Latency | 9.35 ms | 2.32 ms |
| Average Memory Allocation | 0.03 MiB | 0.02 MiB |

### Results

- Average lookup latency reduction: approximately 79.33%.
- P95 latency reduction: approximately 75.19%.
- Lookup speedup: approximately 4.84x.

The unique SKU index supports efficient product lookups while enforcing data integrity.

Actual SQL execution plans were not independently analyzed.

---

## Overall Performance Results

| Optimization | Before | After | Improvement |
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

EF Core relationship fixup is a suspected contributor because the synthetic dataset associates 100,000 orders with one customer.

However, the exact cause was not confirmed through hang dump analysis.

---

## Reproducing Performance Benchmarks

Run the following commands from the repository root using Windows PowerShell.

### Start an Isolated Redis Instance

```powershell
docker run -d --name performance-redis -p 127.0.0.1:6380:6379 redis:7-alpine
```

If the container already exists:

```powershell
docker start performance-redis
```

Verify Redis connectivity:

```powershell
docker exec performance-redis redis-cli ping
```

### Configure the Performance Environment

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=(localdb)\MSSQLLocalDB;Database=AdvancedCommercePerformanceDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

```powershell
$env:ConnectionStrings__Redis = "127.0.0.1:6380"
```

```powershell
$env:RUN_PERFORMANCE = "1"
```

Verify that the connection string targets the dedicated performance database before running migrations or seeding.

### Generate the Benchmark Dataset

```powershell
dotnet test -c Release --filter FullyQualifiedName~SeedPerformanceDatabase
```

The seeder must only be executed against an empty dedicated performance database.

### Run the Redis Benchmark

```powershell
dotnet test -c Release --filter FullyQualifiedName~MeasureProductCachePerformance --logger "console;verbosity=detailed"
```

### Run the Query Optimization Benchmark

```powershell
dotnet test -c Release --filter FullyQualifiedName~MeasureOrderQueryOptimization --logger "console;verbosity=detailed"
```

### Run the Index Benchmark

```powershell
dotnet test -c Release --filter FullyQualifiedName~MeasureProductIndexPerformance --logger "console;verbosity=detailed"
```

### Clear Performance Environment Variables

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
- Memory values are expressed in MiB.
- Redis benchmarks measure an in-process HTTP endpoint.
- Query and index benchmarks measure EF Core data access directly.
- SQL command counts were not measured.
- Order creation latency under load was not measured.
- Production-scale throughput was not measured.
- Results may vary depending on hardware, database configuration, and workload.

---

## Engineering Trade-offs

| Decision | Benefit | Trade-off |
|---|---|---|
| Layered Monolith | Simpler deployment and transactional consistency | Limited independent service scaling |
| Atomic SQL Updates | Database-enforced inventory consistency | Database contention under extreme load |
| Metadata-Only Caching | Fresh inventory quantities | Additional database reads |
| JWT Access Tokens | Stateless authorization | Delayed access token revocation |
| Strict Refresh Token Reuse Detection | Improved session security | Concurrent refresh requests may revoke sessions |
| Single EC2 Instance | Lower development cost | Single point of application failure |
| Single RDS Instance | Lower development cost | No Multi-AZ database failover |
| Single Cache Node | Lower development cost | No cache replication or automatic failover |
| Docker Compose Deployment | Simple container management | Limited orchestration capabilities |
| Health-Based Rollback | Application release recovery | Database migrations are not automatically reversed |
| Temporary AWS Environment | Cost-efficient validation | No permanently available demonstration endpoint |

---

## Known Limitations

### Backend

- Product pagination, filtering, sorting, and advanced search remain outstanding.
- Distributed cache stampede protection is not yet implemented.
- Durable asynchronous notification delivery is not yet implemented.
- Deadlock retry policies require further development.
- Selected duplicate-key exception handling requires refinement.

### Security

- Email verification and password recovery are not implemented.
- Multi-factor authentication is not implemented.
- API rate limiting requires implementation.
- Authentication-specific automated tests remain outstanding.
- Amazon Cognito integration is planned.
- The AWS development load balancer uses restricted HTTP access rather than production HTTPS.
- Real credentials and sensitive user traffic should not be sent through the HTTP-only development endpoint.

### Cloud Infrastructure

- Application hosting uses one EC2 instance.
- Automatic horizontal scaling is not implemented.
- RDS Multi-AZ failover is not configured.
- Cache replication and failover are not configured.
- HTTPS certificates and custom domain integration remain outstanding.
- AWS WAF is not configured.
- Production-grade backup and disaster recovery policies remain outstanding.
- Zero-downtime deployment is not guaranteed.
- Automatic rollback on an intentionally failed deployment remains untested.
- Database migration rollback is not automated.

### Testing and Reliability

- Existing tests require revalidation after recent application changes.
- Selected controller tests require maintenance.
- The multi-product concurrency test remains incomplete.
- A 500-request overselling verification remains outstanding.
- Distributed failure testing is not implemented.
- Production-scale load testing is not implemented.
- CI/CD does not yet require the complete automated test suite to pass before deployment.

### Operational Improvements

- Update GitHub Actions dependencies that currently generate Node.js deprecation warnings.
- Introduce automated test quality gates.
- Introduce container vulnerability enforcement policies.
- Improve application-level metrics.
- Introduce distributed tracing.
- Expand incident recovery and operational runbooks.

---

## Development Roadmap

| Phase | Status |
|---|---|
| Core Backend Architecture | Implemented |
| Advanced Design Patterns | Implemented |
| Database Transactions and Concurrency | Implemented |
| Redis Caching | Implemented |
| Database Performance Optimization | Implemented |
| Performance Benchmarking | Executed |
| JWT Authentication | Implemented |
| Refresh Token Rotation | Implemented |
| Resource-Based Authorization | Implemented |
| Docker Containerization | Implemented |
| AWS Infrastructure | Provisioned and Verified |
| Terraform Infrastructure as Code | Implemented |
| GitHub Actions CI/CD | Verified |
| GitHub OIDC Authentication | Verified |
| AWS Secrets Management | Verified During Deployment |
| CloudWatch Monitoring | Implemented |
| Repeatable Cloud Deployment | Verified |
| Manual Application Rollback | Verified |
| Infrastructure Destruction | Verified |
| Event-Driven Architecture | Planned |
| Distributed Systems Patterns | Planned |
| Resilience Engineering | Planned |
| Advanced Observability | Planned |
| Reliability and Load Testing | Planned |
| Amazon Cognito Integration | Planned |
| Kubernetes and GitOps | Planned |

---

## Next Engineering Phase

### Event-Driven Architecture

Planned implementation:

- RabbitMQ.
- MassTransit or an appropriate messaging integration library.
- Domain Events.
- Integration Events.
- Transactional Outbox Pattern.
- Inbox Pattern.
- Idempotent Consumers.
- Message Retry Policies.
- Dead Letter Queues.
- Reliable asynchronous message delivery.

### Distributed Systems

- Distributed locking.
- Distributed idempotency.
- Eventual consistency.
- Saga Pattern where appropriate.
- Message deduplication.
- Distributed concurrency control.

### Resilience Engineering

- Retry policies.
- Exponential backoff.
- Circuit breakers.
- Timeouts.
- Failure isolation.
- Graceful degradation.

### Advanced Observability

- OpenTelemetry.
- Distributed tracing.
- Structured application metrics.
- Prometheus.
- Grafana.
- Correlation IDs.

### Reliability Engineering

- Automated integration environment.
- Testcontainers.
- k6 load testing.
- Stress testing.
- Failure injection.
- Recovery testing.
- Automated CI/CD quality gates.

### Advanced DevOps

- Kubernetes.
- Helm.
- GitOps.
- Horizontal autoscaling.
- Rolling deployments.
- Blue-green or canary deployment strategies.

These technologies are planned improvements and are not represented as currently implemented features.

---

## Conclusion

The High-Traffic E-Commerce Inventory & Order System demonstrates practical backend, cloud, and DevOps engineering through a complete application and infrastructure lifecycle.

The project combines:

- Transactional consistency.
- Database-level concurrency control.
- Secure authentication and authorization.
- Extensible software architecture.
- Distributed caching.
- Measurable database performance improvements.
- Containerized application deployment.
- Modular Infrastructure as Code.
- Secure automated cloud deployment.
- Operational health monitoring.
- Application release recovery.
- Controlled infrastructure destruction.

### Key Measured Achievements

- 450,000-record performance benchmark dataset.
- Approximately 20.53% improvement in average cached response latency.
- Approximately 64.11% improvement in average EF Core query execution time.
- Approximately 60.57% reduction in average EF Core query memory allocations.
- Approximately 79.33% improvement in average indexed SKU lookup latency.
- 60 AWS development resources provisioned and successfully destroyed.
- Two successful automated AWS deployments.
- Successful manual application rollback.
- Healthy database, cache, and application readiness checks.
- No permanent AWS access keys required by the deployment pipeline.

The project prioritizes data integrity, maintainability, security, reproducibility, operational visibility, and measurable engineering improvements.

---

## Author

**Ahmad Adas**

Computer Engineering

Interests:

- Backend Engineering
- Cloud Engineering
- DevOps Engineering
- Distributed Systems
- Data Engineering

GitHub: [AhmadAdas21](https://github.com/AhmadAdas21)
