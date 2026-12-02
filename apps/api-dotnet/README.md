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
    }
  ]
}
```

The [bulk account import exercise](../../exercises/01-bulk-account-import/README.md) and `sample-accounts.csv` processing are not implemented yet.
