using Application.CacheServices;
using Domain.RiskRecords;
using Domain.RiskTypes;
using Microsoft.Extensions.Caching.Memory;

namespace Infrastructure.CacheServices;

internal class RiskRecordCacheService(
    IMemoryCache cache,
    IRiskRecordRepository riskRecordRepo) : IRiskRecordCacheService
{
    public async Task InitializeAsync()
    {
        //implement laster
    }

    public async Task<IReadOnlyList<RiskRecordDynamic>> GetRiskListAsync(RiskType type)
    {
        var result = await cache.GetOrCreateAsync(
            $"risk:{type}",
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(5);
                var records = await riskRecordRepo.GetRecordsByTable(type);
                return records?.ToList() ?? new List<RiskRecordDynamic>();
            });

        return result ?? new List<RiskRecordDynamic>();
    }

    public async Task RefreshCacheAsync(RiskType type)
    {
        var data = await riskRecordRepo.GetRecordsByTable(type);
        cache.Set($"risk:{type}", data, TimeSpan.FromMinutes(5));
    }
}
