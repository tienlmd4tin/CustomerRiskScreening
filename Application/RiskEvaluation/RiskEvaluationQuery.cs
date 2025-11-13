using Application.Abstractions.Messaging;

namespace Application.RiskEvaluation;

public sealed record RiskEvaluationQuery(CustomerInfo cusInfo) : IQuery<List<RiskMatchResult>?>;
