---
trigger: glob
globs: services/api/**
description: .NET 10 Clean Architecture dependency boundaries, MediatR CQRS conventions, validation, and BaseResponse standards.
---

# Backend Clean Architecture & MediatR Rules

## Project Dependency Direction (Strict 6-Layer Matrix)
1. `DailySpeak.Shared`: Shared constants (`UtilConstant`). Zero project references.
2. `DailySpeak.Domain`: Entities (`AggregateRoot<T>`), `Result`, `DomainException`, Interfaces (`Repository`, `Services`, `Facade`, `IJwtTokenGenerator`), Domain Services, Facades. Zero project references (no EF Core, no AspNetCore).
3. `DailySpeak.Application`: CQRS `Commands/<Feature>/`, `Queries/<Feature>/`, `Handlers/<Feature>/`, `Validators/<Feature>/`, `Behaviors/ValidationBehavior.cs`, `DTOs/{Request,Response}/`, `Helpers/ResponseHelper.cs`. Forbidden: `Infra`, `PersistenceFactory`, `Api`, `Microsoft.AspNetCore.Mvc`, EF Core, AutoMapper.
4. `DailySpeak.Infra`: `ApplicationDbContext`, `Data/Migrations/`, `Entities/*Entity.cs`, `Mapping/EntityMappingProfile.cs` (AutoMapper `14.0.0`), `Repositories/`, `Auth/JwtTokenGenerator.cs`, `Logging/`. Forbidden: `Application`, `Api`.
5. `DailySpeak.PersistenceFactory`: `DatabaseFactory` (`MSSQL` / `PostgreSQL` / `SQLite`) + EF HealthChecks. Forbidden: `Api`.
6. `DailySpeak.Api`: Thin Controllers (`BaseApiController`), Middlewares (`ExceptionHandlingMiddleware`, `MetaFillingMiddleware`), `Program.cs`.

## CQRS, DI, Validation & Response Conventions
- Every mutating operation is a `Command` in `Commands/<Feature>/`; every read operation is a `Query` in `Queries/<Feature>/`.
- **Manual DI Registration:** `Program.cs` auto-scans MediatR handlers and FluentValidation validators from `DailySpeak.Application`, **but every new `I*Repository`, `I*Service`, and `I*Facade` MUST be manually registered via `builder.Services.AddScoped<...>()` in `Program.cs`**.
- **Auth & Versioning:** Controllers inherit `BaseApiController` (`[Authorize]` by default; add `[AllowAnonymous]` explicitly for public routes), use `Asp.Versioning.Mvc` (`api-version` header, default `1.0`, `[ApiVersion("1.0")]`), and enforce resource ownership checks (anti-IDOR) on user-scoped endpoints.
- **Request/Response Envelope:** Mutating endpoints accept `BaseRequest<TDto>` and call `InjectMetaIfMissing(requestModel)`, dispatch via `IMediator.Send(request, cancellationToken)`, and return `Ok(ResponseHelper.Success(data))` (`BaseResponse<T>`). Frozen `contracts/openapi.yaml` remains the authoritative wire-format contract.
- Validate inputs with FluentValidation in `Validators/<Feature>/`; `ValidationBehavior` throws `DomainException(..., 400, errors)`, handled by `ExceptionHandlingMiddleware`.
- Never expose Domain or Infra entities directly from endpoints; always return explicit Response DTOs.
- Keep `MediatR` (`12.5.0`) and `AutoMapper` (`14.0.0`) pinned to free versions.
- Place handler unit tests in `tests/DailySpeak.Application.Tests/Handlers/<Feature>/<HandlerName>Tests.cs` (xUnit + Moq).

## Build Verification & Service Guide
- For full service-level scaffolding, DI registration, and coding conventions, see `services/api/AGENTS.md`.
- After backend edits, verify with:
  `dotnet build services/api/DailySpeak.sln --nologo -v q`
  `dotnet test services/api/DailySpeak.sln --no-build --nologo -v q`
