# .NET 10 Backend Stack Guide (Golden Path)

Deterministic Windows PowerShell workflow for scaffolding, configuring secrets, running provider-aware EF Core migrations, and verifying a .NET 10 Clean Architecture + MediatR backend service.

## Fixed Configuration

- **Template Repo:** `https://github.com/namphungdev/dotnet-CleanArchMediatR-template.git`
- **Template Short Name:** `cleanarch-mediatr`
- **Naming Convention:** `<ProjectName>` MUST be `PascalCase` (e.g., `SpeakingMatrix`).
- **Default Target Path:** `services/api/<ProjectName>`
- **Template `appsettings.json` Defaults:**
  - `Database:Provider = "SQLite"`
  - `ConnectionStrings:Default = "Data Source=app.db"`
  - `Jwt:AccessKey = ""`
  - `Jwt:RefreshKey = ""`

## Step 1 — Clone to Temp, Scaffold, and Clean Up Immediately (No Local Cache)

Confirm `<TargetPath>` does not exist or is empty (unless the user explicitly approved overwriting). Execute the clone, template install, scaffold, and guaranteed cleanup in a single PowerShell `try` / `finally` block:

```powershell
$tempDir = Join-Path $env:TEMP ("dotnet-tpl-" + [guid]::NewGuid().ToString("N").Substring(0, 8))
try {
    git clone --depth 1 https://github.com/namphungdev/dotnet-CleanArchMediatR-template.git $tempDir
    if ($LASTEXITCODE -ne 0) { throw "Git clone failed. Check repository access or gh auth status." }

    dotnet new install $tempDir --force
    if ($LASTEXITCODE -ne 0) { throw "Template installation failed." }

    dotnet new cleanarch-mediatr -n "<ProjectName>" -o "<TargetPath>"
    if ($LASTEXITCODE -ne 0) { throw "Project scaffolding failed." }
}
finally {
    dotnet new uninstall $tempDir 2>$null | Out-Null
    if (Test-Path $tempDir) {
        Remove-Item -Path $tempDir -Recurse -Force -ErrorAction SilentlyContinue
    }
}
```

## Step 2 — Database Configuration & `.NET User Secrets`

1. **Case A (`DatabaseProvider` not specified or `SQLite`):**
   - Keep `<TargetPath>/src/*.Api/appsettings.json` untouched (`Database:Provider = "SQLite"` and `ConnectionStrings:Default = "Data Source=app.db"`).
2. **Case B (`MSSQL` or `PostgreSQL` specified):**
   - Update `Database:Provider` in `<TargetPath>/src/*.Api/appsettings.json` to the specified provider (`MSSQL` or `PostgreSQL`).
   - Set `ConnectionStrings:Default` in `<TargetPath>/src/*.Api/appsettings.json` to `""`.
   - Do **NOT** prompt the user for a connection string in chat and do **NOT** set `ConnectionStrings:Default` via the agent.
3. **Always Initialize `.NET User Secrets` for `*.Api.csproj`:**
   - Locate `$apiProject = Get-ChildItem -Path "<TargetPath>/src" -Recurse -Filter "*.Api.csproj" | Select-Object -First 1`.
   - Auto-generate two distinct 256-bit (64-character hex) cryptographic random secrets for `Jwt:AccessKey` and `Jwt:RefreshKey` using `[System.Security.Cryptography.RandomNumberGenerator]`.
   - Run `dotnet user-secrets init --project $apiProject.FullName` and store both JWT keys directly via `dotnet user-secrets set` without printing their values to stdout or chat.

```powershell
function New-HexSecret256 {
    $bytes = New-Object byte[] 32
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $rng.GetBytes($bytes)
    }
    finally {
        $rng.Dispose()
    }
    return ([System.BitConverter]::ToString($bytes) -replace '-', '').ToLowerInvariant()
}

$apiProject = Get-ChildItem -Path "<TargetPath>/src" -Recurse -Filter "*.Api.csproj" | Select-Object -First 1
if (-not $apiProject) { throw "Could not locate *.Api.csproj under <TargetPath>/src." }

dotnet user-secrets init --project $apiProject.FullName
if ($LASTEXITCODE -ne 0) { throw "dotnet user-secrets init failed." }

$jwtAccessSecret = New-HexSecret256
$jwtRefreshSecret = New-HexSecret256

dotnet user-secrets set "Jwt:AccessKey" $jwtAccessSecret --project $apiProject.FullName | Out-Null
if ($LASTEXITCODE -ne 0) { throw "Failed to set Jwt:AccessKey user secret." }

dotnet user-secrets set "Jwt:RefreshKey" $jwtRefreshSecret --project $apiProject.FullName | Out-Null
if ($LASTEXITCODE -ne 0) { throw "Failed to set Jwt:RefreshKey user secret." }
```

