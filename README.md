# Entity Framework Learning

Learning repository for Entity Framework Core with **Domain-Driven Design (DDD)** and **Clean Architecture** patterns. Demonstrates real-world EF Core usage: composite keys, specification pattern, MediatR, Mapperly, and proper layered architecture.

## Tech Stack

| Component | Technology |
|---|---|
| Framework | .NET 9 |
| ORM | Entity Framework Core |
| CQRS | MediatR |
| Mapping | Mapperly |
| Architecture | Clean Architecture + DDD |

## Solution Structure

```
src/
├── Api/              # Presentation layer (Web API)
├── Application/      # Use cases, commands, handlers, services, DTOs
├── Domain/           # Entities, value objects, interfaces, business rules
└── Infra/            # EF Core DbContext, repositories, configuration
```

**Key patterns demonstrated:**
- **Clean Architecture** — strict layer separation (Api → Application → Domain ← Infra)
- **MediatR** — CQRS-style command/query handling
- **Specification Pattern** — composable, testable query logic
- **Mapperly** — source-generated DTO mapping to avoid exposing entities
- **Domain Services** — logic spanning multiple entities
- **Custom Exceptions** — hierarchical exception structure (NotFoundException, etc.)

## Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server (or update connection string for another DB)

### Run

```bash
dotnet restore
dotnet build
dotnet run --project src/Api/Api.csproj
```

### Run Tests

```bash
dotnet test
```

## Key Concepts Covered

### Entity Framework
- Composite keys with `HasColumnName` fluent API
- `FirstOrDefaultAsync` vs `FindAsync` for partial key lookups
- Avoiding circular references with DTOs + Mapperly

### Clean Architecture
- Repository interfaces in Domain layer
- Implementations in Infra layer
- Use cases/commands in Application layer

### MediatR + CQRS
- Commands: `CreateBlogCommand`, `CreatePostCommand`
- Handlers injected with repository interfaces
- Registered via `AddMediatR(cfg => ...)`

### Domain Services
- Used when logic spans multiple entities (e.g., `IPostSchedulingService`)
- Placed in `Application/Interfaces/Services`

### Specification Pattern
- `ISpecification<T>` defined in Domain
- `SpecificationEvaluator` applies specs to EF queries
- Enables composable, testable query building

## API Endpoints

Check `src/Api/` for controllers. Common patterns:
- `POST /blogs` — create blog
- `GET /blogs/{id}` — get blog
- `POST /posts` — create post with domain validation

## Dependency Injection

All services registered in `Program.cs`:
```csharp
builder.Services.AddScoped<IBlogRepository<BlogId, Blog>, BlogRepository>();
builder.Services.AddScoped<IBlogDomainService, BlogDomainService>();
builder.Services.AddSingleton<DomainToDtoMapper>();
```

---

**YRoss** · [LinkedIn](https://www.linkedin.com/in/ythalorossy/) · [GitHub Profile](https://github.com/ythalorossy)