---
trigger: glob
globs: services/api/**
description: EF Core DbContext, Entity/AutoMapper conventions, MigrateAsync mandate, and isolated Testing DB vs. remote SQL Server guardrails.
---

# EF Core & SQL Server Rules

## Schema & Mapping (Actual Template Pattern)
- EF Core persistence entities live in `DailySpeak.Infra/Entities/*Entity.cs` and are registered as `DbSet<T>` in `DailySpeak.Infra/Data/ApplicationDbContext.cs`.
- Map between `DailySpeak.Domain/Entities/*` and `DailySpeak.Infra/Entities/*Entity` in `DailySpeak.Infra/Mapping/EntityMappingProfile.cs` (AutoMapper `14.0.0`).
- For SQL Server columns, avoid unbounded `nvarchar(max)` on new entities by specifying explicit max lengths/precisions via Fluent API (`OnModelCreating` or `IEntityTypeConfiguration<T>`).
- Store timestamps in UTC (`DateTimeOffset` or UTC `DateTime`) and use `.AsNoTracking()` on read-only queries.

## Database Startup & Isolated Testing Profile
- `DatabaseFactory.RegisterDatabase` in `DailySpeak.PersistenceFactory` reads `Database:Provider` (`"MSSQL"`, `"PostgreSQL"`, or `"SQLite"`) and `ConnectionStrings:Default`.
- ALWAYS use `await dbContext.Database.MigrateAsync();` in `Program.cs`. NEVER use `EnsureCreated()` or ignore `CS4014`.
- Automated Step 5/6 verification uses `ASPNETCORE_ENVIRONMENT=Testing` with isolated SQLite (`.work/test-dailyspeak.db`) or local Docker MSSQL (`docker-compose.mssql.yml`).

## Remote SQL Server Guardrail
- **AI Permitted (run from `services/api/`):** `dotnet ef migrations add <MigrationName> --project src/DailySpeak.Infra --startup-project src/DailySpeak.Api --output-dir Data/Migrations` and executing migrations exclusively against the isolated `Testing` DB.
- **AI FORBIDDEN (Blocked with exit code 2):** NEVER run `dotnet ef database update` against remote/non-Testing databases (MonsterASP), and NEVER run `dotnet ef database drop` or destructive SQL.

## Local Secrets & Zero-Secret-In-Chat
- Keep `ConnectionStrings:Default`, `Jwt:AccessKey`, and `Jwt:RefreshKey` empty (`""`) in `appsettings.json`. For local development, store credentials via `.NET User Secrets` (`dotnet user-secrets set "<Key>" "<Value>" --project src/DailySpeak.Api` from `services/api/`) or environment variables.
- **Zero-Secret-In-Chat:** NEVER read, print, or commit real `.env*`, `appsettings.*.json`, or `secrets.json`, NEVER run `dotnet user-secrets list`, and NEVER ask the user to paste credentials into chat.
