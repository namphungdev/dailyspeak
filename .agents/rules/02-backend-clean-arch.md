---
trigger: glob
globs: services/api/**
description: .NET 10 Clean Architecture dependency boundaries, MediatR CQRS conventions, validation, and BaseResponse standards.
---

# Backend Clean Architecture & MediatR Rules

## Project Dependency Direction (Strict 6-Layer Matrix)
1. `DailySpeak.Shared`: Shared constants (`UtilConstant`). Zero project references.
2. `DailySpeak.Domain`: Entities (`AggregateRoot<T>`), `Result`, `DomainException`, Interfaces (`Repository`, `Services`, `Facade`, `IJwtTokenGenerator`), Domain Services, Facades. Zero project references (no EF Core, no AspNetCore).
3. `DailySpeak.Application`: CQRS `Commands/<Feature>/`, `Queries/<Feature>/`, `Handlers/<Feature>/`, `Validators/<Feature>/`, `Behaviors/ValidationBehavior.cs`, `DTOs/{Request,Response}/`, `Helpers/ResponseHelper.cs`. Forbidden: `Infra`, `PersistenceFactory`, `Api`, `Microsoft.AspNetCore.Mvc`.
4. `DailySpeak.Infra`: `ApplicationDbContext`, `Data/Migrations/`, `Entities/*Entity.cs`, `Mapping/EntityMappingProfile.cs` (AutoMapper `14.0.0`), `Repositories/`, `Auth/JwtTokenGenerator.cs`, `Logging/`. Forbidden: `Api`.
5. `DailySpeak.PersistenceFactory`: `DatabaseFactory` (`MSSQL` / `PostgreSQL` / `SQLite`) + EF HealthChecks. Forbidden: `Api`.
6. `DailySpeak.Api`: Thin Controllers (`BaseApiController`), Middlewares (`ExceptionHandlingMiddleware`, `MetaFillingMiddleware`), `Program.cs`.

## CQRS, Validation & Response Conventions
- Every mutating operation is a `Command` in `Commands/<Feature>/`; every read operation is a `Query` in `Queries/<Feature>/`.
- Controllers inherit `BaseApiController` (`[Authorize]`, `InjectMetaIfMissing<T>`), dispatch via `IMediator.Send(request, cancellationToken)`, and wrap responses using `ResponseHelper.Success(data)` / `ResponseHelper.Fail<T>(...)` (`BaseResponse<T>`).
- Validate inputs with FluentValidation in `Validators/<Feature>/`; `ValidationBehavior` throws `DomainException(..., 400, errors)`, handled by `ExceptionHandlingMiddleware`.
- Never expose Domain or Infra entities directly from endpoints; always return explicit Response DTOs.
- Keep `MediatR` (`12.5.0`) and `AutoMapper` (`14.0.0`) pinned to free versions.

## Build Verification & Service Guide
- For full service-level scaffolding, DI registration, and coding conventions, see `services/api/AGENTS.md`.
- After backend edits, verify with:
  `dotnet build services/api/DailySpeak.sln --nologo -v q`
  `dotnet test services/api/DailySpeak.sln --no-build --nologo -v q`
