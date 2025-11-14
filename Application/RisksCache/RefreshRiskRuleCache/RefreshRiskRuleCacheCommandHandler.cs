using Application.Abstractions.Messaging;
using Application.CacheServices;
using Domain.Abstractions;

namespace Application.RisksCache.RefreshRiskRuleCache;

internal sealed class RefreshRiskRuleCacheCommandHandler
    (IRiskRuleCacheService riskRuleCacheService) : ICommandHandler<RefreshRiskRuleCacheCommand>
{
    public async Task<Result> Handle(RefreshRiskRuleCacheCommand request, CancellationToken cancellationToken)
    {
        var result = Result.Success();

        try
		{
            await riskRuleCacheService.RefreshCacheAsync();
        }
		catch (Exception ex)
		{
            result = Result.Failure(new Error("EXCEPTION", $"Error when refresh cache: {ex.Message}"));
        }

        // Giả lập hành vi bất đồng bộ
        return await Task.FromResult(result);
    }
}
