using ApiDotnet.Core.Application.Help;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IGetHelp, GetHelp>();

var app = builder.Build();

app.MapControllers();

app.Run();
