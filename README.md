# Software Engineering Labs

A hands-on lab for ASP.NET Core, Node.js with TypeScript, and Angular. Each exercise defines a problem, a shared contract, and criteria for checking your implementation.

| Folder | Purpose |
| --- | --- |
| [`apps/api-dotnet`](apps/api-dotnet) | C# API with ASP.NET Core |
| [`apps/api-node`](apps/api-node) | Node.js API with TypeScript |
| [`apps/web-angular`](apps/web-angular) | Angular 21 application |
| [`exercises`](exercises) | Exercise briefs and test data |

## First exercise

[Import one million user accounts](exercises/01-bulk-account-import/README.md). Start with the C# API and the sample CSV. Then implement the same contract in Node.js and connect Angular to show import progress.

## Local PostgreSQL

With Docker Desktop running, open PowerShell in the repository root and run these commands.

```powershell
Copy-Item .env.example .env
docker compose up -d --wait
docker compose exec postgres psql -U labs -d software_engineering_labs -c "SELECT current_database();"
```

Both APIs can connect from your machine to `127.0.0.1:5432` using the `software_engineering_labs` database, the `labs` user, and the local password in `.env`. If the port is already in use, change `POSTGRES_PORT` in `.env` and use that port in the connection strings.

| API | Example connection string with the development password |
| --- | --- |
| C# with Npgsql | `Host=127.0.0.1;Port=5432;Database=software_engineering_labs;Username=labs;Password=labs-local` |
| Node.js with `pg` | `postgresql://labs:labs-local@127.0.0.1:5432/software_engineering_labs` |

`docker compose down` stops the service and keeps the data in the `postgres_data` volume. Docker Compose passes the password from `.env` to PostgreSQL, which applies it when initializing an empty volume. Create the database tables as part of the exercise.

## Database access policy

Both APIs will read and write application data exclusively through shared PostgreSQL functions, including queries, inserts, updates, and deletes. This is a persistence policy compatible with hexagonal architecture: each API's outbound adapter calls the functions, while its core depends only on output ports.

- Keep one shared, ordered migration history under `database/migrations` when persistence is implemented. Schema and function changes must be maintained together, rather than duplicated in each API.
- Use domain + action names, such as `account_api.account_create`, `account_api.account_get`, and `account_api.account_search`. Define parameters, result columns, and expected errors as contracts consumed by both C# and Node.js. Coordinate incompatible changes across consumers.
- Keep use-case coordination and external-service calls in the applications. Encapsulate data operations in functions and enforce data integrity with database constraints. Use batch functions for bulk imports instead of one call per row.
- Enforce the policy with dedicated runtime roles that have schema usage and execution privileges on authorized functions, without direct table access or ownership. Use a separate role for migrations. Functions that need elevated access must use `SECURITY DEFINER` with a limited owner and a secure `search_path`; revoke default `PUBLIC` execution and grant access explicitly. See [PostgreSQL's security guidance](https://www.postgresql.org/docs/18/sql-createfunction.html#SQL-CREATEFUNCTION-SECURITY).

This policy applies to application data access. Migration and administration scripts may operate directly on database objects. The local Docker credentials are admin setup credentials. Account creation now has a shared migration, a restricted runtime role, and a PostgreSQL function; follow the [database setup instructions](database/README.md).
