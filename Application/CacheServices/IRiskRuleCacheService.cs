using Domain.RiskRules;

namespace Application.CacheServices;

public interface IRiskRuleCacheService
{
    Task InitializeAsync();
    Task<IReadOnlyList<RiskRuleConfig>> GetRiskRuleListAsync();
    Task RefreshCacheAsync();
}
