using Application.Abstractions.Data;
using Application.CacheServices;
using Application.Settings;
using Domain.Abstractions;
using Domain.RiskFields;
using Domain.RiskRecords;
using Domain.RiskRules;
using Infrastructure.CacheServices;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                               throw new ApplicationException("The connection string is null");

        services.AddDbContextFactory<ApplicationDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(); // Cho phép retry khi có lỗi transient
            });
        });

        services.AddScoped<ApplicationDbContext>(sp =>
            sp.GetRequiredService<IDbContextFactory<ApplicationDbContext>>().CreateDbContext());

        //Add Scoped
        services.AddScoped<IRiskRuleConfigRepository, RiskRuleConfigRepository>();
        services.AddScoped<IRiskFieldConfigRepository, RiskFieldConfigRepository>();
        services.AddScoped<IRiskRecordRepository, RiskRecordRepository>();

        services.AddScoped<IRiskRuleCacheService, RiskRuleCacheService>();
        services.AddScoped<IRiskRecordCacheService, RiskRecordCacheService>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        //Add Singleton
        services.AddSingleton<ISqlConnectionFactory>(new SqlConnectionFactory(connectionString));
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<RiskMapSetting>>().Value);

        return services;
    }
}
