using InpadStoreServer.Api;
using InpadStoreServer.Api.Configuration;
using InpadStoreServer.Api.Configuration.RateLimiting;
using InpadStoreServer.Common.Settings;
using InpadStoreServer.Context;
using InpadStoreServer.Context.Seeder;
using InpadStoreServer.Context.Setup;
using InpadStoreServer.Services.Logger.Logger;
using InpadStoreServer.Services.Settings;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

var mainSettings = Settings.Load<MainSettings>(MainSettings.SectionName);
var logSettings = Settings.Load<LogSettings>(LogSettings.SectionName);
var swaggerSettings = Settings.Load<SwaggerSettings>(SwaggerSettings.SectionName);
var identitySettings = Settings.Load<IdentitySettings>(IdentitySettings.SectionName);
var jwtSettings = Settings.Load<JwtSettings>(JwtSettings.SectionName);

builder.AddAppLogger(logSettings);

services.AddHttpContextAccessor()
    .AddAppDbContext(builder.Configuration)
    .AddAppCors()
    .AddAppSwagger(mainSettings, swaggerSettings, identitySettings)
    .AddAppValidator()
    .AddAppAuth(jwtSettings)
    .AddAppControllerAndViews()
    .AddRateLimiting();

services.RegisterServices(builder.Configuration);

var app = builder.Build();

var logger = app.Services.GetRequiredService<IAppLogger>();
app.UseAppCors();

app.UseRateLimiter();

app.UseAppHealthChecks();

app.UseAppScalar();

app.UseAppAuth();

app.UseAppControllerAndViews();

app.UseAppMiddlewares();

DbInitializer.Execute(app.Services);

DbSeeder.Execute(app.Services);

app.MapGet("/", () => Results.Redirect("/scalar/v1")).ExcludeFromDescription();

logger.Information("The InpadStoreServer.API has started");

app.Run();

logger.Information("The InpadStoreServer.API has stopped");