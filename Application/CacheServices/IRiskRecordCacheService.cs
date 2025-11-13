using Domain.RiskRecords;
using Domain.RiskTypes;

namespace Application.CacheServices;

public interface IRiskRecordCacheService
{
    Task InitializeAsync();
    Task<IReadOnlyList<RiskRecordDynamic>> GetRiskListAsync(RiskType type);
    Task RefreshCacheAsync(RiskType type);
}
