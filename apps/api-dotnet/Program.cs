using ApiDotnet.Core.Application.Help;
using ApiDotnet.Core.Application.Account.Create;
using ApiDotnet.Core.Application.Account.Ports;
using ApiDotnet.Adapters.Outbound.Persistence;
using Npgsql;
using ApiDotnet.Core.Application.Account.Get;
using ApiDotnet.Core.Application.Account.Update;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IGetHelp, GetHelp>();
builder.Services.AddScoped<IAccountCreate, AccountCreate>();
builder.Services.AddScoped<IAccountGet, AccountGet>();
builder.Services.AddScoped<IAccountUpdate, AccountUpdate>();
builder.Services.AddScoped<IAccountRepository, PostgresAccountRepository>();
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(
    builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Configure ConnectionStrings__Postgres before creating accounts.")));
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.MapControllers();

app.Run();
