---
trigger: glob
globs: services/api/**
description: EF Core DbContext, Entity/AutoMapper conventions, MigrateAsync mandate, and isolated Testing DB vs. remote SQL Server guardrails.
---

# EF Core & SQL Server Rules

## Schema & Mapping (Actual Template Pattern)
- EF Core persistence entities live in `DailySpeak.Infra/Entities/*Entity.cs` and are registered as `DbSet<T>` in `DailySpeak.Infra/Data/ApplicationDbContext.cs`.
- `ApplicationDbContext` currently has no `OnModelCreating` override. For new entities, add `IEntityTypeConfiguration<T>` classes in `DailySpeak.Infra/Data/Configurations/` and call `modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);` in `OnModelCreating` to specify explicit max lengths/precisions and avoid unbounded `nvarchar(max)` on SQL Server.
- Map between `DailySpeak.Domain/Entities/*` and `DailySpeak.Infra/Entities/*Entity` in `DailySpeak.Infra/Mapping/EntityMappingProfile.cs` (AutoMapper `14.0.0`).
- Store timestamps in UTC (`DateTimeOffset` or UTC `DateTime`) and use `.AsNoTracking()` on read-only queries.

## Database Startup & Isolated Testing Profile
- `DatabaseFactory.RegisterDatabase` in `DailySpeak.PersistenceFactory` reads `Database:Provider` (`"MSSQL"`, `"PostgreSQL"`, or `"SQLite"`) and `ConnectionStrings:Default`.
- ALWAYS use `await dbContext.Database.MigrateAsync();` in `Program.cs`. NEVER use `EnsureCreated()` or ignore `CS4014`.
- **Provider & Isolated Local MSSQL Testing DB:** Production/remote DB is **MSSQL** (MonsterASP — Human-managed only). Existing `Data/Migrations/` (including `InitialCreate.cs`) contain SQL Server–specific DDL (`uniqueidentifier`, `nvarchar(max)`), which fails on SQLite. Run all automated Step 5/6 `ASPNETCORE_ENVIRONMENT=Testing` migration and integration checks against an **isolated local MSSQL instance** — Windows SQL Server LocalDB (`(localdb)\mssqllocaldb`), a dedicated local SQL Server test database, or local Docker MSSQL (`services/api/docker-compose.mssql.yml`). Do NOT run MSSQL migrations against SQLite or remote MonsterASP.
- **Design-Time EF CLI Env Vars:** Because `appsettings.json` keeps `ConnectionStrings:Default` and `Jwt:AccessKey` empty (`""`) and no `IDesignTimeDbContextFactory` is configured, running `dotnet ef migrations add` without User Secrets requires passing temporary local env vars in the shell session (e.g., `Database__Provider=MSSQL`, a dummy local `ConnectionStrings__Default`, and dummy `Jwt__AccessKey`) — never commit these values to `appsettings*.json`.

## Remote SQL Server Guardrail
- **AI Permitted (run from `services/api/`):** `dotnet ef migrations add <MigrationName> --project src/DailySpeak.Infra --startup-project src/DailySpeak.Api --output-dir Data/Migrations` and executing migrations exclusively against the isolated `Testing` DB.
- **AI FORBIDDEN (Blocked with exit code 2):** NEVER run `dotnet ef database update` against remote/non-Testing databases (MonsterASP), and NEVER run `dotnet ef database drop` or destructive SQL.

## Local Secrets & Zero-Secret-In-Chat
- Keep `ConnectionStrings:Default`, `Jwt:AccessKey`, and `Jwt:RefreshKey` empty (`""`) in `appsettings.json`. For local development, store credentials via `.NET User Secrets` (`dotnet user-secrets set "<Key>" "<Value>" --project src/DailySpeak.Api` from `services/api/`) or environment variables.
- **Zero-Secret-In-Chat:** NEVER read, print, or commit real `.env*`, `appsettings.*.json`, or `secrets.json`, NEVER run `dotnet user-secrets list`, and NEVER ask the user to paste credentials into chat.
