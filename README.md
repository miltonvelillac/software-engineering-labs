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
