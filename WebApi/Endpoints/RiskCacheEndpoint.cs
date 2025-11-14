using Domain.RiskTypes;
using WebApi.Services;

namespace WebApi.Endpoints;

public static class RiskCacheEndpoint
{
    public static void MapRiskCacheEndpoint(this IEndpointRouteBuilder builder)
    {
        const string tag = "RiskCache";
        var group = builder.MapGroup("/risk-cache");

        group.MapPost("/refresh-risk-rules", async (RiskCacheService services) =>
        {
            return await services.RefreshRiskRulesHandler();
        })
        .WithTags(tag);

        group.MapPost("/refresh-risk-records", async (RiskType type, RiskCacheService services) =>
        {
            return await services.RefreshRiskRecordsHandler(type);
        })
        .WithTags(tag);
    }
}
