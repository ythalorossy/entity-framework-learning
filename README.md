# Entity Framework Learning

Learning repository for Entity Framework Core with **Domain-Driven Design (DDD)** and **Clean Architecture** patterns. Demonstrates real-world EF Core usage: composite keys, specification pattern, MediatR, Mapperly, and proper layered architecture.

## Tech Stack

| Component | Technology |
|---|---|
| Framework | .NET 9 |
| ORM | Entity Framework Core |
| CQRS | MediatR |
| Mapping | Mapperly |
| API docs | Microsoft.AspNetCore.OpenApi + Scalar |
| Architecture | Clean Architecture + DDD |

## Solution Structure

```
├── Api/              # Presentation layer (Web API)
├── Application/      # Use cases, commands, handlers, services, DTOs
├── Domain/           # Entities, value objects, interfaces, business rules
├── Data/             # EF Core DbContext, repositories, configuration
└── Tests/            # Unit, Integration and End-to-End tests
```

**Key patterns demonstrated:**
- **Clean Architecture** — strict layer separation (Api → Application → Domain ← Data)
- **MediatR** — CQRS-style command/query handling
- **Specification Pattern** — composable, testable query logic
- **Mapperly** — source-generated DTO mapping to avoid exposing entities
- **Domain Services** — logic spanning multiple entities
- **Custom Exceptions** — hierarchical exception structure (NotFoundException, ValidationException, etc.)

## Getting Started

### Prerequisites
- .NET 9 SDK
- SQL Server (or update connection string for another DB)

### Configuration

The connection string is read from `ConnectionStrings:DefaultConnection` in
`appsettings.json` and can be overridden by environment variable:

```bash
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=entity-framework-learn;User Id=sa;Password=...;TrustServerCertificate=True;"
```

### Run

```bash
dotnet restore
dotnet build
dotnet run --project Api/Api.csproj
```

The API listens on `http://localhost:5121` by default.

### API Reference

In development the API serves an interactive reference generated from the
OpenAPI document:

| URL | What it is |
|---|---|
| `/scalar` | Scalar API reference UI — browse endpoints and try them out |
| `/openapi/v1.json` | The raw OpenAPI 3.0 document |

The document is produced by the built-in `Microsoft.AspNetCore.OpenApi`
generator, with [Scalar](https://scalar.com/) rendering the UI from it.

Responses are described with `[ProducesResponseType]`, and errors use the
`ApiErrorResponse` shape returned by `GlobalExceptionHandlingMiddleware`.
Add those attributes when adding an endpoint, otherwise the response will show
up in the document without a schema.

### Try the Endpoints

Ready-made request files live in [`Api/Requests/`](Api/Requests/) — they work in
Rider, Visual Studio 17.9+ and the VS Code REST Client extension.

```bash
dotnet run --project Api/Api.csproj
# then open Api/Requests/authors.http and click ▶ next to a request
```

### Run Tests

```bash
dotnet test
```

## Testing Strategy

The `Tests` project covers the API at three levels:

| Level | Location | Scope | Database |
|---|---|---|---|
| **Unit** | `Tests/Unit/` | A single use case handler, dependencies mocked with Moq | None |
| **Integration** | `Tests/Integration/` | Handler + real EF Core repository | EF Core InMemory |
| **End-to-End** | `Tests/EndToEnd/` | Full HTTP pipeline via `WebApplicationFactory` — routing, model binding, MediatR, global exception middleware | EF Core InMemory |
| **Manual** | `Api/Requests/` | `.http` request files for exploring the API by hand | Any |

End-to-end tests boot the real `Program.cs` pipeline and swap the SQL Server
registration for an isolated in-memory database, so no external database is
required:

```csharp
services.AddDbContext<DataDbContext>(options => options.UseInMemoryDatabase(_databaseName));
```

To exercise the API against a real database, point the connection string at a
SQL Server instance and apply the migrations:

```bash
dotnet ef database update --project Data/Data.csproj --startup-project Api/Api.csproj
```

## Error Handling

`GlobalExceptionHandlingMiddleware` maps exceptions to status codes
consistently:

| Exception | Status |
|---|---|
| `ValidationException` | `400 Bad Request` |
| `NotFoundException` | `404 Not Found` |
| `ApplicationLayerException` | `409 Conflict` |
| `InvalidOperationException` | `409 Conflict` |
| anything else | `500 Internal Server Error` |

Controllers should let exceptions propagate to this middleware rather than
catching them locally — a local `catch` blocks the shared mapping and risks
serializing an `Exception` instance into the response body, which
`System.Text.Json` cannot handle.

## Key Concepts Covered

### Entity Framework
- Composite keys with `HasColumnName` fluent API
- `FirstOrDefaultAsync` vs `FindAsync` for partial key lookups
- Avoiding circular references with DTOs + Mapperly

### Clean Architecture
- Repository interfaces in Domain layer
- Implementations in Data layer
- Use cases/commands in Application layer

### MediatR + CQRS
- Commands: `CreateBlogCommand`, `CreatePostCommand`
- Handlers injected with repository interfaces
- Registered via `AddMediatR(cfg => ...)`

### Domain Services
- Used when logic spans multiple entities or applies a cross-aggregate rule
- Interfaces live in `Application/Interfaces/`, implementations in `Application/Services/`
- Async by design — e.g. `IAuthorValidateService.ValidateAuthor` awaits the repository
  rather than blocking on `.Result`, which would wrap failures in `AggregateException`

### Specification Pattern
- `ISpecification<T>` defined in Domain
- `SpecificationEvaluator` applies specs to EF queries
- Enables composable, testable query building

## API Endpoints

Controllers live in `Api/Controllers/`. All routes are prefixed with `api/`:

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/Author` | Create an author |
| `POST` | `/api/Blog` | Create a blog |
| `GET` | `/api/Blog/{blogId}` | Get a blog |
| `GET` | `/api/Blog/{blogId}/posts` | List posts for a blog |
| `POST` | `/api/Category` | Create a category |
| `POST` | `/api/Post` | Create a post with domain validation |
| `POST` | `/api/Post/clone` | Clone an existing post |
| `POST` | `/api/Post/{postId}/categories` | Reassign a post's category |

## Dependency Injection

All services registered in `Program.cs`:
```csharp
builder.Services.AddScoped<IBlogRepository<BlogId, Blog>, BlogRepository>();
builder.Services.AddScoped<IBlogValidateService, BlogValidateService>();
builder.Services.AddSingleton<DomainToDtoMapper>();
```

---

**YRoss** · [LinkedIn](https://www.linkedin.com/in/ythalorossy/) · [GitHub Profile](https://github.com/ythalorossy)