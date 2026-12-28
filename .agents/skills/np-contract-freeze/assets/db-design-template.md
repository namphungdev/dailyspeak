# Database Schema & Migration Design (`docs/specs/_shared/db-design.md` or `.work/<###-feature>/db-design.md`)

- **Mode:** Single-Feature | Phase Freeze
- **Covered Specs:** `<###-feature>` (or list of `###-feature` slugs for Phase Freeze)
- **Contract Reference:** `contracts/openapi.yaml`
- **Status:** Draft | Frozen (`YYYY-MM-DD`)
- **Migration Mode:** Additive | Non-Destructive Alteration | Two-Step Destructive Removal

## 1. Tables & Columns
| Table | Column | Data Type & Length/Precision | Nullable | Default / Backfill | Owner Feature / Wave | Constraints / Notes |
| :--- | :--- | :--- | :---: | :--- | :--- | :--- |
| `<TableName>` | `Id` | `<UUID / BIGINT>` | No | Generated | `<001 / Wave 1>` | Primary Key |
| `<TableName>` | `<Column>` | `<Bounded String / Decimal / UTC Timestamp>` | `<Yes/No>` | `<Explicit default or backfill rule>` | `<001 / Wave 1>` | `<Unique / Check>` |

## 2. Foreign Keys & Indexes
- **Foreign Keys:** `<ChildTable.ParentId -> ParentTable.Id (ON DELETE RESTRICT/CASCADE)>`
- **Indexes:** `<IX_Table_Column (Unique/Non-Unique) — query pattern supported>`

## 3. Domain vs. Persistence Mapping Notes
- **Domain Entity:** `<Clean Domain entity & aggregate boundary>`
- **Persistence Entity:** `<ORM entity & mapping notes — decoupled from API DTOs>`

## 4. Migration Safety & Rollback Strategy
- **Existing Data Backfill:** `<How existing rows receive valid defaults without downtime>`
- **Two-Step Migration (Required for Destructive Column/Table Drops):**
  - **Wave 1 (Current PR):** Alter target column to `NULLABLE`, stop reading/validating it in Backend, deploy safely with zero-downtime rollback capability.
  - **Wave 2 (Follow-Up PR After Soak):** Execute `DROP COLUMN` / `DROP TABLE` only after Wave 1 is verified stable in production.
- **Isolated Test DB Seed Data:** `<Deterministic fixture rows required for Step 5 integration tests and Step 6 E2E>`

## 5. 3-Way Traceability Matrix (`Screen / Spec AC -> API -> DB`)
| Screen / Spec AC | API Endpoint & Field | DB Table.Column | Notes |
| :--- | :--- | :--- | :--- |
| `<Screen / AC-1>` | `<GET /api/... -> data.field>` | `<TableName.ColumnName>` | `<Shared / Derived>` |
