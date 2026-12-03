using ApiDotnet.Core.Application.Help;
using ApiDotnet.Core.Application.Account;
using ApiDotnet.Core.Application.Account.create;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IGetHelp, GetHelp>();
builder.Services.AddScoped<IAccount, AccountProvider>();
builder.Services.AddScoped<IAccountCreate, AccountCreateProvider>();

var app = builder.Build();

app.MapControllers();

app.Run();
