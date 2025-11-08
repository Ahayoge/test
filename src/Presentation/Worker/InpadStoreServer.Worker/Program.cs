using InpadStoreServer.Common.Settings;
using InpadStoreServer.Services.Logger.Logger;
using InpadStoreServer.Services.Settings;
using InpadStoreServer.Worker;
using InpadStoreServer.Worker.Configuration;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

var logSettings = Settings.Load<LogSettings>(LogSettings.SectionName);
builder.AddAppLogger(logSettings);

services.AddHttpContextAccessor();
services.AddAppHealthChecks();
services.RegisterAppServices();

var app = builder.Build();

var logger = app.Services.GetRequiredService<IAppLogger>();

app.UseAppHealthChecks();

logger.Information("Worker started");

app.Run();

logger.Information("Worker has stopped");