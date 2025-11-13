using Application.Abstractions.Messaging;
using Application.CacheServices;
using Domain.Abstractions;
using Domain.RiskRecords;
using Domain.RiskRules;
using FuzzySharp;
using System.Collections.Concurrent;

namespace Application.RiskEvaluation;

internal sealed class RiskEvaluationQueryHandler(
    IRiskRecordCacheService riskCacheService,
    IRiskRuleCacheService riskRuleCacheService) : IQueryHandler<RiskEvaluationQuery, List<RiskMatchResult>?>
{
    public async Task<Result<List<RiskMatchResult>?>> Handle(RiskEvaluationQuery request, CancellationToken cancellationToken)
    {
        var rulesHit = await Match(request.cusInfo, true);

        return rulesHit != null
            ? Result.Success<List<RiskMatchResult>?>(rulesHit ?? new List<RiskMatchResult>())
            : Result.Success<List<RiskMatchResult>?>(new List<RiskMatchResult>());
    }

    public async Task<List<RiskMatchResult>> Match(CustomerInfo cusInfo, bool useEarlyExit = false)
    {
        var results = new ConcurrentBag<RiskMatchResult>();
        var rules = await riskRuleCacheService.GetRiskRuleListAsync();
        var cts = new CancellationTokenSource();

        Parallel.ForEach(rules, async rule =>
        {
            var records = await riskCacheService.GetRiskListAsync(rule.Type);

            foreach (var record in records)
            {
                RiskMatchResult? result = useEarlyExit
                    ? EvaluateRiskEarly(cusInfo, record, rule)
                    : EvaluateRisk(cusInfo, record, rule);

                if (result != null)
                    results.Add(result);

                if (useEarlyExit && results.Any())
                {
                    cts.Cancel(); // dừng toàn bộ các thread song song
                    return;
                }
            }
        });

        return results.ToList();
    }

    private RiskMatchResult? EvaluateRisk(CustomerInfo cusInfo, RiskRecordDynamic record, RiskRuleConfig config)
    {
        double totalScore = 0;

        foreach (var fieldConfig in config.Fields)
        {
            var clientValue = cusInfo.GetValue(fieldConfig.Name);
            var recordValue = record.GetValue(fieldConfig.Column);

            double fuzz = FuzzyScore(clientValue, recordValue);
            totalScore += fuzz * fieldConfig.Weight;
        }

        totalScore *= 100;

        if (totalScore >= config.Threshold)
        {
            return new RiskMatchResult
            {
                Type = config.Type,
                RecordId = record.RiskId,
                Score = totalScore
            };
        }

        return null;
    }

    private RiskMatchResult? EvaluateRiskEarly(CustomerInfo cusInfo, RiskRecordDynamic record, RiskRuleConfig config)
    {
        double scoreSoFar = 0;
        double remainingWeight = config.Fields.Sum(f => f.Weight);

        // Sort fields by weight descending
        foreach (var field in config.Fields.OrderByDescending(f => f.Weight))
        {
            var clientValue = cusInfo.GetValue(field.Name);
            var recordValue = record.GetValue(field.Column);

            double fuzzScore = FuzzyScore(clientValue, recordValue);
            scoreSoFar += fuzzScore * field.Weight;
            remainingWeight -= field.Weight;

            if (scoreSoFar * 100 >= config.Threshold)
            {
                return new RiskMatchResult
                {
                    Type = config.Type,
                    RecordId = record.RiskId,
                    Score = scoreSoFar * 100
                };
            }

            // Short-circuit if max possible remaining < threshold
            if ((scoreSoFar + remainingWeight) * 100 < config.Threshold)
                break;
        }

        if (scoreSoFar * 100 >= config.Threshold)
        {
            return new RiskMatchResult
            {
                Type = config.Type,
                RecordId = record.RiskId,
                Score = scoreSoFar * 100
            };
        }

        return null;
    }

    /// <summary>
    /// Getting ratio score matching between two string
    /// </summary>
    /// <param name="a">string a</param>
    /// <param name="b">string b</param>
    /// <returns>score from 0 to 1</returns>
    private double FuzzyScore(string? a, string? b)
    {
        if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b))
            return 0;

        return Fuzz.Ratio(a.Trim().ToLowerInvariant(), b.Trim().ToLowerInvariant()) / 100.0;
    }
}
