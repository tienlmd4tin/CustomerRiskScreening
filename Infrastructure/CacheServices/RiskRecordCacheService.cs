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
        // Loop through RiskRecordMapList and get data push to cache

        // Mock cho các loại RiskType khác nhau
        var mockData = new List<RiskRecordDynamic>
        {
            new RiskRecordDynamic
            {
                RiskId = Guid.NewGuid(),
                RiskType = RiskType.BlackList,
                TableName = "tbl_black_list",
                Fields = new Dictionary<string, string?>
                {
                    ["CustomerId"] = "CUST-001",
                    ["NationalId"] = "0123456789",
                    ["FullName"] = "Nguyen Van A",
                }
            },
            new RiskRecordDynamic
            {
                RiskId = Guid.NewGuid(),
                RiskType = RiskType.WarningList,
                TableName = "tbl_warning_list",
                Fields = new Dictionary<string, string?>
                {
                    ["CustomerId"] = "CUST-002",
                    ["NationalId"] = "9876543210",
                    ["FullName"] = "Tran Thi B",
                }
            },
            new RiskRecordDynamic
            {
                RiskId = Guid.NewGuid(),
                RiskType = RiskType.PEPSList,
                TableName = "tbl_peps_list",
                Fields = new Dictionary<string, string?>
                {
                    ["Currency"] = "USD",
                    ["Amount"] = "10000",
                    ["CustomerId"] = "CUST-001"
                }
            },
            new RiskRecordDynamic
            {
                RiskId = Guid.NewGuid(),
                RiskType = RiskType.FugitiveList,
                TableName = "tbl_fugitive_list",
                Fields = new Dictionary<string, string?>
                {
                    ["Currency"] = "VND",
                    ["Amount"] = "200000000",
                    ["CustomerId"] = "CUST-003"
                }
            }
        };

        // Group theo RiskType --> save to cache
        var grouped = mockData.GroupBy(x => x.RiskType);

        foreach (var group in grouped)
        {
            cache.Set(
                $"risk:{group.Key}",
                group.ToList(),
                TimeSpan.FromHours(5));
        }

        await Task.CompletedTask;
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
