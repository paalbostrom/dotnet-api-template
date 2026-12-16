using ApiTemplate.Features.Health;
using ApiTemplate.Platform;

var builder = WebApplication.CreateBuilder(args);
var settings = AppSettings.Load(builder.Configuration);

builder.Services.AddHealth(settings.Version);

var app = builder.Build();

app.MapHealth();

await app.RunAsync();
