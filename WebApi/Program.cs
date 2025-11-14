using Application;
using Application.Settings;
using Infrastructure;
using Serilog;
using WebApi.Endpoints;
using WebApi.Extensions;
using WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add serilog
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// Add HealthCheck
builder.Services.AddHealthChecks();

// Add MemCache
builder.Services.AddMemoryCache();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add service scoped / settings
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.Configure<RiskMapSetting>(builder.Configuration.GetSection(RiskMapSetting.SectionName));

builder.Services.AddScoped<WeatherService>();
builder.Services.AddScoped<RiskCacheService>();
builder.Services.AddHostedService<RiskCacheInitializerService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//logging
app.UseSerilogRequestLogging();

//mapping endpoints
app.MapWeatherforecastEndpoint();
app.MapRiskCacheEndpoint();

//mapping healthcheck endpoint
app.MapHealthChecks("/health");

//custom handle exception
app.UseCustomExceptionHandler();

app.UseHttpsRedirection();

app.Run();