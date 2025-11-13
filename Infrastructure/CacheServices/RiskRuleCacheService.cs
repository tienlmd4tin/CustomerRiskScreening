using Application.CacheServices;
using Domain.RiskRules;
using Microsoft.Extensions.Caching.Memory;

namespace Infrastructure.CacheServices;

internal class RiskRuleCacheService(
    IMemoryCache cache,
    IRiskRuleConfigRepository riskRuleConfigRepo) : IRiskRuleCacheService
{
    public async Task InitializeAsync()
    {
        //implement laster
    }

    public async Task<IReadOnlyList<RiskRuleConfig>> GetRiskRuleListAsync()
    {
        var result = await cache.GetOrCreateAsync(
            $"risk:rule-config",
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(5);
                var records = await riskRuleConfigRepo.GetAll();
                return records?.ToList() ?? new List<RiskRuleConfig>();
            });

        return result ?? new List<RiskRuleConfig>();
    }

    public async Task RefreshCacheAsync()
    {
        var data = await riskRuleConfigRepo.GetAll();
        cache.Set($"risk:rule-config", data, TimeSpan.FromMinutes(5));
    }
}
