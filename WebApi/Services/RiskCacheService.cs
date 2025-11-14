using Application.Abstractions;
using Application.RisksCache.RefreshRiskRecordCache;
using Application.RisksCache.RefreshRiskRuleCache;
using Domain.RiskTypes;
using MediatR;
using System.Dynamic;

namespace WebApi.Services;

public sealed class RiskCacheService(ISender sender)
{
    public async Task<ApiResponse<dynamic>> RefreshRiskRulesHandler()
    {
        var refreshRq = new RefreshRiskRuleCacheCommand();
        var refreshRs = await sender.Send(refreshRq);

        if (refreshRs != null && refreshRs.IsSuccess)
        {
            return new ApiResponse<dynamic>(0, "Success", new ExpandoObject(), "Refresh risk rules cache successfully");
        }
        else
            return new ApiResponse<dynamic>(1, "Failure", new ExpandoObject(), refreshRs?.Error != null
            ? $"{refreshRs.Error.Code} - {refreshRs.Error.Name}"
                : "Error when refresh risk rules cache");
    }

    public async Task<ApiResponse<dynamic>> RefreshRiskRecordsHandler(RiskType type)
    {
        var refreshRq = new RefreshRiskRecordCacheCommand(type);
        var refreshRs = await sender.Send(refreshRq);

        if (refreshRs != null && refreshRs.IsSuccess)
        {
            return new ApiResponse<dynamic>(0, "Success", new ExpandoObject(), "Refresh risk records cache successfully");
        }
        else
            return new ApiResponse<dynamic>(1, "Failure", new ExpandoObject(), refreshRs?.Error != null
            ? $"{refreshRs.Error.Code} - {refreshRs.Error.Name}"
                : "Error when refresh risk records cache");
    }
}
