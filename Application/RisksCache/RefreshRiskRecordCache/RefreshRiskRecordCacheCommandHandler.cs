using Application.Abstractions.Messaging;
using Application.CacheServices;
using Domain.Abstractions;

namespace Application.RisksCache.RefreshRiskRecordCache;

internal sealed class RefreshRiskRecordCacheCommandHandler(
    IRiskRecordCacheService riskRecordCacheService) : ICommandHandler<RefreshRiskRecordCacheCommand>
{
    public async Task<Result> Handle(RefreshRiskRecordCacheCommand request, CancellationToken cancellationToken)
    {
        var result = Result.Success();

        try
        {
            await riskRecordCacheService.RefreshCacheAsync(request.type);
        }
        catch (Exception ex)
        {
            result = Result.Failure(new Error("EXCEPTION", $"Error when refresh cache: {ex.Message}"));
        }

        // Giả lập hành vi bất đồng bộ
        return await Task.FromResult(result);
    }
}