- **Security Guardrail (Zero-Secret-In-Chat):** NEVER request passwords, API keys, or real connection strings in chat. NEVER write `Jwt:AccessKey`, `Jwt:RefreshKey`, or server `ConnectionStrings:Default` into `appsettings*.json`. NEVER print secret values, connection strings, or `dotnet user-secrets list` output to stdout or chat.

## Step 3 — Initial Restore & Build (Required before EF Core Design-Time)

```powershell
dotnet restore "<TargetPath>"
if ($LASTEXITCODE -ne 0) { throw "dotnet restore failed." }

dotnet build "<TargetPath>" --no-restore
if ($LASTEXITCODE -ne 0) { throw "dotnet build failed." }
```

## Step 4 — Provider-Aware EF Core Migrations

1. Inspect `<TargetPath>/AGENTS.md` and `<TargetPath>/Database-Migration.md` (or `<TargetPath>/docs/Database-Migration.md`) unpacked during Step 1 to extract the exact `--project`, `--startup-project`, and `--output-dir` flags (defaulting `--output-dir` to `Data/Migrations` if unspecified).
2. Ensure `dotnet-ef` CLI is available:
   ```powershell
   dotnet ef --version 2>$null | Out-Null
   if ($LASTEXITCODE -ne 0) {
       dotnet tool install --global dotnet-ef
       if ($LASTEXITCODE -ne 0) { throw "Failed to install dotnet-ef global tool." }
   }
   ```
3. **If `SQLite`:**
   - Keep existing migrations in the documented `--output-dir` (run `dotnet ef migrations add InitialCreate` using the documented flags **only** if no migration files exist there).
   - Run `dotnet ef database update` using the documented `--project` and `--startup-project` flags.
4. **If `MSSQL` or `PostgreSQL`:**
   - Delete existing SQLite migration files from the documented `--output-dir`.
   - Regenerate `InitialCreate` via `dotnet ef migrations add InitialCreate` using the documented `--project`, `--startup-project`, and `--output-dir` flags.
   - **Skip** `dotnet ef database update` (real server connection strings are never collected in chat; provide local manual commands in Step 5).
5. **Error Handling:**
   - If `dotnet ef migrations add` or `dotnet ef database update` (for `SQLite`) fails, report the exact EF Core error clearly. Do **NOT** delete `<TargetPath>`.

## Step 5 — Final Verification & Reporting

1. Compile any newly generated migrations and run the test suite:
   ```powershell
   dotnet build "<TargetPath>"
   if ($LASTEXITCODE -ne 0) { throw "Final dotnet build failed." }

   dotnet test "<TargetPath>" --no-build
   if ($LASTEXITCODE -ne 0) { throw "dotnet test failed." }
   ```
2. Confirm `<TargetPath>/AGENTS.md` exists and has `<ProjectName>` properly renamed (no leftover template placeholder names).
3. If `docs/PRD.md` exists in the repository root, remind or offer to populate the `Domain Context` placeholder in `<TargetPath>/AGENTS.md`.
4. Return a concise completion summary containing:
   1. **Directory Tree:** Top 2 levels of `<TargetPath>`.
   2. **Secrets Status:** Confirmation of which key names were set in `user-secrets` (never print values).
   3. **Migration Status:** Whether `InitialCreate` was kept/generated and whether `dotnet ef database update` succeeded or was skipped.
   4. **Build & Test Summary:** Exact pass/fail results for `dotnet build` and `dotnet test --no-build`.
   5. **Temp Cleanup Confirmation:** Confirmation that `dotnet new uninstall` ran and `$tempDir` was deleted.
   6. **Next Manual Steps for User (Required when `DatabaseProvider` is `MSSQL` or `PostgreSQL`):** Output the exact ready-to-run local terminal commands (with resolved paths for `<TargetPath>`, `--project`, and `--startup-project`) so the user can securely configure `ConnectionStrings:Default` outside the AI chat and apply the migration locally:
      ```powershell
      # 1. Set your real connection string locally (outside AI chat) — or edit secrets.json directly:
      dotnet user-secrets set "ConnectionStrings:Default" "<YOUR_CONNECTION_STRING>" --project "<ResolvedApiCsprojPath>"

      # 2. Apply the generated InitialCreate migration to your target database:
      dotnet ef database update --project "<ResolvedInfraCsprojPath>" --startup-project "<ResolvedApiCsprojPath>"
      ```
