using ApiDotnet.Core.Application.Help;
using ApiDotnet.Core.Application.Account.Create;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IGetHelp, GetHelp>();
builder.Services.AddScoped<IAccountCreate, AccountCreate>();

var app = builder.Build();

app.MapControllers();

app.Run();
