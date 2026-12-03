# Shared PostgreSQL persistence

Run from the repository root after starting PostgreSQL with `docker compose up -d --wait` (copy `.env.example` to `.env` first if needed).

Apply migrations in filename order with the migration/admin user. The scripts use psql, stop on errors, and record applied versions transactionally; rerunning a completed migration skips it.

```powershell
Get-Content -Raw database/migrations/001_account_create.sql | docker compose exec -T postgres psql -U labs -d software_engineering_labs
if ($LASTEXITCODE -ne 0) { throw 'Migration failed' }

# Local development example only; choose another password outside this local lab.
$env:LABS_RUNTIME_PASSWORD = 'labs-api-local'
Get-Content -Raw database/runtime-password.sql | docker compose exec -T -e LABS_RUNTIME_PASSWORD postgres psql -U labs -d software_engineering_labs
if ($LASTEXITCODE -ne 0) { throw 'Runtime password setup failed' }

$env:ConnectionStrings__Postgres = 'Host=127.0.0.1;Port=5432;Database=software_engineering_labs;Username=labs_api;Password=labs-api-local'
dotnet run --project apps/api-dotnet
```

Use the configured port if `POSTGRES_PORT` differs. The API reads the connection string from .NET configuration; it does not load the root `.env`. Do not use the `labs` admin credentials in either API. Both APIs can use the `labs_api` role, which can execute approved functions but has no access to the data schema or tables. The separate `labs_data_owner` role cannot log in and owns the function and data objects.

## Account create contract

`account_api.account_create(p_name text, p_email text) RETURNS TABLE (id uuid, name text, email text, is_active boolean)` inserts one account and returns the stored row, including its database-generated ID and active status. Both APIs must bind parameters, validate name/email before calling, and await completion before reporting success. The statement is atomic. PostgreSQL enforces nonblank values and primary-key uniqueness; constraint violations abort the operation. Duplicate emails are allowed: email uniqueness is not a business requirement. Internal database errors must not be exposed in HTTP responses.

PostgreSQL generates UUID v4 identifiers using the column default `gen_random_uuid()`. Neither the HTTP request nor the application supplies an ID. UUID keeps the existing C# `Guid` contract and supports independent identifiers across systems; a numeric identity is also suitable for a centralized database but does not guarantee gapless numbering.

`is_active` is a non-null boolean that defaults to `true`. The create request does not accept this field; every new account starts active. Future deactivate/reactivate operations will update this flag through dedicated functions, preserving the account instead of deleting it. Those operations are not implemented yet.

The initial, unpublished migrations have been consolidated into `001_account_create.sql` for a fresh database. After a migration has been applied to a shared environment, keep it unchanged and introduce subsequent changes in new migrations; Git commit status alone does not determine whether rewriting it is safe. If you already applied an earlier local draft, this consolidated script will skip its recorded version and will not upgrade that database: use a separate upgrade migration or a deliberate disposable development database reset. No reset is performed automatically.

No read, update, delete, or import functions are implemented yet. Administrators may inspect stored records directly for verification:

```powershell
docker compose exec postgres psql -U labs -d software_engineering_labs -c 'SELECT id, name, email, is_active FROM account_data.accounts;'
```

Future migrations must preserve contracts used by both APIs or coordinate incompatible changes. Runtime password setup is separate from migrations so credentials are not stored in SQL migration history.
