# C# API with ASP.NET Core

ASP.NET Core API targeting .NET 10. Install the .NET 10 SDK to run it.

## Hexagonal architecture

Dependencies point inward: adapters depend on the core, and the core does not depend on ASP.NET Core, databases, or external clients. The core is a separate class library to enforce this boundary.

| Location | Responsibility |
| --- | --- |
| `Core/Application` | Use cases, input ports, and application results. `IGetHelp` is an input port implemented by `GetHelp`. |
| `Adapters/Inbound/Http/Controllers` | HTTP adapters. `HelpController` invokes `IGetHelp` and translates its result into an HTTP response. |
| `Program.cs` | Composition root: registers dependencies and maps controllers. |

The help flow is `GET /help → HelpController → IGetHelp → GetHelp`. The response retains the JSON format shown below.

When business rules are needed, they belong in `Core/Domain`. Future database or external-service integrations will implement output ports defined in the core, with implementations in `Adapters/Outbound`. Help needs neither domain entities nor output adapters, so those are not added yet.

Application use cases follow the domain + action naming convention: `AccountCreate`, input port `IAccountCreate`, and request `AccountCreateRequestModel`. Future operations should follow the same convention, for example `AccountGet`, `AccountSearch`, `AccountUpdate`, and `AccountDelete`.

## Persistence policy

All application reads and writes will go through PostgreSQL functions shared by the C# and Node.js APIs. The [repository-wide database access policy](../../README.md#database-access-policy) defines the shared contracts, migrations, and permissions. In this API, outbound persistence adapters will call those functions through output ports defined in the core. The core will not depend on Npgsql or PostgreSQL function names.

Account creation now uses `IAccountRepository` and `PostgresAccountRepository`. The adapter calls the shared `account_api.account_create` function with Npgsql parameters. Follow the [database setup](../../database/README.md) to apply the migration, configure the restricted runtime role, and set `ConnectionStrings__Postgres` before creating accounts.

## Run

From the repository root:

```powershell
dotnet run --project apps/api-dotnet
```

The API listens on `http://localhost:5000` with the default launch profile.

## Help endpoint

`GET /help` returns HTTP 200 with information about the service and its available endpoints.

```powershell
Invoke-RestMethod http://localhost:5000/help | ConvertTo-Json -Depth 5
```

Example response:

```json
{
  "name": "Software Engineering Labs API",
  "description": "API de los ejercicios de Software Engineering Labs.",
  "endpoints": [
    {
      "method": "GET",
      "path": "/help",
      "description": "Muestra la información del servicio y los endpoints disponibles."
    },
    {
      "method": "POST",
      "path": "/accounts",
      "description": "Valida los datos y guarda una cuenta en PostgreSQL."
    }
  ]
}
```

## Create an account

`POST /accounts` accepts only `name` and `email` in the JSON body. PostgreSQL generates the account UUID and sets `is_active` to `true`. The response includes `id`, `name`, `email`, `isActive`, `createdAt`, and `updatedAt`; all generated values come from PostgreSQL. Apply the consolidated migration `001_account_create.sql` before running this version. A valid request returns HTTP 201; invalid name or email returns HTTP 400.

Each successful request creates a new account, including repeated requests with the same name/email. Email uniqueness is not enforced. See the [database contract](../../database/README.md#account-create-contract).

`createdAt` and `updatedAt` are UTC timestamps. PostgreSQL sets both on creation and refreshes `updatedAt` on future updates through a trigger. These dates provide basic auditing, not a history of every change.

`isActive` prepares the model for future soft deletion: deactivation will set it to `false` and reactivation to `true`, preserving the row. The activation/deactivation endpoints are not implemented yet.

```powershell
$body = @{ name = 'Example Account'; email = 'example@example.com' } | ConvertTo-Json
Invoke-RestMethod http://localhost:5000/accounts -Method Post -ContentType 'application/json' -Body $body
```

The flow is `AccountsController -> IAccountCreate -> AccountCreate -> IAccountRepository -> PostgresAccountRepository -> account_api.account_create`. Validation runs in the core; the HTTP adapter translates validation failures into HTTP 400. HTTP 201 is returned only after the asynchronous database operation succeeds. Unexpected failures return HTTP 500 Problem Details without database details. No lookup endpoint exists yet, so the response does not include a `Location` header.

The [bulk account import exercise](../../exercises/01-bulk-account-import/README.md) and `sample-accounts.csv` processing are not implemented yet.
