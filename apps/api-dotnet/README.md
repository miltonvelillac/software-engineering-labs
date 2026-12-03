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

Persistence is not implemented yet; this is the policy for future database work.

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
      "description": "Valida los datos y genera una cuenta de ejemplo sin persistencia."
    }
  ]
}
```

## Create an account (without persistence)

`POST /accounts` accepts `name` and `email`. The server generates the ID. It returns HTTP 201 with the account, or HTTP 400 with validation errors for blank names, blank emails, or invalid email formats.

```powershell
$body = @{ name = 'Example Account'; email = 'example@example.com' } | ConvertTo-Json
Invoke-RestMethod http://localhost:5000/accounts -Method Post -ContentType 'application/json' -Body $body
```

The flow is `AccountsController -> IAccountCreate -> AccountCreate`. Validation runs in the core; the HTTP adapter translates validation failures into HTTP 400. There is no persistence or lookup endpoint yet, and the response does not include a `Location` header.

The [bulk account import exercise](../../exercises/01-bulk-account-import/README.md) and `sample-accounts.csv` processing are not implemented yet.
