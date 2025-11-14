using Application.CacheServices;
using Domain.RiskFields;
using Domain.RiskRules;
using Domain.RiskTypes;
using Microsoft.Extensions.Caching.Memory;

namespace Infrastructure.CacheServices;

internal class RiskRuleCacheService(
    IMemoryCache cache,
    IRiskRuleConfigRepository riskRuleConfigRepo) : IRiskRuleCacheService
{
    public async Task InitializeAsync()
    {
        // Get All Config Rule and push to the cache

        // Mock data
        var mockRules = new List<RiskRuleConfig>
        {
            new RiskRuleConfig
            {
                SysId = Guid.NewGuid(),
                Type = RiskType.BlackList,
                Threshold = 0.75,
                Fields = new List<RiskFieldConfig>
                {
                    new RiskFieldConfig { SysId = Guid.NewGuid(), Column = "FullName", Name = "FullName", IsDelete = false, CreatedDate = DateTime.Now, Weight = 0.3 }
                }
            },
            new RiskRuleConfig
            {
                SysId = Guid.NewGuid(),
                Type = RiskType.WarningList,
                Threshold = 0.75,
                Fields = new List<RiskFieldConfig>
                {
                   new RiskFieldConfig { SysId = Guid.NewGuid(), Column = "FullName", Name = "FullName", IsDelete = false, CreatedDate = DateTime.Now, Weight = 0.3 }
                }
            },
            new RiskRuleConfig
            {
                SysId = Guid.NewGuid(),
                Type = RiskType.PEPSList,
                Threshold = 0.75,
                Fields = new List<RiskFieldConfig>
                {
                   new RiskFieldConfig { SysId = Guid.NewGuid(), Column = "FullName", Name = "FullName", IsDelete = false, CreatedDate = DateTime.Now, Weight = 0.3 }
                }
            },
            new RiskRuleConfig
            {
                SysId = Guid.NewGuid(),
                Type = RiskType.FugitiveList,
                Threshold = 0.75,
                Fields = new List<RiskFieldConfig>
                {
                   new RiskFieldConfig { SysId = Guid.NewGuid(), Column = "FullName", Name = "FullName", IsDelete = false, CreatedDate = DateTime.Now, Weight = 0.3 }
                }
            }
        };

        // set cache value
        cache.Set("risk:rule-config", mockRules, TimeSpan.FromHours(5));

        await Task.CompletedTask;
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
