using Application.CacheServices;

namespace WebApi.Services;

public class RiskCacheInitializerService(
    IServiceProvider serviceProvider) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();

        var riskRuleCacheService = scope.ServiceProvider.GetRequiredService<IRiskRuleCacheService>();
        var riskRecordCacheService = scope.ServiceProvider.GetRequiredService<IRiskRecordCacheService>();

        await riskRuleCacheService.InitializeAsync();
        await riskRecordCacheService.InitializeAsync();
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
